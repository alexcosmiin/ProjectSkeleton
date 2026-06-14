using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Silk.NET.SDL;
using TheAdventure.GameObjects;
using TheAdventure.Items;
using TheAdventure.Models;
using TheAdventure.Rendering;

namespace TheAdventure.Systems;

// starile in care se poate afla aplicatia
public enum GameState
{
    Menu,
    Playing,
    Shop,
    GameOver
}

// motorul principal al jocului: gestioneaza input-ul, logica de Tetris, magazinul si afisarea grafica
public class GameEngine
{
    private readonly Sdl _sdl;
    public Board Board { get; private set; }
    private Tetromino? _currentPiece;
    private Queue<Tetromino> _nextPieces = new();
    
    private GameState _gameState;
    private PlayerState _playerState;
    private SaveManager _saveManager;
    
    public bool IsRunning { get; private set; } = true;
    
    private double _fallTimer = 0;
    private double _timeStopTimer = 0;
    private int _piecesDropped = 0;
    private int _comboCount = 0;
    private int _menuSelection = 0; // 0: Start, 1: Quit
    private int _pityCounter = 0;

    private IBoost[] _shopDraft = new IBoost[3];

    private readonly List<IBoost> _allBoosts = new()
    {
        new Greed(), new SnailShell(), new IBeamBias(),
        new Discount(), new ScoreMultiplier(), new BottomFeeder(), new TimeStop(),
        new DrillPiece(), new ComboMaster(), new GhostBlock(), new GoldenTouch(),
        new LineBlast(), new GravityWell(), new TheAnvil(), new Clairvoyance()
    };

    private Random _rnd = new Random();

    public GameEngine(Sdl sdl)
    {
        _sdl = sdl;
        _saveManager = new SaveManager();
        _gameState = GameState.Menu;
        Board = new Board();
        _playerState = new PlayerState();
        _ = LoadSaveAsync();
    }

    private async Task LoadSaveAsync()
    {
        _playerState = await _saveManager.LoadGameAsync();
    }

    // initializeaza un joc nou, resetand scorul si tabla
    public void StartNewGame()
    {
        // resetam starea la inceput de joc
        Board = new Board();
        _playerState = new PlayerState();
        _gameState = GameState.Playing;
        _piecesDropped = 0;
        _comboCount = 0;
        _pityCounter = 0;
        
        _nextPieces.Clear();
        for(int i=0; i<3; i++) _nextPieces.Enqueue(GetRandomPiece());
        
        SpawnPiece();
    }

    // extrage o piesa aleatorie, aplicand bonusurile de spawn si sansele de a obtine piese speciale
    private Tetromino GetRandomPiece()
    {
        List<ShapeType> pool = new() { ShapeType.I, ShapeType.J, ShapeType.L, ShapeType.O, ShapeType.S, ShapeType.T, ShapeType.Z };
        for (int i = 0; i < _playerState.IBeamBiasLevel; i++) pool.Add(ShapeType.I);

        var type = pool[_rnd.Next(pool.Count)];
        var t = new Tetromino(type);

        if (_playerState.HasDrillPiece && _rnd.Next(100) < 5) t.IsDrill = true;
        else if (_playerState.HasGoldenTouch && _rnd.Next(100) < 10) t.IsGolden = true;

        return t;
    }

    // face sa apara urmatoarea piesa pe tabla si verifica conditia de game over
    private void SpawnPiece()
    {
        _currentPiece = _nextPieces.Dequeue();
        _nextPieces.Enqueue(GetRandomPiece());
        
        if (_playerState.HasTimeStop) _timeStopTimer = 2.0; // 2 seconds zero gravity

        if (!Board.IsValidPosition(_currentPiece, _currentPiece.X, _currentPiece.Y, _currentPiece.Rotation))
        {
            _gameState = GameState.GameOver;
            _ = _saveManager.SaveGameAsync(new PlayerState()); // Reset save
        }
    }

