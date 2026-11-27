namespace excercise4_altitude
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Altitude of position 1: ");
            int altitude1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Altitude of position 2: ");
            int altitude2 = int.Parse(Console.ReadLine());
            int change = altitude2 - altitude1;
            Console.WriteLine("\nChange is: " + change);
        }
    }
}
