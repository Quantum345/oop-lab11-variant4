using System.Globalization;
using System.Text;

namespace Lab11
{
    class MyString
    {
        string str;
        byte lengthInBytes;

        public MyString()
        {
            str = string.Empty;
            lengthInBytes = 0;
        }

        public MyString(string s)
        {
            str = s;
            UpdateLengthInBytes();
        }

        public MyString(char c)
        {
            str = c.ToString();
            UpdateLengthInBytes();
        }

        private void UpdateLengthInBytes()
        {
            lengthInBytes = (byte)Encoding.UTF8.GetByteCount(str);
        }

        public byte GetLengthInBytes()
        {
            return lengthInBytes;
        }

        public void Clear()
        {
            str = string.Empty;
            lengthInBytes = 0;
        }

        public override string ToString()
        {
            return str;
        }
    }

    class MyDecimalString : MyString
    {
        public MyDecimalString() : base() { }

        public MyDecimalString(long number) : base(number.ToString()) { }

        public MyDecimalString(string s) : base(s)
        {
            if (!long.TryParse(s, out _))
                Clear();
        }

        public long ArithmeticDifference(MyDecimalString other)
        {
            return Math.Abs(this.ToDecimal() - other.ToDecimal());
        }

        public long ToDecimal()
        {
            if (long.TryParse(this.ToString(), out long number))
                return number;
            throw new InvalidOperationException("Стрічка не містить ціле число");
        }

        public bool IsGreaterThan(MyDecimalString number)
        {
            return this.ToDecimal() > number.ToDecimal();
        }

        public bool IsGreaterThan(long number)
        {
            return this.ToDecimal() > number;
        }

        public bool IsLessThan(MyDecimalString number)
        {
            return this.ToDecimal() < number.ToDecimal();
        }

        public bool IsLessThan(long number)
        {
            return this.ToDecimal() < number;
        }
    }

    class Program
    {
        static void Main()
        {
            var baseStr = new MyString();
            var d1 = new MyDecimalString();
            var d2 = new MyDecimalString();

            while (true)
            {
                Console.WriteLine("\nМеню:");
                Console.WriteLine("0. Вихід");
                Console.WriteLine("1. Створити базову Стрічку (з рядка)");
                Console.WriteLine("2. Показати базову Стрічку та довжину в байтах");
                Console.WriteLine("3. Очистити базову Стрічку");
                Console.WriteLine("4. Створити ДесятковуСтрічку з рядка (d1)");
                Console.WriteLine("5. Створити ДесятковуСтрічку з числа (d2)");
                Console.WriteLine("6. Показати d1 і d2");
                Console.WriteLine("7. d1 - d2");
                Console.WriteLine("8. Порівняння d1 > d2 та d1 < d2");
                Console.WriteLine("9. Очистити d1 або d2");
                Console.Write("Вибір: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введіть рядок для базової Стрічки: ");
                        baseStr = new MyString(Console.ReadLine() ?? string.Empty);
                        Console.WriteLine("Встановлено.");
                        break;
                    case "2":
                        Console.WriteLine($"Вміст: \"{baseStr}\" | Довжина в байтах: {baseStr.GetLengthInBytes()}");
                        break;
                    case "3":
                        baseStr.Clear();
                        Console.WriteLine("Базова Стрічка очищена.");
                        break;
                    case "4":
                        Console.Write("Введіть рядок для Десяткової Стрічки (d1): ");
                        string s = Console.ReadLine() ?? string.Empty;
                        d1 = new MyDecimalString(s);
                        Console.WriteLine($"d1 = \"{d1}\" (число = {d1.ToDecimal()})");
                        break;
                    case "5":
                        Console.Write("Введіть ціле число (long): ");
                        string numStr = Console.ReadLine() ?? "0";
                        if (long.TryParse(numStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out long num))
                        {
                            d2 = new MyDecimalString(num);
                            Console.WriteLine($"d2 встановлено: \"{d2}\"");
                        }
                        else
                        {
                            Console.WriteLine("Неправильний формат цілого числа.");
                        }
                        break;
                    case "6":
                        Console.WriteLine($"d1: \"{d1}\" | numeric = {d1.ToDecimal()}");
                        Console.WriteLine($"d2: \"{d2}\" | numeric = {d2.ToDecimal()}");
                        break;
                    case "7":
                        var diff = d1.ArithmeticDifference(d2);
                        Console.WriteLine($"d1 - d2 = {diff}");
                        break;
                    case "8":
                        Console.WriteLine($"d1 > d2 : {d1.IsGreaterThan(d2)}");
                        Console.WriteLine($"d1 < d2 : {d1.IsLessThan(d2)}");
                        break;
                    case "9":
                        Console.Write("Очистити: (1 = d1, 2 = d2): ");
                        string subchoice = Console.ReadLine();
                        if (subchoice == "1") { d1 = new MyDecimalString(); Console.WriteLine("d1 очищено."); }
                        else if (subchoice == "2") { d2 = new MyDecimalString(); Console.WriteLine("d2 очищено."); }
                        else Console.WriteLine("Невірний вибір.");
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір.");
                        break;
                }
            }
        }
    }
}
