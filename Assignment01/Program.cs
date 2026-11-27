﻿/*
* Student ID :1690702038
* Name       :Tanuphat
* Section    :129C
* No.        :N/A
* Course     : GI113 Computer Programming (GI)
*/

namespace Assignment01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const string GameTitle = "ADVENTURE OF SKIBIDI";

            var DummyName = "Cameraman";
            var Rank = 'B';
            int Level = 7;
            float DMGcrit = 0.67f;
            double speed = 37.5;
            bool isPlayable = true;

            Console.WriteLine($"<<<<<<<<<<< {GameTitle} >>>>>>>>>>>>");
            Console.WriteLine($"<>Hero Name   : {DummyName}");
            Console.WriteLine($"<>Rank        : {Rank}");
            Console.WriteLine($"<>Level       : {Level}");
            Console.WriteLine($"<>Crit Chance : {DMGcrit}");
            Console.WriteLine($"<>Speed       : {speed}");
            Console.WriteLine($"<>Playable    : {isPlayable}");

            Console.WriteLine($"-<>--<>--<>--<>--<>--<>--<>--<>--<>--<>--<>-");

            double DummyLevelAsDouble = Level;
            Console.WriteLine($"<:>Level as double (implicit): {DummyLevelAsDouble}");

            int staminaTruncated = (int)speed;
            int staminaRounded = Convert.ToInt32(speed);
            Console.WriteLine($"<:>Speed cast   : {staminaTruncated}");
            Console.WriteLine($"<:>Speed Convert   : {staminaRounded}");

            Console.WriteLine($" ____   ___  ____    ____   ___  ____   __   _______ ______   _______ ____  _ \r\n|  _ \\ / _ \\|  _ \\  |  _ \\ / _ \\|  _ \\  \\ \\ / / ____/ ___\\ \\ / / ____/ ___|| |\r\n| | | | | | | |_) | | | | | | | | |_) |  \\ V /|  _| \\___ \\\\ V /|  _| \\___ \\| |\r\n| |_| | |_| |  __/  | |_| | |_| |  __/    | | | |___ ___) || | | |___ ___) |_|\r\n|____/ \\___/|_|     |____/ \\___/|_|       |_| |_____|____/ |_| |_____|____/(_)");
        }
    }
}
        
    

