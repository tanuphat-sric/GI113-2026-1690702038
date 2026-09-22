/*
* Student ID :1690702038
* Name       :Tanuphat
* Section    :129C
* No.        :N/A
* Course     : GI113 Computer Programming (GI)
*/

using System.ComponentModel.Design;
using System.Reflection.Metadata;

namespace Lab06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //int level = 10;
            /*bool haskey = true;

            Console.Write("Your level (1-99): ");
            bool inputValid = int.TryParse(Console.ReadLine(), out int level);

            if (!inputValid || level < 1 || level > 99)
            {
                Console.WriteLine("Invalid Level");
            }
            else if (level >= 10 && haskey)
            {
                Console.WriteLine("Boss floor unlocked");
            }
            else if (level >= 5)
            {
                if (haskey == true)
                {
                    Console.WriteLine("The door opens.");
                }
                else
                {
                    Console.WriteLine("Locked. Find a key");
                }

            }
            else
            {
                Console.WriteLine("The door stay shut.");
            }*/
            int heroHp = 100;
            int monHp = 60;
            int shoot = 15;
            int def = 14;
            int heal = 25;
            int block = 10;

            Console.WriteLine("==>Survival the zomboi");
            Console.WriteLine("Hero vs. Zombie");
            Console.WriteLine("ACTION 1: SHOOT");
            Console.WriteLine("ACTION 2: BLOCK");
            Console.WriteLine("ACTION 3: HEAL");

            Console.Write("Choose your action (1-3): ");
            bool userInput = int.TryParse(Console.ReadLine(), out int choice);

            if (!userInput || choice < 1 || choice > 3)
            {
                if (choice < 1 || choice > 3)
                {
                    Console.WriteLine("Choose a number between 1-3");
                }
                else
                {
                    Console.WriteLine("Invalid input, please choose number between 1-3 only");
                }
            }
            else if (choice == 1)
            {
                monHp -= shoot;
                if (monHp <= 0)
                {
                    Console.WriteLine("Zombie dead!!");
                }
                else
                {
                    Console.WriteLine($"Hero shoot the zombie, zombie have {monHp} HP Left.");
                }
            }
            else if (choice == 2)
            {
                def += block;
                Console.WriteLine($"Hero is blocking. Hero has {def} Defense now");
            }
            else
            {
                heroHp += heal;
                Console.WriteLine($"Hero heal, Hero now have {heroHp} HP");
            }
        }
    }
}
