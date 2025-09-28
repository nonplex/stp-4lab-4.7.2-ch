using System;
using System.Globalization;

// по зд: Вспомогательный класс - номер в гостинице
public class HotelNumber
{
    // по зд: Закрытые поля класса
    private int ploshad;
    private double stoimost;

    // по зд: Конструктор с параметрами
    public HotelNumber(int ploshad, double stoimost)
    {
        Init(ploshad, stoimost);
    }

    // по зд: Конструктор по умолчанию
    public HotelNumber()
    {
        ploshad = 0;
        stoimost = 0.0;
    }

    // по зд: Метод инициализации всех полей
    public void Init(int ploshad, double stoimost)
    {
        // по зд: Защита от некорректных данных
        if (ploshad <= 0)
            throw new ArgumentException("Площадь должна быть положительной");
        if (stoimost < 0)
            throw new ArgumentException("Стоимость не может быть отрицательной");

        this.ploshad = ploshad;
        this.stoimost = stoimost;
    }

    // по зд: Ввод с клавиатуры всех полей
    public void Read()
    {
        Console.Write("Введите площадь номера (м²): ");
        int pl = Convert.ToInt32(Console.ReadLine());
        Console.Write("Введите стоимость проживания в сутки: ");
        double st = Convert.ToDouble(Console.ReadLine());
        Init(pl, st);
    }

    // по зд: Вывод на экран всех полей
    public void Display()
    {
        Console.WriteLine($"Площадь: {ploshad} м², Стоимость: {stoimost:F2} руб/сутки");
    }

    // по зд: Метод вычисления привлекательности для экономных туристов
    public double Privlekatelnost()
    {
        // по зд: Защита от деления на ноль
        if (ploshad == 0)
            return double.MaxValue;
        return stoimost / ploshad;
    }

    // по зд: Геттеры для доступа к приватным полям
    public int GetPloshad() { return ploshad; }
    public double GetStoimost() { return stoimost; }

    // по зд: Метод сложения двух объектов (аналог add)
    public HotelNumber add(HotelNumber other)
    {
        int newPloshad = this.ploshad + other.ploshad;
        double newStoimost = this.stoimost + other.stoimost;

        // по зд: Защита от некорректных данных
        if (newPloshad <= 0)
            throw new ArgumentException("Результат сложения площадей должен быть положительным");

        return new HotelNumber(newPloshad, newStoimost);
    }

    // по зд: Перегрузка оператора + для двух объектов (через метод add)
    public static HotelNumber operator +(HotelNumber h1, HotelNumber h2)
    {
        return h1.add(h2);
    }

    // по зд: Перегрузка оператора + для объекта и числа (увеличивает ploshad)
    public static HotelNumber operator +(HotelNumber h, int value)
    {
        int newPloshad = h.ploshad + value;

        // по зд: Защита от некорректных данных
        if (newPloshad <= 0)
            throw new ArgumentException("Результат сложения площадей должен быть положительным");

        return new HotelNumber(newPloshad, h.stoimost);
    }

    // по зд: Перегрузка префиксного оператора ++ (увеличивает stoimost)
    public static HotelNumber operator ++(HotelNumber h)
    {
        h.stoimost += 1.0;
        return h;
    }
}

// по зд: Основной класс - гостиница
public class Hotel
{
    // по зд: Поля класса
    private string nazvanie;
    private HotelNumber nomer1;
    private HotelNumber nomer2;
    private HotelNumber nomer3;
    private int dlitelnostSezona;

    // по зд: Метод инициализации всех полей
    public void Init(string nazvanie, HotelNumber n1, HotelNumber n2, HotelNumber n3, int dlitelnost)
    {
        this.nazvanie = nazvanie;
        this.nomer1 = n1;
        this.nomer2 = n2;
        this.nomer3 = n3;

        // по зд: Защита от некорректной длительности сезона
        if (dlitelnost <= 0)
            throw new ArgumentException("Длительность сезона должна быть положительной");
        this.dlitelnostSezona = dlitelnost;
    }

    // по зд: Ввод с клавиатуры всех полей
    public void Read()
    {
        Console.Write("Введите название гостиницы: ");
        this.nazvanie = Console.ReadLine();

        Console.WriteLine("\n--- Ввод данных для номера 1 ---");
        this.nomer1 = new HotelNumber();
        nomer1.Read();

        Console.WriteLine("\n--- Ввод данных для номера 2 ---");
        this.nomer2 = new HotelNumber();
        nomer2.Read();

        Console.WriteLine("\n--- Ввод данных для номера 3 ---");
        this.nomer3 = new HotelNumber();
        nomer3.Read();

        Console.Write("Введите длительность туристского сезона (дней): ");
        int dl = Convert.ToInt32(Console.ReadLine());

        if (dl <= 0)
            throw new ArgumentException("Длительность сезона должна быть положительной");
        this.dlitelnostSezona = dl;
    }

