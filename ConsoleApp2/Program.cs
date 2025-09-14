namespace csharpcollege
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Первое задание:");
            Book b = new Book();
            b.title = "Война и мир";
            b.pages = 1000;
            b.BookInfo();
            
            Console.Write("");
            Console.WriteLine("Второе задание");
            b.ChangeBookTitle(b);
            b.ReassignBook(b);
            
            Console.Write("");
            Console.WriteLine("третье задание");
            
            Rectangle r = new Rectangle();
            r.Width = 5;
            r.Length = 10;
            r.Area();
            
            Console.Write("");
            Console.WriteLine("четвертое задание");
            
            Student s1 = new Student();
            s1.Name = "Никита";
            s1.Grade = 3;
            s1.Print();
            
            
            Console.Write("");
            Console.WriteLine("пятое задание");
            
            workers w1  = new workers();
            workers w2 = new workers();
            w1.name = "Василий Петрович";
            w1.Salary = 25000;
            w1.print();
        }
        
    }
    //1 задание и 2 задание
    public class Book
    {
        public string title;
        private int _pages;
        public int pages
        {
            get { return _pages;}
            set
            {
                if (value <= 1)
                {
                    throw new ArgumentException("У вас не может быть такой книги");
                }
                _pages = value;
            }
        }
        public void BookInfo()
        {
            Console.WriteLine($"Информация о книге:\nНазвание:{title}\nСтраниц:{_pages}");
        }
        
        public void ChangeBookTitle(Book b)
        {
            if (b.title != null)
            {
                string newname;
                newname = "Бебебе какая-то книга";
                b.title = newname;
                Console.WriteLine($"Новое название книги: {b.title}");
            }       
        }
        
        public void ReassignBook(Book b)
        {
            b = new Book();
            b.title = "Преступление и наказание";
            b.pages = 500;
            Console.WriteLine($"Внутри ReassignBook: {b.title}");
        }
    }
    
    //3 задание
    public class Rectangle
    {
        private int _width;
        private int _length;

        public int Width
        {
            get { return _width; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("У вас не может быть нулевого значения");
                }
                _width = value;
            }
        }
        
        public int Length
        {
            get { return _length; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("У вас не может быть нулевого значения");
                }
                _length = value;
            }
        }

        public void Area()
        {
            int final;
            final = Width * Length;
            Console.WriteLine($"Площадь прямоугольника: {final}");
        }
    }
    //4 задание
    public class Student
    {
        public string Name;
        private int _Grade;

        public int Grade
        {
            get { return _Grade; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Введите оценку от 1 до 5");
                }
                else if (value > 5)
                {
                    throw new ArgumentException("Введите оценку от 1 до 5");
                }
                _Grade = value;
            }
        }

        public void Print()
        {
            Console.WriteLine($"Студент: {Name}, оценка: {Grade}");
        }
    }

    //5 задание 
    public class workers
    {
        public string name;
        private int _Salary;

        public int Salary
        {
            get { return _Salary; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Зарплата не может быть меньше или равной нулю");
                }
                _Salary =  value; 
            }
        }

        public void print()
        {
            Console.WriteLine($"Работник: {name}\nЗарплата: {Salary}");
        }
    }
    
}