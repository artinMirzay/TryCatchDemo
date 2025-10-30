namespace TryCatchDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*int x;
            int y;
            int result;

            try
            {
                Console.Write("Enter first number: ");
                x = Int32.Parse(Console.ReadLine());

                Console.Write("Enter second number: ");
                y = Int32.Parse(Console.ReadLine());

                result = x / y;

                Console.WriteLine("The result is: " + result);

            }
            catch (FormatException e)
            {
                Console.WriteLine($"\nInput was in wrong format...\n\n{e}");
            } catch (DivideByZeroException e)
            {
                Console.WriteLine($"\nCannot divide by 0...\n\n{e}");
            }

            //e.Message is a good way to catch all Exceptions, but will be more generic.
            //(not recommended in group projects)*/

            List<string> list = new List<string>() { "Potato", "Onion", "Mushroom", "Snickers", "Pants" };

            Console.Write("Choose a product: ");

            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {list[i]}");
            }

            try
            {
                int choice = Int32.Parse(Console.ReadLine());
                Console.WriteLine($"You choose the product {list[choice - 1]} ");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            Console.ReadKey();

        }
    }
}
