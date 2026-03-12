namespace ConsoleApp7
{
    internal class Program
    {

        public enum Planet
        {
            Earth,
            Jupiter,
            Mars
        }
        static double GetGravity(Planet p)
        {
            switch (p)
            {
                case Planet.Earth:
                    return 1.0;
                case Planet.Mars:
                    return 0.38;
                case Planet.Jupiter:
                    return 2.34;
                default:
                    return 1.0;
            }
        }

        static void Main(string[] args)
        {
            Console.Write("Enter your weight on Earth: ");
            double earthWeight = Convert.ToDouble(Console.ReadLine());

            foreach (Planet p in Enum.GetValues(typeof(Planet)))
            {
                double newWeight = earthWeight * GetGravity(p);
                Console.WriteLine($"Weight on {p} = {newWeight}");
            }
        }
    }
}
