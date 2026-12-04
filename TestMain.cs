// Namespaces
namespace DndBattler;

class TestMain
{
    static void Main(string[] args)
    {
        Dice d20 = new Dice(20, 0);
        for (int i = 0; i < 20; i++)
        {
            Console.WriteLine("Roll " + i + ": " + d20.Roll());
        }

        Dice d20Mod = new Dice(20, 5);
        Console.WriteLine("D20: " + d20.Roll());
        Console.WriteLine("D20 Modded: " + d20Mod.Roll());
        Console.WriteLine("D20 + 3: " + d20.Roll(3));
    }
}