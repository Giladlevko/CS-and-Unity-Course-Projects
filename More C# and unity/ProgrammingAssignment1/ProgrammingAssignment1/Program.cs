using System;

namespace ProgrammingAssignment1
{
    // IMPORTANT: Only add code in the section
    // indicated below. The code I've provided
    // makes your solution work with the 
    // automated grader on Coursera

    /// <summary>
    /// Programming Assignment 1
    /// </summary>
    class Program
    {
        // number to classify
        static int number;

        /// <summary>
        /// Programming Assignment 1
        /// </summary>
        /// <param name="args">command-line args</param>
        static void Main(string[] args)
        {
            // loop while there's more input
            string input = Console.ReadLine();
            while (input[0] != 'q')
            {
                // extract number from string
                GetInputValueFromString(input);

                // Add your code between this comment
                // and the comment below. You can of
                // course add more space between the
                // comments as needed
                if (is_even(number))
                {
                    System.Console.Write("e ");
                }
                else
                {
                    System.Console.Write("o ");
                }
                if (number == 0)
                {
                    System.Console.Write("0");
                }
                else if (number > 0) {
                    System.Console.Write("1");
                }
                else
                {
                    System.Console.Write("-1");
                }
                System.Console.WriteLine("");


                // Don't add or modify any code below
                // this comment
                input = Console.ReadLine();
            }
        }

        /// <summary>
        /// Extracts the number from the given input string
        /// </summary>
        /// <param name="input">input string</param>
        static void GetInputValueFromString(string input)
        {
            number = int.Parse(input);
        }

        static bool is_even(int num)
        {
            return (num % 2 == 0);
        }
    }
}
