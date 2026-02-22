namespace Hex
{
    using System.Text.RegularExpressions;
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Hex!");
            /*^ → start of string

            # → literal #

            [0-9A-Fa-f]{6} → six hex characters

            $ → end of string

            This will only match valid hex color strings.*/

            //string testHex = "#adrtgh2";


        }

        public static string HexValidator(string x)
        {
            string inputHex = Console.ReadLine();
            bool isValid = Regex.IsMatch(inputHex, "^#[0-9A-Fa-f]{6}$");

            if (isValid != true)
            {
                Console.Error.WriteLine("Wrong Hex");
            }

            return isValid;
        }

    }
}
