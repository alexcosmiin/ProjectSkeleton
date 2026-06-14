using System;

namespace TheAdventure.Items;

// COMMON (50%)
public class Greed : IBoost {
    public string Name => "GREED";
    public string Description => "+50% GOLD FROM CLEARS";
    public Rarity Rarity => Rarity.Common;
    public int Cost => 10;
    
    // ofera 50% mai multi bani la curatarea liniilor
    public void Apply(Models.PlayerState state) { state.GoldMultiplier += 0.5; state.Inventory.Add(this); }
}

public class SnailShell : IBoost {
    public string Name => "SNAIL SHELL";
    public string Description => "SLOWS FALL SPEED";
    public Rarity Rarity => Rarity.Common;
    public int Cost => 10;
    
    // face piesele sa pice mai incet
    public void Apply(Models.PlayerState state) { state.FallSpeedMultiplier *= 1.15; state.Inventory.Add(this); }
}

public class IBeamBias : IBoost {
    public string Name => "I-BEAM BIAS";
    public string Description => "+CHANCE FOR 'I' PIECE";
    public Rarity Rarity => Rarity.Common;
    public int Cost => 10;
    
    // ai sanse mai mari sa iti pice piesa lunga I
    public void Apply(Models.PlayerState state) { state.IBeamBiasLevel++; state.Inventory.Add(this); }
}

// RARE (30%)
public class Discount : IBoost {
    public string Name => "DISCOUNT CARD";
    public string Description => "SHOP ITEMS ARE 20% CHEAPER";
    public Rarity Rarity => Rarity.Rare;
    public int Cost => 25;
    
    // reducere de 20% la tot din shop
    public void Apply(Models.PlayerState state) { state.DiscountMultiplier *= 0.8; state.Inventory.Add(this); }
}

public class ScoreMultiplier : IBoost {
    public string Name => "SCORE MULTIPLIER";
    public string Description => "EXTRA GOLD ON MULTI-CLEARS";
    public Rarity Rarity => Rarity.Rare;
    public int Cost => 25;
    
    // ofera bani extra pentru fiecare obiect colectat
    public void Apply(Models.PlayerState state) { state.ScoreMultiplierLevel++; state.Inventory.Add(this); }
}

public class BottomFeeder : IBoost {
    public string Name => "BOTTOM FEEDER";
    public string Description => "PERIODICALLY CLEARS BOTTOM ROW";
    public Rarity Rarity => Rarity.Rare;
    public int Cost => 25;
    
    // la cateva piese picate, iti sterge automat ultimul rand de jos
    public void Apply(Models.PlayerState state) { state.BottomFeederLevel++; state.Inventory.Add(this); }
}

public class TimeStop : IBoost {
    public string Name => "TIME STOP";
    public string Description => "2 SECONDS OF ZERO GRAVITY";
    public Rarity Rarity => Rarity.Rare;
    public int Cost => 25;
    
    // cand apare o piesa noua, o sa stea pe lo 2 secunde
    public void Apply(Models.PlayerState state) { state.HasTimeStop = true; state.Inventory.Add(this); }
}

// EPIC (15%)
public class DrillPiece : IBoost {
    public string Name => "DRILL PIECE";
    public string Description => "CHANCE TO SPAWN A DRILL";
    public Rarity Rarity => Rarity.Epic;
    public int Cost => 50;
    
    // activeaza probabilitatea sa pice piesa care sparge restul de sub ea
    public void Apply(Models.PlayerState state) { state.HasDrillPiece = true; state.Inventory.Add(this); }
}

public class ComboMaster : IBoost {
    public string Name => "COMBO MASTER";
    public string Description => "CONSECUTIVE CLEARS GIVE 3X GOLD";
    public Rarity Rarity => Rarity.Epic;
    public int Cost => 50;
    
    // tripleaza banii primiti pentru curatari consecutive
    public void Apply(Models.PlayerState state) { state.ComboMasterLevel += 2; state.Inventory.Add(this); }
}

public class GhostBlock : IBoost {
    public string Name => "GHOST BLOCK";
    public string Description => "SHOWS WHERE PIECE WILL LAND";
    public Rarity Rarity => Rarity.Epic;
    public int Cost => 50;
    
    // afiseaza o umbra unde va ateriza piesa
    public void Apply(Models.PlayerState state) { state.HasGhostBlock = true; state.Inventory.Add(this); }
}

public class GoldenTouch : IBoost {
    public string Name => "GOLDEN TOUCH";
    public string Description => "10% CHANCE FOR GOLDEN BLOCKS";
    public Rarity Rarity => Rarity.Epic;
    public int Cost => 50;
    
    // sanse mici sa iti pice piese de aur; 
    public void Apply(Models.PlayerState state) { state.HasGoldenTouch = true; state.Inventory.Add(this); }
}

// LEGENDARY (5%)
public class LineBlast : IBoost {
    public string Name => "LINE BLAST";
    public string Description => "CLEARS LINE ABOVE AS WELL";
    public Rarity Rarity => Rarity.Legendary;
    public int Cost => 100;
    
    // daca stergi o linie, automat explodeaza si linia deasupra ei
    public void Apply(Models.PlayerState state) { state.HasLineBlast = true; state.Inventory.Add(this); }
}

public class GravityWell : IBoost {
    public string Name => "GRAVITY WELL";
    public string Description => "FLOATING BLOCKS FALL DOWN";
    public Rarity Rarity => Rarity.Legendary;
    public int Cost => 100;
    
    // blocurile ramase in aer vor pica in golurile de sub ele
    public void Apply(Models.PlayerState state) { state.HasGravityWell = true; state.Inventory.Add(this); }
}

public class TheAnvil : IBoost {
    public string Name => "THE ANVIL";
    public string Description => "PRESS B TO CRUSH TOP 3 ROWS";
    public Rarity Rarity => Rarity.Legendary;
    public int Cost => 100;
    
    // apesi B pentru a distruge primele 3 randuri
    public void Apply(Models.PlayerState state) { state.HasTheAnvil = true; state.AnvilCharges += 3; state.Inventory.Add(this); }
}

public class Clairvoyance : IBoost {
    public string Name => "CLAIRVOYANCE";
    public string Description => "SEE 3 NEXT PIECES";
    public Rarity Rarity => Rarity.Legendary;
    public int Cost => 100;
    
    // afiseaza urmatoarele 3 piese
    public void Apply(Models.PlayerState state) { state.HasClairvoyance = true; state.Inventory.Add(this); }
}
