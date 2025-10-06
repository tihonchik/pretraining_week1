public class Program
{
    static void Main()
    {
        do
        {
            double a = 0;
            double b = 0;
            string operation = "";
            while (true)
            {
                Console.Write("Write first number: ");
                string first = Console.ReadLine() ?? "";
                if (double.TryParse(first, out a))
                {
                    break;
                }
                Console.WriteLine("incorrect first number");
            }

            while (true)
            {
                Console.Write("Write math operation from +, -, *, /: ");
                operation = Console.ReadLine() ?? "";
                string[] allowedOperations = ["+", "-", "/", "*"];
                if (allowedOperations.Contains(operation))
                {
                    break;
                }
                Console.WriteLine("incorrect math operation");
            }

            while (true)
            {
                Console.Write("Write second number: ");
                string second = Console.ReadLine() ?? "";
                if (double.TryParse(second, out b) && !(b == 0 && operation == "/"))
                {
                    break;
                }
                Console.WriteLine("incorrect second number");
            }

            double result = 0;
            switch (operation)
            {
                case "+":
                    {
                        result = a + b;
                    }
                    break;
                case "-":
                    {
                        result = a - b;
                    }
                    break;
                case "*":
                    {
                        result = a * b;
                    }
                    break;
                case "/":
                    {
                        result = a / b;
                    }
                    break;
            }
            Console.WriteLine($"Result {a} {operation} {b} = {result}");

            string choice = "";
            while (true)
            {
                Console.Write("Do you want continue? (y, n): ");
                choice = Console.ReadLine() ?? "";
                if (choice == "n" || choice == "y")
                {
                    break;
                }

            }
            if (choice == "n")
            {
                break;
            }

            Console.Clear();
        } while (true);

    }
}