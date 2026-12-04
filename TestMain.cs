// Libraries
using System;

class TestMain
{
    static void Main(String[] args)
    {
        Dice d20 = new Dice(20, 0);
        for (int i = 0; i < 20; i++)
        {
            Console.WriteLine("Roll " + i + ": " + d20.roll());
        }

        Dice d20mod = new Dice(20, 5);
        Console.WriteLine("D20: " + d20.roll());
        Console.WriteLine("D20 Modded: " + d20mod.roll());
        Console.WriteLine("D20 + 3: " + d20.roll(3));
    }
}