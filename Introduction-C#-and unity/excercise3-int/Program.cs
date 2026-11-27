namespace excercise3_int
{
    internal class Program
    {
        /// <summary>
        /// int Data Type test
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            const int MyAge = 18;
            const int MyLifeExpectancy = 20;
            int yearsLeft = MyLifeExpectancy - MyAge;
            const int DaysInYear = 365;
            int daysLeft = yearsLeft * DaysInYear;
            Console.WriteLine("Years left to live: " + yearsLeft);
            Console.WriteLine("Days left: " + daysLeft);
        }
    }
}
