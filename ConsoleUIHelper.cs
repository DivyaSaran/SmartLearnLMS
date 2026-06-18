using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnLMS
{
    public static class ConsoleUiHelper
    {
        public static void DrawHeader(string title)
        {
            Console.Clear();
            string lineText = $"║       {title}       ║";
            string border = new string('═', lineText.Length - 2);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"╔{border}╗");
            Console.WriteLine(lineText);
            Console.WriteLine($"╚{border}╝");
            Console.ResetColor();
            Console.WriteLine();
        }
    }
}
