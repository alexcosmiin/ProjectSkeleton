using System.Collections.Generic;
using TheAdventure.Items;

namespace TheAdventure.Models;

// clasa care tine toata starea jucatorului: bani, iteme, buff-uri etc. (este salvata in json)
public class PlayerState
{
    // banii si scorul (liniile)
    public int Gold { get; set; } = 0;
    public int TotalLinesCleared { get; set; } = 0;

    // Multipliers (de baza sunt 1)
    public double GoldMultiplier { get; set; } = 1.0;
    public double FallSpeedMultiplier { get; set; } = 1.0;
    public double DiscountMultiplier { get; set; } = 1.0;
    
    // Stackable Passives
    public int IBeamBiasLevel { get; set; } = 0;
    public int BottomFeederLevel { get; set; } = 0;
    public int ScoreMultiplierLevel { get; set; } = 0;
    public int ComboMasterLevel { get; set; } = 0;

    // Unique Passives (le ai sau nu le ai, true/false)
    public bool HasTimeStop { get; set; }
    public bool HasDrillPiece { get; set; }
    public bool HasGhostBlock { get; set; }
    public bool HasGoldenTouch { get; set; }
    public bool HasLineBlast { get; set; }
    public bool HasGravityWell { get; set; }
    public bool HasClairvoyance { get; set; }
    public bool HasTheAnvil { get; set; }

    public int AnvilCharges { get; set; } = 1;

    [System.Text.Json.Serialization.JsonIgnore]
    public List<IBoost> Inventory { get; set; } = new List<IBoost>();
}
