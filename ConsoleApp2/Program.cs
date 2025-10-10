namespace csharpcollege
{
    //структуры
    public class Program
    {
        public static void Main(string[] args)
        {
            Point p1 = new Point(20, 30);
            Point p2 = new Point(30, 50);
            p1.distance();
            p2.distance();
            Console.WriteLine("");
            
            Rectangle r1 = new Rectangle(50, 30);
            r1.CalculatePerimitr();
            r1.CalculatePloshad();
            Console.WriteLine("");
            
            Book b1 = new Book("Война и мир","Толстой","1980");
            
            b1.info();
            Console.WriteLine("");

            Color red = new Color(255, 0, 0);
            red.WriteColor();
            Console.WriteLine("");

            SimpleData date1 = new SimpleData(10, 8, 2000);
            date1.IsLeapYear();
            Console.WriteLine("");
            
            
        }
    }
    
    //Уровень 1 
    public struct Point
    {
        public int X;
        public int Y;
        public double amount;

        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void distance()
        {
            amount = Y - X;
            Console.WriteLine($"Дистанция между точками: {amount}");
        }
    }


    public struct Rectangle
        {
            public int Width;
            public int Height;
            public int Ploshad;
            public int Perimitr;

            public Rectangle(int width, int height)
            {
                Width = width;
                Height = height;
            }

            public void CalculatePloshad()
            {
                Ploshad = Width * Height;
                Console.WriteLine($"Площадь треугольника: {Ploshad}");
            }

            public void CalculatePerimitr()
            {
                Perimitr = 2*(Height + Width);
                Console.WriteLine($"Периметр треугольника: {Perimitr}");
            }
        }

        public struct Book
        {
            public string Title;
            public string Author;
            public string Year;

            public Book(string title, string author, string year)
            {
                Title = title;
                Author = author;
                Year = year;
            }

            public void info()
            {
                Console.WriteLine($"Информация о книге:\n" +
                                  $"Название: {Title}\n" +
                                  $"Автор: {Author}\n" +
                                  $"Год издания: {Year}");
            }
            
        }
        // Уровень 2 
        public struct Color
        {
            public byte r;
            public byte g;
            public byte b;

            public Color(byte R, byte G, byte B)
            {
                R = r;
                g = g;
                b = b;
            }
            
            public string ToHex() => $"{r:X2}{g:X2}{b:X2}";
            public override string ToString() => $"RGB({r}, {g}, {b})";

            public void WriteColor()
            {
                Console.WriteLine($"Ваш цвет: {ToHex()}");
            }
        }

        public struct SimpleData
        {
            public int Day;
            public int Month;
            public double Year;

            public SimpleData(int day, int month, double year)
            {
                Day = day;
                Month = month;
                Year = year;
            }

            public void IsLeapYear()
            {
                if (Year % 4 == 0 && Year % 100 != 0 || Year % 400 == 0)
                {
                    Console.WriteLine($"Год {Year} является высокосным");
                }
                else
                {
                    Console.WriteLine($"Год {Year} не является высокосным");
                }
            }
        }
        
        //Уровень 3
        public struct Vector2d
        {
            public double X;
            public double Y;
            public double result;
            
            public Vector2d(double X, double Y)
            {
                this.X = X;
                this.Y = Y;
            }

            public void Length()
            {
                result =  Math.Pow()
            }
        }

        public struct Money()
        {
            public double Rubles;
            public double Kopecka;
            
            
        }
}