namespace Homework_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задание 1
            
            Console.Write("Введите первое целое число: ");
            int chislo1 = int.Parse(Console.ReadLine());

            Console.Write("Введите второе целое число: ");
            int chislo2 = int.Parse(Console.ReadLine());

            Console.WriteLine($"Сумма: {chislo1} + {chislo2} = {chislo1 + chislo2}");
            Console.WriteLine($"Разность: {chislo1} - {chislo2} = {chislo1 - chislo2}");
            Console.WriteLine($"Произведение: {chislo1} * {chislo2} = {chislo1 * chislo2}");

            if (chislo2 != 0)
            {
                double chastnoe = (double)chislo1 / chislo2;
                Console.WriteLine($"Частное: {chislo1} / {chislo2} = {chastnoe:F2}");
            }
            else
            {
                Console.WriteLine("Частное: деление на ноль невозможно!");
            }

            // Заданиерапврвап 2
            
            Console.Write("Введите ваше имя: ");
            string imya = Console.ReadLine();

            Console.Write("Введите ваш возраст: ");
            int vozrast = int.Parse(Console.ReadLine());

            Console.Write("Введите ваш любимый язык программирования: ");
            string yazyk = Console.ReadLine();

            Console.WriteLine($"Привет, {imya}!");
            Console.WriteLine($"Тебе {vozrast} лет.");
            Console.WriteLine($"Твой любимый язык программирования — {yazyk}.");

          
            // Заданиеееееее 3
            Console.Write("Введите коэффициент a: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Введите коэффициент b: ");
            int b = int.Parse(Console.ReadLine());

            Console.Write("Введите коэффициент c: ");
            int c = int.Parse(Console.ReadLine());

            int x = 5;
            double resultat = a * x * x + b * x + c;

            Console.WriteLine($"f({x}) = {a}*{x}² + {b}*{x} + {c} = {resultat}");

            
            Console.WriteLine("=== ПЕРСОНАЛЬНЫЙ ПРОФИЛЬ ===");
            Console.Write("Введите ваше имя: ");
            string imyaPolzovatelya = Console.ReadLine();

            Console.Write("Введите ваш возраст: ");
            int vozrastPolzovatelya = int.Parse(Console.ReadLine());

            Console.Write("Введите ваш город проживания: ");
            string gorod = Console.ReadLine();

            Console.Write("Введите ваше любимое число: ");
            int lyubimoeChislo = int.Parse(Console.ReadLine());

            Console.Write("Введите температуру в градусах Цельсия за окном: ");
            double temperatura = double.Parse(Console.ReadLine());
            
            int vozrastCherezGod = vozrastPolzovatelya + 1;
            int kvadratChisla = lyubimoeChislo * lyubimoeChislo;
            double farengeit = temperatura * 9 / 5 + 32;
           
            Console.WriteLine($"\nПривет, {imyaPolzovatelya}!");
            Console.WriteLine($"Сейчас тебе {vozrastPolzovatelya} лет, а через год будет {vozrastCherezGod} лет.");
            Console.WriteLine($"Ты живешь в городе {gorod}.");
            Console.WriteLine($"Квадрат твоего любимого числа {lyubimoeChislo} = {kvadratChisla}.");
            Console.WriteLine($"Температура {temperatura}°C = {farengeit:F1}°F");

            
        }
    }
}
