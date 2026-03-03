namespace ConsoleApp21
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Починаємо готувати сніданок...\n");

            var coffeeTask = PourCoffeeAsync();
            var eggsTask = FryEggsAsync(2);
            var baconTask = FryBaconAsync(3);
            var toastTask = MakeToastWithJamAsync(2);
            var juiceTask = PourJuiceAsync();

            await Task.WhenAll(coffeeTask, eggsTask, baconTask, toastTask, juiceTask);

            Console.WriteLine("\nСніданок готовий!");
            Console.ReadLine();
        }

        static async Task<CoffeeCup> PourCoffeeAsync()
        {
            Console.WriteLine("Наливаємо каву...");
            await Task.Delay(1000);
            Console.WriteLine("Кава готова!");
            return new CoffeeCup();
        }

        static async Task<Egg> FryEggsAsync(int count)
        {
            Console.WriteLine($"Готуємо {count} яєць...");
            await Task.Delay(2000);
            Console.WriteLine("Яйця готові!");
            return new Egg();
        }

        static async Task<Bacon> FryBaconAsync(int slices)
        {
            Console.WriteLine($"Смажимо {slices} шматків бекону...");
            await Task.Delay(3000);
            Console.WriteLine("Бекон готовий!");
            return new Bacon();
        }

        static async Task<Toast> MakeToastWithJamAsync(int slices)
        {
            Console.WriteLine($"Підсмажуємо {slices} тости...");
            await Task.Delay(1500);
            Console.WriteLine("Тости готові!");

            Console.WriteLine("Намазуємо варення...");
            await Task.Delay(1000);
            Console.WriteLine("Тости з варенням готові!");

            return new Toast();
        }

        static async Task<Juice> PourJuiceAsync()
        {
            Console.WriteLine("Наливаємо сік...");
            await Task.Delay(1000);
            Console.WriteLine("Сік готовий!");
            return new Juice();
        }
    }
        class CoffeeCup { }
        class Egg { }
        class Bacon { }
        class Toast { }
        class Juice { }
    }