    // populeaza magazinul de draft cu 3 obiecte noi, tinand cont de pity system
    private void RerollShop()
    {
        // alegem 3 iteme noi pentru shop
        for (int i = 0; i < 3; i++)
        {
            int roll = _rnd.Next(100);
            Rarity t;
            
            // Sistemul de Pity pentru cresterea sanselor
            int legChance = 5 + (_pityCounter * 2);
            int epicChance = 20 + _pityCounter;

            if (roll < legChance) 
            {
                t = Rarity.Legendary;
                _pityCounter = 0; // resetam pity-ul
            }
            else if (roll < epicChance) 
            {
                t = Rarity.Epic;
                _pityCounter = Math.Max(0, _pityCounter - 2); // scadem putin pity-ul
            }
            else if (roll < 50) 
            {
                t = Rarity.Rare;
                _pityCounter++;
            }
            else 
            {
                t = Rarity.Common;
                _pityCounter++;
            }

            var avail = _allBoosts.Where(b => b.Rarity == t).ToList();
            _shopDraft[i] = avail[_rnd.Next(avail.Count)];
        }
    }

    // logica rulata in fiecare cadru: controleaza caderea automata a piesei pe baza de timer
    public void Update(double deltaTime)
    {
        if (_gameState != GameState.Playing || _currentPiece == null) return;

        if (_timeStopTimer > 0)
        {
            _timeStopTimer -= deltaTime;
            return;
        }

        _fallTimer += deltaTime;
        double currentDelay = 1.0 * _playerState.FallSpeedMultiplier * Math.Max(0.1, 1.0 - (_playerState.TotalLinesCleared * 0.01));

        if (_fallTimer >= currentDelay)
        {
            _fallTimer = 0;
            MovePieceDown();
        }
    }

    // AI-generated
    private void MovePieceDown()
    {
        if (_currentPiece == null) return;

        if (Board.IsValidPosition(_currentPiece, _currentPiece.X, _currentPiece.Y + 1, _currentPiece.Rotation))
        {
            _currentPiece.Y++;
        }
        else
        {
            // "Drill" distruge randurile de sub piesa
            if (_currentPiece.IsDrill)
            {
                bool hitFloor = false;
                for (int y = 0; y < 4; y++) {
                    for (int x = 0; x < 4; x++) {
                        if (_currentPiece.GetCell(_currentPiece.Rotation, x, y) != 0) {
                            int bx = _currentPiece.X + x;
                            int by = _currentPiece.Y + y + 1;
                            if (by >= Board.Height) hitFloor = true;
                            else if (by >= 0) Board.Grid[bx, by] = null;
                        }
                    }
                }
                
                if (!hitFloor)
                {
                    _currentPiece.Y++;
                    return;
                }
            }

            LockPiece();
        }
    }

    private void LockPiece()
    {
        if (_currentPiece == null) return;
        
        Board.LockTetromino(_currentPiece);
        _piecesDropped++;

        if (_playerState.BottomFeederLevel > 0)
        {
            int threshold = Math.Max(1, 10 - _playerState.BottomFeederLevel);
            if (_piecesDropped % threshold == 0)
            {
                Board.ClearBottomLine();
            }
        }

        int cleared = Board.ClearFullLines(_playerState.HasLineBlast, _playerState.HasGravityWell);
        
        // se acorda bani pentru linii si se deschide shop-ul
        if (cleared > 0)
        {
            _comboCount++;
            int baseGold = (cleared * cleared) * 10;
            
            // multiplicator de scor exponential (item)
            double scoreMult = 1.0 + (_playerState.ScoreMultiplierLevel * 0.5); 
            
            // item de combo
            if (_playerState.ComboMasterLevel > 0 && _comboCount > 1) baseGold *= 3;
            
            // verificare piesa aurita
            if (_currentPiece.IsGolden) baseGold *= 10;

            _playerState.Gold += (int)(baseGold * scoreMult * _playerState.GoldMultiplier);
            _playerState.TotalLinesCleared += cleared;
            
            // salvam automat
            _ = _saveManager.SaveGameAsync(_playerState);

            RerollShop();
            _gameState = GameState.Shop;
        }
        else
        {
            _comboCount = 0;
        }

        SpawnPiece();
    }
    // end AI-generated

    // gestioneaza intrarile de la tastatura, delegand catre alte metode in functie de starea jocului
    public void HandleInput(KeyCode key)
    {
        switch (_gameState)
        {
            case GameState.Menu:
                if (key == KeyCode.Up || key == KeyCode.W) _menuSelection = 0;
                else if (key == KeyCode.Down || key == KeyCode.S) _menuSelection = 1;
                else if (key == KeyCode.Space || key == KeyCode.Return)
                {
                    if (_menuSelection == 0) StartNewGame();
                    else IsRunning = false;
                }
                break;
            case GameState.GameOver:
                if (key == KeyCode.Space || key == KeyCode.Return) _gameState = GameState.Menu;
                break;
            case GameState.Shop:
                if (key == KeyCode.Tab) _gameState = GameState.Playing; // exit shop
                else HandleShopInput(key);
                break;
            case GameState.Playing:
                HandleGameInput(key);
                break;
        }
    }

