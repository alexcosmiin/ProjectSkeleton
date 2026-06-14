namespace TheAdventure.Items;

// sistemul de raritate pentru iteme, unde valorile reprezinta drop rate uri
public enum Rarity
{
    Common = 50,
    Rare = 30,
    Epic = 15,
    Legendary = 5
}

// interfata de baza pt ca orice item sa aiba un nume, descriere, raritate, cost si o metoda de aplicare a efectului
public interface IBoost
{
    string Name { get; }
    string Description { get; }
    Rarity Rarity { get; }
    int Cost { get; }
    void Apply(Models.PlayerState state);
}
