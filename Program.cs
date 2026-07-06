namespace sparkToCode;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    

    static void PrintWelcome(string name)
        {
            Console.WriteLine($"Welcome, {name}!");
        }

        static void Main(string[] args)
        {
            Console.Write("Enter your name: ");
            string userName = Console.ReadLine();

            PrintWelcome(userName);
            
            //Task2
            {
                static int Square(int number)
                {
                    return number * number;
                }

                static void Main(string[] args)
                {
                    Console.Write("Enter a number: ");
                    int num = Convert.ToInt32(Console.ReadLine());

                    int result = Square(num);

                    Console.WriteLine("Square = " + result);
                }
            }
            //Task3
            {
                static int Square(int number)
                {
                    return number * number;
                }

                static void Main(string[] args)
                {
                    Console.Write("Enter a number: ");
                    int num = Convert.ToInt32(Console.ReadLine());

                    int result = Square(num);

                    Console.WriteLine("Square = " + result);
                }
            }
            //Task4
            {
                static void DisplayMenu()
                {
                    Console.WriteLine("1) Start");
                    Console.WriteLine("2) Help");
                    Console.WriteLine("3) Exit");
                }

                static void Main(string[] args)
                {
                    DisplayMenu();
                }
            }
    }
}