using KeypadPhone.constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KeypadPhone.utils
{
    public class KeypadPhoneUtil
    {
        private static String output = "";
        private static int key = -1;
        private static int counter = 0;

        public static String OldPhonePad(string inputText)
        {
            bool isLastLetterGp = false;
            output = "";

            for (int i = 0; i < inputText.Length; i++)
            {
                if (inputText[i].ToString() == "*") // logic for delete last letter
                {
                    DeleteLastLetter();
                    continue;
                }
                else if (inputText[i].ToString() == "#")
                {
                    AppendLetter();
                    continue;
                }

                // I've added isLastLetterGp flag to decide whether to append the latter at the end of the loop
                if ((i + 1) == inputText.Length)
                {
                    isLastLetterGp = true;
                }

                if (counter == 0) // I've added this condition to keep track of the first letter
                {
                    TakeFirstLetter(inputText, i);
                } 
                else 
                {
                    if (inputText[i].ToString() == " ") // " " refers to 1 sec pause between same key according to challenge question
                    {
                        AppendLetter();
                    }
                    else
                    {
                        // I've added this condition to check whether the same key is pressed again
                        if (key == int.Parse(inputText[i].ToString()))
                        {
                            counter++;
                        }
                        else // Append the letter when a different key is pressed
                        {
                            AppendLetter();
                            TakeFirstLetter(inputText, i);
                        }
                    }
                }

                // Append the letter since it's the end of the input string
                if (isLastLetterGp)
                {
                    AppendLetter();
                }
            }

            return output;
        }

        /* I've created like these reusable methods below applying OOP concepts
         * for better readability and minimum code redundancy.
         */
        private static void ResetDefaults()
        {
            key = -1;
            counter = 0;
        }

        private static void TakeFirstLetter(string text, int index)
        {
            key = int.Parse(text[index].ToString());
            counter++;
        }

        private static void AppendLetter()
        {
            /* I've added these conditions to filter out the negative keys.
             * For this, I've used if-else-if instead of 2 if-if to reduce unnecessary checks.
             */
            if (key == 0)
            {
                for (int i = 0; i < counter; i++)
                {
                    output += " ";
                }
            }
            else if (key > 0)
            {
                // I've added while loop to implement cycle back feature on the same key [e.g. 222222222#]
                int keyMaxCount = KeypadConstant.capitalKeyCounterData[key].Count;
                while (counter > keyMaxCount)
                {
                    counter -= keyMaxCount;
                }

                // I've extracted the keypad data as a constant to eliminate messy conditions
                string letter = KeypadConstant.capitalKeyCounterData[key][counter];
                output += letter;
            }

            ResetDefaults();
        }

        // I've created the usable method to reduce code lines
        private static void DeleteLastLetter()
        {
            if (counter > 0)
            {
                AppendLetter();
            }

            if (output.Length > 0)
            {
                output = output.Substring(0, output.Length - 1);
            }
        }
    }
}
