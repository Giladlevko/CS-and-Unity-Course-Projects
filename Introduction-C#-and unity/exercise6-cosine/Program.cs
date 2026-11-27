namespace exercise6_cosine
{
    internal class Program
    {
        static void Main(string[] args)
        {
        Console.WriteLine("Enter angle in degrees to get the cosine: ");
        float degree = float.Parse(Console.ReadLine());
        float cosine = MathF.Cos(degree * MathF.PI / 180);
        Console.WriteLine("The cosine is: " + cosine);
        }
    }
}