    private void HandleShopInput(KeyCode key)
    {
        if (key == KeyCode.One) BuyItem(0);
        else if (key == KeyCode.Two) BuyItem(1);
        else if (key == KeyCode.Three) BuyItem(2);
    }

    private void BuyItem(int index)
    {
        if (index < 3 && _shopDraft[index] != null)
        {
            var item = _shopDraft[index];
            int finalCost = (int)(item.Cost * _playerState.DiscountMultiplier);
            if (_playerState.Gold >= finalCost)
            {
                _playerState.Gold -= finalCost;
                item.Apply(_playerState);
                _shopDraft[index] = null!; // Clear it so they can't buy it twice
                _ = _saveManager.SaveGameAsync(_playerState);
            }
        }
    }

    private void HandleGameInput(KeyCode key)
    {
        if (_currentPiece == null) return;

        switch (key)
        {
            case KeyCode.Left:
            case KeyCode.A:
                if (Board.IsValidPosition(_currentPiece, _currentPiece.X - 1, _currentPiece.Y, _currentPiece.Rotation))
                    _currentPiece.X--;
                break;
            case KeyCode.Right:
            case KeyCode.D:
                if (Board.IsValidPosition(_currentPiece, _currentPiece.X + 1, _currentPiece.Y, _currentPiece.Rotation))
                    _currentPiece.X++;
                break;
            case KeyCode.Down:
            case KeyCode.S:
                MovePieceDown();
                break;
            case KeyCode.Up:
            case KeyCode.W:
                int newRot = (_currentPiece.Rotation + 1) % 4;
                if (Board.IsValidPosition(_currentPiece, _currentPiece.X, _currentPiece.Y, newRot))
                    _currentPiece.RotateClockwise();
                break;
            case KeyCode.Space:
                // Hard drop
                var pieceToDrop = _currentPiece;
                while (_currentPiece == pieceToDrop)
                {
                    MovePieceDown();
                }
                break;
            case KeyCode.B: 
                if (_playerState.HasTheAnvil && _playerState.AnvilCharges > 0)
                {
                    _playerState.AnvilCharges--;
                    Board.CrushTopRows(3);
                }
                break;
        }
    }

