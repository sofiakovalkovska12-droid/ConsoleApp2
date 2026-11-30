using System;
using System.Collections.Generic;

namespace ClothingStoreSimulation
{
    // 1. АБСТРАКЦІЯ: Абстрактний базовий клас задає загальний контракт для всіх товарів
    public abstract class ClothingItem
    {
        // 2. ІНКАПСУЛЯЦІЯ: Приватні поля приховують внутрішній стан об'єкта
        private string _name;
        private decimal _price;
        private string _size;

        public string Name
        {
            get { return _name; }
            protected set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Назва товару не може бути порожньою.");
                }
                _name = value;
            }
        }

        public decimal Price
        {
            get { return _price; }
            protected set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Ціна товару не може бути від'ємною.");
                }
                _price = value;
            }
        }

        public string Size
        {
            get { return _size; }
            protected set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _size = "Універсальний";
                }
                else
                {
                    _size = value;
                }
            }
        }

        protected ClothingItem(string name, decimal price, string size)
        {
            Name = name;
            Price = price;
            Size = size;
        }

        // Абстрактний метод — кожен дочірній клас реалізує свою категорію
        public abstract string GetCategory();

        // 3. ПОЛІМОРФІЗМ: Віртуальний метод розрахунку підсумкової ціни
        public virtual decimal CalculatePrice()
        {
            return Price;
        }

        // 3. ПОЛІМОРФІЗМ: Віртуальний метод виводу інформації про товар
        public virtual void DisplayInfo()
        {
            Console.WriteLine("Категорія: " + GetCategory() +
                              " | Назва: " + Name +
                              " | Базова ціна: " + Price + " грн" +
                              " | Ціна зі змінами: " + CalculatePrice() + " грн" +
                              " | Розмір: " + Size);
        }
    }

    // 4. НАСЛІДУВАННЯ + ПОЛІМОРФІЗМ: Куртка
    public class Jacket : ClothingItem
    {
        private bool _isWaterproof;

        public bool IsWaterproof
        {
            get { return _isWaterproof; }
            private set { _isWaterproof = value; }
        }

        public Jacket(string name, decimal price, string size, bool isWaterproof)
            : base(name, price, size)
        {
            IsWaterproof = isWaterproof;
        }

        public override string GetCategory()
        {
            return "Верхній одяг";
        }

        public override decimal CalculatePrice()
        {
            if (IsWaterproof)
            {
                return Math.Round(Price * 1.10m, 2);
            }
            return Price;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            string waterproofText = IsWaterproof ? "Так" : "Ні";
            Console.WriteLine("   -> Куртка | Водонепроникна: " + waterproofText);
        }
    }

    // 4. НАСЛІДУВАННЯ + ПОЛІМОРФІЗМ: Футболка
    public class TShirt : ClothingItem
    {
        private string _color;

        public string Color
        {
            get { return _color; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _color = "Не вказано";
                }
                else
                {
                    _color = value;
                }
            }
        }

        public TShirt(string name, decimal price, string size, string color)
            : base(name, price, size)
        {
            Color = color;
        }

        public override string GetCategory()
        {
            return "Футболки";
        }

        public override decimal CalculatePrice()
        {
            return Math.Round(Price * 0.95m, 2);
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("   -> Футболка | Колір: " + Color);
        }
    }

    // 4. НАСЛІДУВАННЯ + ПОЛІМОРФІЗМ: Взуття
    public class Shoes : ClothingItem
    {
        private int _shoeSize;

        public int ShoeSize
        {
            get { return _shoeSize; }
            private set
            {
                if (value < 20 || value > 50)
                {
                    throw new ArgumentOutOfRangeException("ShoeSize", "Розмір взуття має бути від 20 до 50 EUR.");
                }
                _shoeSize = value;
            }
        }

        public Shoes(string name, decimal price, string size, int shoeSize)
            : base(name, price, size)
        {
            ShoeSize = shoeSize;
        }

        public override string GetCategory()
        {
            return "Взуття";
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("   -> Взуття | Розмір (EUR): " + ShoeSize);
        }
    }

    // 4. НАСЛІДУВАННЯ + ПОЛІМОРФІЗМ: Штани
    public class Pants : ClothingItem
    {
        private string _fitType;

        public string FitType
        {
            get { return _fitType; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _fitType = "Класичний крій";
                }
                else
                {
                    _fitType = value;
                }
            }
        }

        public Pants(string name, decimal price, string size, string fitType)
            : base(name, price, size)
        {
            FitType = fitType;
        }

        public override string GetCategory()
        {
            return "Штани";
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("   -> Штани | Крій: " + FitType);
        }
    }

    // ІНКАПСУЛЯЦІЯ: Покупець приховує баланс і змінює його лише через метод TryPay
    public class Customer
    {
        private string _name;
        private decimal _balance;

        public string Name
        {
            get { return _name; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Ім'я покупця не може бути порожнім.");
                }
                _name = value;
            }
        }

        public decimal Balance
        {
            get { return _balance; }
        }

        public Customer(string name, decimal initialBalance)
        {
            Name = name;
            if (initialBalance >= 0)
            {
                _balance = initialBalance;
            }
            else
            {
                _balance = 0m;
            }
        }

        public bool TryPay(decimal amount)
        {
            if (amount <= 0 || amount > _balance)
            {
                return false;
            }

            _balance -= amount;
            return true;
        }

        public void ShowCustomerInfo()
        {
            Console.WriteLine("Покупець: " + Name + " | Доступний баланс: " + _balance + " грн");
        }
    }

    // ІНКАПСУЛЯЦІЯ: Магазин керує списком товарів через методи
    public class Store
    {
        private List<ClothingItem> _inventory = new List<ClothingItem>();

        public void AddToInventory(ClothingItem item)
        {
            if (item != null)
            {
                _inventory.Add(item);
            }
        }

        public void ShowCatalog()
        {
            Console.WriteLine("=== КАТАЛОГ МАГАЗИНУ ОДЯГУ ===");
            for (int i = 0; i < _inventory.Count; i++)
            {
                Console.Write((i + 1) + ". ");
                _inventory[i].DisplayInfo();
                Console.WriteLine(new string('-', 35));
            }
        }

        public ClothingItem GetItemFromCatalog(int index)
        {
            if (index >= 0 && index < _inventory.Count)
            {
                return _inventory[index];
            }
            return null;
        }
    }

    // ІНКАПСУЛЯЦІЯ: Кошик інкапсулює список товарів та підрахунок суми
    public class ShoppingCart
    {
        private List<ClothingItem> _cartItems = new List<ClothingItem>();

        public void AddToCart(ClothingItem item)
        {
            if (item == null)
            {
                return;
            }
            _cartItems.Add(item);
            Console.WriteLine("Товар '" + item.Name + "' успішно додано до кошика!");
        }

        public void ShowCart()
        {
            Console.WriteLine("\n=== ВАШ КОШИК ===");
            if (_cartItems.Count == 0)
            {
                Console.WriteLine("Кошик порожній.");
                return;
            }

            foreach (ClothingItem item in _cartItems)
            {
                item.DisplayInfo();
                Console.WriteLine();
            }
            Console.WriteLine("Загальна сума до сплати: " + GetTotalSum() + " грн\n");
        }

        public int GetCount()
        {
            return _cartItems.Count;
        }

        public decimal GetTotalSum()
        {
            decimal sum = 0;
            foreach (ClothingItem item in _cartItems)
            {
                sum += item.CalculatePrice();
            }
            return sum;
        }

        public void ClearCart()
        {
            _cartItems.Clear();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Store store = new Store();
            ShoppingCart cart = new ShoppingCart();

            List<Customer> customers = new List<Customer>();
            customers.Add(new Customer("Дмитро", 8000m));
            customers.Add(new Customer("Олег", 3000m));

            Customer currentCustomer = customers[0];

            store.AddToInventory(new Jacket("Зимова куртка Parka", 3500.00m, "L", true));
            store.AddToInventory(new TShirt("Базова біла футболка", 450.00m, "M", "Білий"));
            store.AddToInventory(new Shoes("Кросівки спортивні", 2200.00m, "Універсальний", 42));
            store.AddToInventory(new Pants("Джинси прямі", 1400.00m, "M", "Regular Fit"));

            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\nПоточний покупець: " + currentCustomer.Name + " (Баланс: " + currentCustomer.Balance + " грн)");
                Console.WriteLine("=== ГОЛОВНЕ МЕНЮ ===");
                Console.WriteLine("1. Змінити покупця (Дмитро / Олег)");
                Console.WriteLine("2. Переглянути каталог товарів");
                Console.WriteLine("3. Додати товар до кошика");
                Console.WriteLine("4. Переглянути кошик та суму");
                Console.WriteLine("5. Оформити замовлення (Оплата)");
                Console.WriteLine("6. Вихід");
                Console.Write("Ваш вибір (1-6): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("Оберіть покупця:");
                        Console.WriteLine("1. Дмитро");
                        Console.WriteLine("2. Олег");
                        Console.Write("Ваш вибір (1-2): ");
                        string custChoice = Console.ReadLine();
                        if (custChoice == "1")
                        {
                            currentCustomer = customers[0];
                            Console.WriteLine("Активний покупець: Дмитро");
                        }
                        else if (custChoice == "2")
                        {
                            currentCustomer = customers[1];
                            Console.WriteLine("Активний покупець: Олег");
                        }
                        else
                        {
                            Console.WriteLine("Невірний вибір, покупець не змінений.");
                        }
                        break;

                    case "2":
                        Console.Clear();
                        store.ShowCatalog();
                        break;

                    case "3":
                        Console.Clear();
                        store.ShowCatalog();
                        Console.Write("Введіть номер товару, який хочете купити: ");
                        int itemIndex;
                        if (int.TryParse(Console.ReadLine(), out itemIndex))
                        {
                            ClothingItem selectedItem = store.GetItemFromCatalog(itemIndex - 1);
                            if (selectedItem != null)
                            {
                                cart.AddToCart(selectedItem);
                            }
                            else
                            {
                                Console.WriteLine("Товар з таким номером не знайдено!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Будь ласка, введіть коректне число!");
                        }
                        break;

                    case "4":
                        Console.Clear();
                        currentCustomer.ShowCustomerInfo();
                        cart.ShowCart();
                        break;

                    case "5":
                        Console.Clear();
                        if (cart.GetCount() == 0)
                        {
                            Console.WriteLine("Ваш кошик порожній! Спочатку додайте товари до кошика.");
                            break;
                        }

                        currentCustomer.ShowCustomerInfo();
                        cart.ShowCart();
                        Console.WriteLine("Оберіть спосіб оплати:");
                        Console.WriteLine("1. Готівкою при отриманні");
                        Console.WriteLine("2. Банківською карткою онлайн (списання з балансу)");
                        Console.Write("Ваш вибір (1-2): ");

                        string paymentChoice = Console.ReadLine();
                        decimal total = cart.GetTotalSum();

                        if (paymentChoice == "1")
                        {
                            Console.WriteLine("\nШановний(-а) " + currentCustomer.Name + ", ваше замовлення на суму " + total + " грн успішно оформлене!");
                            Console.WriteLine("Спосіб оплати: Готівкою. Очікуйте доставку!");
                            cart.ClearCart();
                        }
                        else if (paymentChoice == "2")
                        {
                            if (currentCustomer.TryPay(total))
                            {
                                Console.WriteLine("\nЗ балансу покупця " + currentCustomer.Name + " списано " + total + " грн.");
                                Console.WriteLine("Залишок на балансі: " + currentCustomer.Balance + " грн.");
                                Console.WriteLine("Оплата пройшла успішно! Дякуємо за покупку.");
                                cart.ClearCart();
                            }
                            else
                            {
                                Console.WriteLine("\nНедостатньо коштів на балансі! Замовлення не проведено.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Невірний вибір способу оплати. Замовлення скасовано.");
                        }
                        break;

                    case "6":
                        isRunning = false;
                        Console.WriteLine("Дякуємо, що скористалися симуляцією магазину! До побачення.");
                        break;

                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз (від 1 до 6).");
                        break;
                }
            }
        }
    }
}