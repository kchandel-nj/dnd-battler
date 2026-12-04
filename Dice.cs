namespace DndBattler;

public record Dice(int Sides, int Mod)
{
    public int Roll() => Roll(Mod);

    public int Roll(int mod) => Random.Shared.Next(1, Sides + 1) + mod;
}