    // по зд: Вывод на экран всех полей
    public void Display()
    {
        Console.WriteLine($"Гостиница: {nazvanie}");
        Console.WriteLine($"Длительность сезона: {dlitelnostSezona} дней");

        Console.WriteLine("--- Номер 1 ---");
        nomer1.Display();
        Console.WriteLine($"Привлекательность: {nomer1.Privlekatelnost():F4}");

        Console.WriteLine("--- Номер 2 ---");
        nomer2.Display();
        Console.WriteLine($"Привлекательность: {nomer2.Privlekatelnost():F4}");

        Console.WriteLine("--- Номер 3 ---");
        nomer3.Display();
        Console.WriteLine($"Привлекательность: {nomer3.Privlekatelnost():F4}");
    }

    // по зд: Метод вычисления общего ожидаемого дохода гостиницы за сезон
    public double ObshiyDohod()
    {
        double dohodNomer1 = nomer1.GetStoimost() * dlitelnostSezona;
        double dohodNomer2 = nomer2.GetStoimost() * dlitelnostSezona;
        double dohodNomer3 = nomer3.GetStoimost() * dlitelnostSezona;
        return dohodNomer1 + dohodNomer2 + dohodNomer3;
    }

    // по зд: Метод определения самого привлекательного номера
    public HotelNumber SamiyPrivlekatelniyNomer()
    {
        double privlek1 = nomer1.Privlekatelnost();
        double privlek2 = nomer2.Privlekatelnost();
        double privlek3 = nomer3.Privlekatelnost();

        // по зд: Самый привлекательный - с наименьшим значением (цена/площадь)
        if (privlek1 <= privlek2 && privlek1 <= privlek3)
            return nomer1;
        else if (privlek2 <= privlek1 && privlek2 <= privlek3)
            return nomer2;
        else
            return nomer3;
    }

    // по зд: Публичные геттеры для доступа к закрытым полям
    public HotelNumber GetNomer1() { return nomer1; }
    public HotelNumber GetNomer2() { return nomer2; }
    public HotelNumber GetNomer3() { return nomer3; }
}

// по зд: Основной класс программы
class Program
{
    static void Main(string[] args)
    {
        // по зд: Установка русской локализации
        CultureInfo.CurrentCulture = new CultureInfo("ru-RU");
        CultureInfo.CurrentUICulture = new CultureInfo("ru-RU");
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== Система управления гостиницей ===");

        Hotel gostinica = new Hotel();

        try
        {
            // по зд: Ввод данных гостиницы
            gostinica.Read();

            // по зд: Вывод информации о гостинице
            Console.WriteLine("\n=== Информация о гостинице ===");
            gostinica.Display();

            // по зд: Демонстрация вычисления общего дохода
            Console.WriteLine("\n=== Финансовые показатели ===");
            double obshiyDohod = gostinica.ObshiyDohod();
            Console.WriteLine($"Общий ожидаемый доход за сезон: {obshiyDohod:F2} руб.");

            // по зд: Демонстрация поиска самого привлекательного номера
            Console.WriteLine("\n=== Анализ привлекательности номеров ===");
            HotelNumber luchshiyNomer = gostinica.SamiyPrivlekatelniyNomer();
            Console.Write("Самый привлекательный номер для экономных туристов: ");
            luchshiyNomer.Display();
            Console.WriteLine($"Коэффициент привлекательности: {luchshiyNomer.Privlekatelnost():F4}");

            // по зд: Демонстрация перегрузки оператора + для двух объектов
            Console.WriteLine("\n=== Демонстрация оператора + (два объекта) ===");
            HotelNumber sumNomer = gostinica.GetNomer1() + gostinica.GetNomer2();
            Console.WriteLine("Сумма номера 1 и 2:");
            sumNomer.Display();

            // по зд: Демонстрация оператора + для объекта и числа
            Console.WriteLine("\n=== Демонстрация оператора + (объект + число) ===");
            HotelNumber newNomer = gostinica.GetNomer3() + 10;
            Console.WriteLine("Номер 3 + 10 к площади:");
            newNomer.Display();

            // по зд: Демонстрация префиксного оператора ++ (через локальную переменную)
            Console.WriteLine("\n=== Демонстрация префиксного оператора ++ ===");
            Console.WriteLine("До увеличения:");
            HotelNumber tempNomer = gostinica.GetNomer1();
            tempNomer.Display();
            ++tempNomer;
            Console.WriteLine("После ++:");
            tempNomer.Display();

        }
        catch (Exception e)
        {
            Console.WriteLine($"Ошибка: {e.Message}");
        }

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}