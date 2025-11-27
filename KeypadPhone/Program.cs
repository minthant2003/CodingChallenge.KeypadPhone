using KeypadPhone.utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KeypadPhone
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine(
                    "HELLO! I AM OLD KEYPAD PHONE...\n" +
                    "Type 'exit' to quit...\n\n" +
                    "Please enter the keypad string (e.g. 33#)..."
                );

                string input = Console.ReadLine();
                if (input.ToLower() == "exit")
                {
                    Console.WriteLine("Exiting program...");
                    break;
                }

                String outputText = KeypadPhoneUtil.OldPhonePad(input);
                Console.WriteLine($"Output Text: {outputText}");

                Console.WriteLine("\n_______________________________________________________\n");
            }
        }
    }
}
