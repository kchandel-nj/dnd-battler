public record Dice(int sides, int mod) {

    public int roll()
    {
        return Random.Shared.Next(1, (sides + 1)) + mod;
    }

    public int roll(int mod)
    {
        return Random.Shared.Next(1, (sides + 1)) + mod;
    }
}