    // metoda principala de desenare: randeaza elementele potrivite in functie de starea jocului
    public unsafe void Render(Renderer* renderer)
    {
        _sdl.SetRenderDrawColor(renderer, 10, 10, 15, 255);
        _sdl.RenderClear(renderer);
        
        // Scanlines
        for (int i = 0; i < 720; i += 4)
        {
            _sdl.SetRenderDrawColor(renderer, 15, 15, (byte)(20 + (i / 40)), 255);
            _sdl.RenderDrawLine(renderer, 0, i, 1280, i);
            _sdl.RenderDrawLine(renderer, 0, i+1, 1280, i+1);
        }

        int cx = 1280 / 2;

        switch (_gameState)
        {
            case GameState.Menu:
                BitmapFont.DrawText(_sdl, renderer, "ROGUETRIS", cx - (9 * 6 * 8) / 2, 100, 8, 0, 255, 150);
                
                byte c1 = _menuSelection == 0 ? (byte)255 : (byte)100;
                BitmapFont.DrawText(_sdl, renderer, _menuSelection == 0 ? "> START GAME <" : "  START GAME  ", cx - 160, 300, 4, c1, c1, c1);
                
                byte c2 = _menuSelection == 1 ? (byte)255 : (byte)100;
                BitmapFont.DrawText(_sdl, renderer, _menuSelection == 1 ? "> QUIT <" : "  QUIT  ", cx - 90, 380, 4, c2, c2, c2);

                int controlY = 520;
                BitmapFont.DrawText(_sdl, renderer, "HOW TO PLAY", cx - (11 * 6 * 3) / 2, controlY - 40, 3, 255, 255, 0);
                
                BitmapFont.DrawText(_sdl, renderer, "W / UP", cx - 280, controlY, 2, 150, 255, 150);
                BitmapFont.DrawText(_sdl, renderer, "- ROTATE", cx - 170, controlY, 2, 200, 200, 200);

                BitmapFont.DrawText(_sdl, renderer, "A / D", cx - 280, controlY + 30, 2, 150, 255, 150);
                BitmapFont.DrawText(_sdl, renderer, "- MOVE LEFT / RIGHT", cx - 170, controlY + 30, 2, 200, 200, 200);

                BitmapFont.DrawText(_sdl, renderer, "S / DOWN", cx - 280, controlY + 60, 2, 150, 255, 150);
                BitmapFont.DrawText(_sdl, renderer, "- SOFT DROP", cx - 170, controlY + 60, 2, 200, 200, 200);

                BitmapFont.DrawText(_sdl, renderer, "SPACE", cx + 80, controlY, 2, 150, 255, 150);
                BitmapFont.DrawText(_sdl, renderer, "- HARD DROP", cx + 160, controlY, 2, 200, 200, 200);

                // Empty space where TAB was


                break;

            case GameState.Playing:
                RenderPlaying(renderer);
                break;

            case GameState.Shop:
                UIRenderer.DrawFramedBox(_sdl, renderer, cx - 400, 50, 800, 600, 200, 200, 50, "DRAFT SHOP");
                BitmapFont.DrawText(_sdl, renderer, $"GOLD: {_playerState.Gold}", cx - 120, 100, 4, 255, 255, 0);
                
                for (int i = 0; i < 3; i++)
                {
                    var itm = _shopDraft[i];
                    if (itm != null)
                    {
                        int cost = (int)(itm.Cost * _playerState.DiscountMultiplier);
                        byte r = 255, g = 255, b = 255;
                        if (itm.Rarity == Rarity.Rare) { r = 100; g = 150; b = 255; }
                        else if (itm.Rarity == Rarity.Epic) { r = 200; g = 50; b = 255; }
                        else if (itm.Rarity == Rarity.Legendary) { r = 255; g = 150; b = 50; }

                        BitmapFont.DrawText(_sdl, renderer, $"[{i+1}] {itm.Name} - {cost}G", cx - 350, 200 + (i * 120), 4, r, g, b);
                        BitmapFont.DrawText(_sdl, renderer, itm.Description, cx - 300, 240 + (i * 120), 2, 200, 200, 200);
                    }
                }
                BitmapFont.DrawText(_sdl, renderer, "PRESS TAB TO EXIT", cx - (17 * 6 * 3) / 2, 600, 3, 100, 255, 100);
                break;

            case GameState.GameOver:
                BitmapFont.DrawText(_sdl, renderer, "GAME OVER", cx - (9 * 6 * 6) / 2, 300, 6, 255, 0, 0);
                BitmapFont.DrawText(_sdl, renderer, "PRESS SPACE", cx - (11 * 6 * 3) / 2, 450, 3, 255, 255, 255);
                break;
        }

        _sdl.RenderPresent(renderer);
    }

