namespace csharpcollege
{
    //структуры
    public class Program
    {
        public static void Main(string[] args)
        {
            Box<int> number = new Box<int>();
            Box<string> string1 = new Box<string>();
            number.Set(15);
            string1.Set("hello");
            Console.WriteLine($"{number.Get()}, {string1.Get()}");
            
            int x = 1, y = 2;
            Utils.Swap(ref x, ref y); 

            string s1 = "A", s2 = "B";
            Utils.Swap(ref s1, ref s2); 
            
            Pair<int, string> p = new Pair<int, string>();
            p.First = 1;
            p.Second = "One";
            
        }
        
        
        public class Box<T>
        {
            public T Item;
                
                public void Set(T Item)
            {
                this.Item = Item;
            }

            public T Get()
            {
                return this.Item;
            }
        }
        
        class Utils
        {
            public static void Swap<T>(ref T a, ref T b)
            {
                T temp = a;
                a = b;
                b = temp;
            }
        }
        
        class Pair<T1, T2>
        {
            public T1 First;
            public T2 Second;
            
        }
    }
}