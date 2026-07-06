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
            //Task5
            {
                static bool IsEven(int number)
                {
                    return number % 2 == 0;
                }

                static void Main(string[] args)
                {
                    Console.Write("Enter a number: ");
                    int num = Convert.ToInt32(Console.ReadLine());

                    bool result = IsEven(num);

                    if (result)
                    {
                        Console.WriteLine("Even");
                    }
                    else
                    {
                        Console.WriteLine("Odd");
                    }
                }
            }
            //Task6
            {
                static double CalculateArea(double length, double width)
                {
                    return length * width;
                }

                static double CalculatePerimeter(double length, double width)
                {
                    return 2 * (length + width);
                }

                static void Main(string[] args)
                {
                    Console.Write("Enter length: ");
                    double length = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Enter width: ");
                    double width = Convert.ToDouble(Console.ReadLine());

                    double area = CalculateArea(length, width);
                    double perimeter = CalculatePerimeter(length, width);

                    Console.WriteLine("Area = " + area);
                    Console.WriteLine("Perimeter = " + perimeter);
                }
            }
            //Task7
            {
                static string GetGradeLetter(int score)
                {
                    if (score >= 90)
                        return "A";
                    else if (score >= 80)
                        return "B";
                    else if (score <= 70)
                        return "C";
                    else if (score >= 60)
                        return "D";
                    else
                        return "F";
                }

                static void Main(string[] args)
                {
                    Console.Write("Enter your score: ");
                    int score = Convert.ToInt32(Console.ReadLine());

                    string grade = GetGradeLetter(score);

                    Console.WriteLine("Grade = " + grade);
                }
            }
            
    }
}