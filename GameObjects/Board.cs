using System.Collections.Generic;
using System.Linq;

namespace TheAdventure.GameObjects;

// clasa care gestioneaza logica tablei de joc, coliziunile si curatarea liniilor
public class Board
{
    public int Width { get; } = 10;
    public int Height { get; } = 20;

    // matricea tablei de joc (daca e null, casuta e goala)
    public (byte R, byte G, byte B)?[,] Grid { get; private set; } = new (byte R, byte G, byte B)?[10, 20];

    // verifica daca o piesa poate fi plasata intr-o anumita pozitie fara sa se suprapuna cu altele
    public bool IsValidPosition(Tetromino piece, int testX, int testY, int testRotation)
    {
        for (int y = 0; y < 4; y++)
        {
            for (int x = 0; x < 4; x++)
            {
                // verificam daca exista bloc in piesa la pozitia asta
                if (piece.GetCell(testRotation, x, y) != 0)
                {
                    int boardX = testX + x;
                    int boardY = testY + y;

                    // daca piesa iese de pe ecran sau atinge baza
                    if (boardX < 0 || boardX >= Width || boardY >= Height) return false;

                    // daca a lovit o alta piesa deja asezata
                    if (boardY >= 0 && Grid[boardX, boardY].HasValue)
                        return false;
                }
            }
        }
        return true;
    }

    // lipeste permanent o piesa de tabla dupa ce nu mai poate cobori
    public void LockTetromino(Tetromino t)
    {
        for (int y = 0; y < 4; y++)
        {
            for (int x = 0; x < 4; x++)
            {
                if (t.GetCell(t.Rotation, x, y) != 0)
                {
                    int bx = t.X + x;
                    int by = t.Y + y;
                    if (bx >= 0 && bx < Width && by >= 0 && by < Height)
                    {
                        Grid[bx, by] = t.Color;
                    }
                }
            }
        }
    }

    // AI-generated
    // scaneaza tabla si elimina liniile complete, returnand numarul de linii curatate
    public int ClearFullLines(bool lineBlast, bool gravityWell)
    {
        var fullLines = new List<int>();

        // cautam liniile care sunt complete
        for (int y = 0; y < Height; y++)
        {
            bool isFull = true;
            for (int x = 0; x < Width; x++)
            {
                if (!Grid[x, y].HasValue) { isFull = false; break; }
            }
            if (isFull) fullLines.Add(y);
        }

        if (fullLines.Count == 0) return 0;

        if (lineBlast)
        {
            var extraLines = new HashSet<int>(fullLines);
            foreach (var y in fullLines)
            {
                if (y > 0 && Enumerable.Range(0, Width).Any(x => Grid[x, y - 1].HasValue)) 
                {
                    extraLines.Add(y - 1); // Also clear line above, if it's not empty
                }
            }
            fullLines = extraLines.ToList();
            fullLines.Sort();
        }

        int linesCleared = fullLines.Count;

        // Lines that are NOT cleared
        var linesToKeep = Enumerable.Range(0, Height)
            .Where(y => !fullLines.Contains(y))
            .ToList();

        // Reconstruct grid
        var newGrid = new (byte R, byte G, byte B)?[Width, Height];
        int targetY = Height - 1;

        for (int i = linesToKeep.Count - 1; i >= 0; i--)
        {
            int sourceY = linesToKeep[i];
            for (int x = 0; x < Width; x++)
            {
                newGrid[x, targetY] = Grid[x, sourceY];
            }
            targetY--;
        }

        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                Grid[x, y] = newGrid[x, y];
            }
        }

        // daca avem gravity well activ, facem ca piesele sa cada in golurile ramase
        if (gravityWell)
        {
            ApplyGravityWell();
        }

        return linesCleared;
    }

    // logica speciala pentru a face blocurile din aer sa cada in golurile de sub ele
    private void ApplyGravityWell()
    {
        for (int x = 0; x < Width; x++)
        {
            int writeY = Height - 1;
            for (int readY = Height - 1; readY >= 0; readY--)
            {
                if (Grid[x, readY].HasValue)
                {
                    var val = Grid[x, readY];
                    Grid[x, readY] = null;
                    Grid[x, writeY] = val;
                    writeY--;
                }
            }
        }
    }
    // end AI-generated

    // distruge fortat un anumit numar de randuri din partea de sus a blocului
    public void CrushTopRows(int count)
    {
        // gasim cel mai inalt bloc
        int topY = Height;
        for (int y = 0; y < Height; y++) {
            for (int x = 0; x < Width; x++) {
                if (Grid[x, y].HasValue) {
                    topY = Math.Min(topY, y);
                }
            }
        }
        
        if (topY == Height) return; // daca tabla este goala
        
        // stergem randurile de sus
        for (int y = topY; y < Math.Min(Height, topY + count); y++) {
            for (int x = 0; x < Width; x++) {
                Grid[x, y] = null;
            }
        }
    }

    // sterge fortat ultimul rand de jos si coboara totul
    public void ClearBottomLine()
    {
        for (int y = Height - 1; y > 0; y--)
        {
            for (int x = 0; x < Width; x++)
            {
                Grid[x, y] = Grid[x, y - 1];
            }
        }
        for (int x = 0; x < Width; x++)
        {
            Grid[x, 0] = null;
        }
    }
}
