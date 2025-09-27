namespace csharpcollege
{
    //интерфейсы
    public class Program
    {
        public static void Main(string[] args)
        {
            List<INotifier> notifiers = new List<INotifier>
            {
                new EmailNotifier(),
                new SmsNotifier(),
                new TelegramNotifier()
            };

            foreach (var notifier in notifiers)
            {
                notifier.Send("Интерфейсы — это круто!");
            }
        }

        public interface INotifier
        {
            void Send(string message);
        }

        public class EmailNotifier() : INotifier
        {
            public void Send(string message)
            {
                Console.WriteLine($"Сообщение было отправлено на почту\nСодержание: {message}");
            }
        }
        
        public class SmsNotifier()  : INotifier
        {
            public void Send(string message)
            {
                Console.WriteLine($"Сообщение было отправлено по СМС\nСодержание: {message}");
            }
        }
        
        public class TelegramNotifier()  : INotifier
        {
            public void Send(string message)
            {
                Console.WriteLine($"Сообщение было отправлено по телеграмму\nСодержание: {message}");
            }
        }
    }
}