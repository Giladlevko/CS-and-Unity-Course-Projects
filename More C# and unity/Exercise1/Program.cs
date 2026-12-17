namespace Exercise1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool is_valid_input = false;
            while (!is_valid_input)
            {
                Console.WriteLine(
                "Use keys 1-4 to choose a menu option!\n\n" +
                "**************\n" +
                "Menu:\n" +
                "1 - New Game\n" +
                "2 - Load Game\n" +
                "3 - Options\n" +
                "4 - Quit\n" +
                "n* *************\n"
                );

                int.TryParse(Console.ReadLine() ,out int option);
                is_valid_input = true;
                switch (option)
                {
                    case 1: Console.WriteLine("Creating Game...\n");break;
                    case 2: Console.WriteLine("Loading Game...\n"); break;
                    case 3: Console.WriteLine("Loading Options...\n"); break;
                    case 4: Console.WriteLine("Quiting...\n"); break;
                    default: 
                        Console.WriteLine("Invalid input!\n");
                        is_valid_input = false;
                        break;
                }

            }
        }
    }
}
