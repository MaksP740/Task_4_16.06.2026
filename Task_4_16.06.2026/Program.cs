namespace Task_4_Figure
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool work = true;

            while (work)
            {
                Console.WriteLine("\n========== ФІГУРИ ==========");
                Console.WriteLine("1 - Показати всі фігури");
                Console.WriteLine("2 - Створити прямокутник");
                Console.WriteLine("3 - Створити коло");
                Console.WriteLine("4 - Створити прямокутний трикутник");
                Console.WriteLine("0 - Вихід");
                Console.Write("Ваш вибір: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Помилка вводу!");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Figure[] figures =
                        {
                            new Rectangle(5, 4),
                            new Circle(3),
                            new RightTriangle(6, 8)
                        };

                        Console.WriteLine("\nСписок фігур:");

                        foreach (Figure figure in figures)
                        {
                            Console.WriteLine(figure);
                        }
                        break;

                    case 2:
                        Console.Write("Введіть сторону A: ");
                        double a = double.Parse(Console.ReadLine());

                        Console.Write("Введіть сторону B: ");
                        double b = double.Parse(Console.ReadLine());

                        Rectangle rectangle = new Rectangle(a, b);

                        Console.WriteLine(rectangle);
                        break;

                    case 3:
                        Console.Write("Введіть радіус: ");
                        double radius = double.Parse(Console.ReadLine());

                        Circle circle = new Circle(radius);

                        Console.WriteLine(circle);
                        break;

                    case 4:
                        Console.Write("Введіть катет A: ");
                        double sideA = double.Parse(Console.ReadLine());

                        Console.Write("Введіть катет B: ");
                        double sideB = double.Parse(Console.ReadLine());

                        RightTriangle triangle = new RightTriangle(sideA, sideB);

                        Console.WriteLine(triangle);
                        break;

                    case 0:
                        work = false;
                        Console.WriteLine("Програму завершено.");
                        break;

                    default:
                        Console.WriteLine("Такого пункту меню немає.");
                        break;
                }
            }
        }
    }

    abstract class Figure
    {
        public abstract double Area();
    }

    class Rectangle : Figure
    {
        public double SideA { get; set; }
        public double SideB { get; set; }

        public Rectangle(double sideA, double sideB)
        {
            SideA = sideA;
            SideB = sideB;
        }

        public override double Area()
        {
            return SideA * SideB;
        }

        public override string ToString()
        {
            return $"Прямокутник: {SideA} × {SideB}, площа = {Area():F2} м²";
        }
    }

    class Circle : Figure
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public override double Area()
        {
            return Math.PI * Radius * Radius;
        }

        public override string ToString()
        {
            return $"Коло: R = {Radius}, площа = {Area():F2} м²";
        }
    }

    class RightTriangle : Figure
    {
        public double A { get; set; }
        public double B { get; set; }

        public RightTriangle(double a, double b)
        {
            A = a;
            B = b;
        }

        public override double Area()
        {
            return (A * B) / 2;
        }

        public override string ToString()
        {
            return $"Прямокутний трикутник: катети {A} і {B}, площа = {Area():F2} м²";
        }
    }
}