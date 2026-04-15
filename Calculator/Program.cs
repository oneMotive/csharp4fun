namespace MyNamespace
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number");
            int x = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter another number");
            int y = int.Parse(Console.ReadLine());
            Console.WriteLine("Pick your arithmetic");
            string[] operationsArray = ["Add", "Subtract", "Multiply", "Divide"];
            foreach (string operation in operationsArray)
            {
                Console.WriteLine(operation);
            }
            string userChoice = Console.ReadLine();
            Console.WriteLine("You chose " + userChoice);
            //int result = Addition.Add(x, y);
            int result = userChoice switch
            {
                "Add" => Addition.Add(x, y),
                "Subtract" => Subtraction.Subtract(x, y),
                "Multiply" => Multiplication.Multiply(x, y),
                "Divide" => Division.Divide(x, y),
                _ => 0
            };
            Console.WriteLine("Answer is " + result);
        }
    }
    
    class Addition
    {
        public static int Add(int x, int y)
        {
            return x + y;
        }
    }
    class Subtraction
    {
        public static int Subtract(int x, int y)
        {
            return x - y; 
        }
    }
    class Multiplication
    {
        public static int Multiply(int x, int y)
        {
            return x * y;
        }
    }
    class Division
    {
        public static int Divide(int x, int y)
        {
            return x / y;}
    }
    
};

