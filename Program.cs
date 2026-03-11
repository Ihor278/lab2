using System;
using System.Text;

namespace PhoneShop
{
    // =========================
    // Абстрактний продукт (Phone) - частина Abstract Factory
    // =========================
    abstract class Phone
    {
        public string Name;
        public int Price;
        public double Screen;
        public string Processor;
        public int RAM;

        public void ShowInfo()
        {
            Console.WriteLine("Модель: " + Name);
            Console.WriteLine("Ціна: $" + Price);
            Console.WriteLine("Екран: " + Screen + "\"");
            Console.WriteLine("Процесор: " + Processor);
            Console.WriteLine("ОЗУ: " + RAM + " GB");
        }
    }

    // Конкретний продукт Phone
    class ConcretePhone : Phone
    {
        public ConcretePhone(string name, int price, double screen, string processor, int ram)
        {
            Name = name;
            Price = price;
            Screen = screen;
            Processor = processor;
            RAM = ram;
        }
    }

    // =========================
    // Абстрактний продукт (Delivery) - частина Abstract Factory
    // =========================
    abstract class Delivery
    {
        public abstract void ShowDelivery();
    }

    // Конкретні продукти Delivery
    class USADelivery : Delivery
    {
        public override void ShowDelivery()
        {
            Console.WriteLine("Термін доставки: 14 днів");
        }
    }

    class AsiaDelivery : Delivery
    {
        public override void ShowDelivery()
        {
            Console.WriteLine("Термін доставки: 7 днів");
        }
    }

    // =========================
    // Абстрактна фабрика - частина Abstract Factory
    // =========================
    abstract class PhoneFactory
    {
        public abstract Phone CreatePhone(int series, int model);
        public abstract Delivery CreateDelivery();
    }

    // =========================
    // Конкретні фабрики - реалізація Abstract Factory
    // =========================
    class USAFactory : PhoneFactory
    {
        public override Phone CreatePhone(int series, int model)
        {
            // Створення конкретних телефонів США
            if (series == 1)
            {
                if (model == 1) return new ConcretePhone("Nova Lite (USA)", 650, 6.1, "Snapdragon 6 Gen1", 6);
                if (model == 2) return new ConcretePhone("Nova Pro (USA)", 800, 6.5, "Snapdragon 7 Gen2", 8);
                if (model == 3) return new ConcretePhone("Nova Ultra (USA)", 950, 6.7, "Snapdragon 8 Gen1", 12);
            }
            if (series == 2)
            {
                if (model == 1) return new ConcretePhone("Orion Lite (USA)", 700, 6.2, "Snapdragon 7 Gen1", 6);
                if (model == 2) return new ConcretePhone("Orion Pro (USA)", 900, 6.6, "Snapdragon 8 Gen1", 12);
                if (model == 3) return new ConcretePhone("Orion Ultra (USA)", 1100, 6.8, "Snapdragon 8 Gen2", 16);
            }
            if (series == 3)
            {
                if (model == 1) return new ConcretePhone("Titan Lite (USA)", 800, 6.3, "Snapdragon 7+ Gen2", 8);
                if (model == 2) return new ConcretePhone("Titan Pro (USA)", 1050, 6.7, "Snapdragon 8 Gen2", 12);
                if (model == 3) return new ConcretePhone("Titan Ultra (USA)", 1300, 6.9, "Snapdragon 8 Gen3", 16);
            }
            return null;
        }

        public override Delivery CreateDelivery()
        {
            // Створення конкретної доставки США
            return new USADelivery();
        }
    }

    class AsiaFactory : PhoneFactory
    {
        public override Phone CreatePhone(int series, int model)
        {
            // Створення конкретних телефонів Азії
            if (series == 1)
            {
                if (model == 1) return new ConcretePhone("Nova Lite (Asia)", 350, 6.1, "MediaTek G99", 4);
                if (model == 2) return new ConcretePhone("Nova Pro (Asia)", 450, 6.4, "Dimensity 8100", 6);
                if (model == 3) return new ConcretePhone("Nova Ultra (Asia)", 550, 6.6, "Dimensity 8200", 8);
            }
            if (series == 2)
            {
                if (model == 1) return new ConcretePhone("Orion Lite (Asia)", 400, 6.2, "Dimensity 6100", 6);
                if (model == 2) return new ConcretePhone("Orion Pro (Asia)", 520, 6.5, "Dimensity 9000", 8);
                if (model == 3) return new ConcretePhone("Orion Ultra (Asia)", 650, 6.7, "Dimensity 9200", 12);
            }
            if (series == 3)
            {
                if (model == 1) return new ConcretePhone("Titan Lite (Asia)", 500, 6.3, "Dimensity 8200", 8);
                if (model == 2) return new ConcretePhone("Titan Pro (Asia)", 650, 6.6, "Dimensity 9300", 12);
                if (model == 3) return new ConcretePhone("Titan Ultra (Asia)", 800, 6.8, "Dimensity 9400", 16);
            }
            return null;
        }

        public override Delivery CreateDelivery()
        {
            // Створення конкретної доставки Азії
            return new AsiaDelivery();
        }
    }

    // =========================
    // Клієнтський код - використання Abstract Factory
    // =========================
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n=== Інтернет-магазин телефонів ===");
                Console.WriteLine("1 - Замовити телефон");
                Console.WriteLine("0 - Вийти");
                Console.Write("Ваш вибір: ");

                int start = int.Parse(Console.ReadLine());
                if (start == 0)
                    break;

                // =========================
                // Використання Abstract Factory
                // Вибір конкретної фабрики в залежності від країни
                // =========================
                Console.WriteLine("\nОберіть країну виробника:");
                Console.WriteLine("1 - США");
                Console.WriteLine("2 - Азія");
                int country = int.Parse(Console.ReadLine());

                PhoneFactory factory;
                if (country == 1)
                    factory = new USAFactory();  // конкретна фабрика
                else
                    factory = new AsiaFactory(); // конкретна фабрика

                Console.WriteLine("\nОберіть серію телефону:");
                Console.WriteLine("1 - Nova");
                Console.WriteLine("2 - Orion");
                Console.WriteLine("3 - Titan");
                int series = int.Parse(Console.ReadLine());

                Console.WriteLine("\nОберіть модель:");
                Console.WriteLine("1 - Lite");
                Console.WriteLine("2 - Pro");
                Console.WriteLine("3 - Ultra");
                int model = int.Parse(Console.ReadLine());

                // =========================
                // Створення продуктів через Abstract Factory
                // =========================
                Phone phone = factory.CreatePhone(series, model);
                Delivery delivery = factory.CreateDelivery();

                Console.WriteLine("\n=== Інформація про замовлення ===");
                phone.ShowInfo();
                delivery.ShowDelivery();

                Console.WriteLine("\nЗамовлення оформлено!");
                Console.WriteLine("Натисніть будь-яку клавішу щоб повернутись до меню...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}