    // AI-generated
    private unsafe void RenderPlaying(Renderer* renderer)
    {
        int scale = 30;
        int offsetX = (1280 - (Board.Width * scale)) / 2;
        int offsetY = (720 - (Board.Height * scale)) / 2;

        // Draw Matrix Border
        UIRenderer.DrawFramedBox(_sdl, renderer, offsetX - 5, offsetY - 5, Board.Width * scale + 10, Board.Height * scale + 10, 200, 200, 255);

        // Draw Grid Lines
        _sdl.SetRenderDrawColor(renderer, 40, 40, 55, 255);
        for(int x = 1; x < Board.Width; x++) {
            _sdl.RenderDrawLine(renderer, offsetX + x * scale, offsetY, offsetX + x * scale, offsetY + Board.Height * scale);
        }
        for(int y = 1; y < Board.Height; y++) {
            _sdl.RenderDrawLine(renderer, offsetX, offsetY + y * scale, offsetX + Board.Width * scale, offsetY + y * scale);
        }

        // Draw Board
        for (int x = 0; x < Board.Width; x++)
        {
            for (int y = 0; y < Board.Height; y++)
            {
                if (Board.Grid[x, y].HasValue)
                {
                    var c = Board.Grid[x, y]!.Value;
                    _sdl.SetRenderDrawColor(renderer, c.R, c.G, c.B, 255);
                    var r = new Silk.NET.Maths.Rectangle<int>(offsetX + x * scale, offsetY + y * scale, scale - 1, scale - 1);
                    _sdl.RenderFillRect(renderer, ref r);
                }
            }
        }

        // Ghost Piece
        if (_currentPiece != null && _playerState.HasGhostBlock)
        {
            int ghostY = _currentPiece.Y;
            while (Board.IsValidPosition(_currentPiece, _currentPiece.X, ghostY + 1, _currentPiece.Rotation)) {
                ghostY++;
            }
            
            var gc = _currentPiece.GetRenderColor();
            _sdl.SetRenderDrawColor(renderer, gc.R, gc.G, gc.B, 255); // Full brightness
            for (int y = 0; y < 4; y++) {
                for (int x = 0; x < 4; x++) {
                    if (_currentPiece.GetCell(_currentPiece.Rotation, x, y) != 0) {
                        var px = _currentPiece.X + x;
                        var py = ghostY + y;
                        if (py >= 0) {
                            var r1 = new Silk.NET.Maths.Rectangle<int>(offsetX + px * scale, offsetY + py * scale, scale - 1, scale - 1);
                            var r2 = new Silk.NET.Maths.Rectangle<int>(offsetX + px * scale + 1, offsetY + py * scale + 1, scale - 3, scale - 3);
                            _sdl.RenderDrawRect(renderer, ref r1);
                            _sdl.RenderDrawRect(renderer, ref r2);
                        }
                    }
                }
            }
        }

        // Draw Current Piece
        if (_currentPiece != null)
        {
            var color = _currentPiece.GetRenderColor();
            _sdl.SetRenderDrawColor(renderer, color.R, color.G, color.B, 255);
            for (int y = 0; y < 4; y++)
            {
                for (int x = 0; x < 4; x++)
                {
                    if (_currentPiece.GetCell(_currentPiece.Rotation, x, y) != 0)
                    {
                        var px = _currentPiece.X + x;
                        var py = _currentPiece.Y + y;
                        if (py >= 0) 
                        {
                            var r = new Silk.NET.Maths.Rectangle<int>(offsetX + px * scale, offsetY + py * scale, scale - 1, scale - 1);
                            _sdl.RenderFillRect(renderer, ref r);
                        }
                    }
                }
            }
        }

        // Draw UI side panels
        UIRenderer.DrawFramedBox(_sdl, renderer, offsetX - 250, offsetY, 200, 200, 100, 100, 255, "STATS");
        BitmapFont.DrawText(_sdl, renderer, $"LINES {_playerState.TotalLinesCleared}", offsetX - 230, offsetY + 50, 3, 255, 255, 255);
        BitmapFont.DrawText(_sdl, renderer, $"GOLD {_playerState.Gold}", offsetX - 230, offsetY + 100, 3, 255, 255, 0);


        UIRenderer.DrawFramedBox(_sdl, renderer, offsetX + Board.Width * scale + 50, offsetY, 200, 200, 255, 100, 100, "NEXT");
        
        int queueLimit = _playerState.HasClairvoyance ? 3 : 1;
        var qList = _nextPieces.ToList();
        for(int i = 0; i < queueLimit; i++)
        {
            if (i >= qList.Count) break;
            var np = qList[i];
            var col = np.GetRenderColor();
            _sdl.SetRenderDrawColor(renderer, col.R, col.G, col.B, 255);
            for (int y = 0; y < 4; y++) {
                for (int x = 0; x < 4; x++) {
                    if (np.GetCell(0, x, y) != 0) {
                        var r = new Silk.NET.Maths.Rectangle<int>(offsetX + Board.Width * scale + 100 + x * 20, offsetY + 50 + (i*50) + y * 20, 19, 19);
                        _sdl.RenderFillRect(renderer, ref r);
                    }
                }
            }
        }

        UIRenderer.DrawFramedBox(_sdl, renderer, offsetX + Board.Width * scale + 50, offsetY + 250, 250, 300, 100, 255, 100, "INVENTORY");
        int invY = offsetY + 300;
        foreach (var item in _playerState.Inventory)
        {
            BitmapFont.DrawText(_sdl, renderer, item.Name, offsetX + Board.Width * scale + 60, invY, 2, 200, 255, 200);
            invY += 30;
        }
        if (_playerState.HasTheAnvil && _playerState.AnvilCharges > 0)
        {
            BitmapFont.DrawText(_sdl, renderer, "B -> THE ANVIL", offsetX + Board.Width * scale + 60, offsetY + 500, 2, 255, 100, 100);
        }
    }
    // end AI-generated
}

