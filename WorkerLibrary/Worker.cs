using System.Diagnostics;
using System.Globalization;

namespace WorkerLibrary;

/// <summary>
/// Работник организации (класс WORKER из задания): фамилия и инициалы,
/// должность, зарплата и год поступления на работу.
/// </summary>
public class Worker : Person
{
    public const int MinHireYear = 1900;
    public const string UnknownPosition = "Не указана";

    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

    private string _position = UnknownPosition;
    private decimal _salary;
    private int _hireYear;

    /// <summary>Конструктор по умолчанию: работник без данных, принятый в текущем году.</summary>
    public Worker()
    {
        _hireYear = DateTime.Today.Year;
    }

    public Worker(string fullName)
        : base(fullName)
    {
        _hireYear = DateTime.Today.Year;
    }

    public Worker(string fullName, string position)
        : this(fullName)
    {
        ChangePosition(position);
    }

    public Worker(string fullName, string position, decimal salary, int hireYear)
        : this(fullName, position)
    {
        ChangeSalary(salary);
        ChangeHireYear(hireYear);
    }

    /// <summary>Конструктор копирования.</summary>
    public Worker(Worker other)
        : this(other.FullName, other.Position, other.Salary, other.HireYear)
    {
    }

    /// <summary>
    /// Деструктор (финализатор). Вызывается сборщиком мусора в недетерминированный момент,
    /// поэтому используется только для отладочного сообщения.
    /// </summary>
    ~Worker()
    {
        Debug.WriteLine($"Объект Worker «{FullName}» удалён сборщиком мусора.");
    }

    public string Position => _position;

    public decimal Salary => _salary;

    public int HireYear => _hireYear;

    public void ChangePosition(string position)
    {
        if (string.IsNullOrWhiteSpace(position))
        {
            throw new ArgumentException("Название должности не может быть пустым.", nameof(position));
        }

        _position = position.Trim();
    }

    public void ChangeSalary(decimal salary)
    {
        if (salary < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(salary), "Зарплата не может быть отрицательной.");
        }

        _salary = salary;
    }

    public void ChangeHireYear(int hireYear)
    {
        int currentYear = DateTime.Today.Year;
        if (hireYear < MinHireYear || hireYear > currentYear)
        {
            throw new ArgumentOutOfRangeException(
                nameof(hireYear),
                $"Год поступления должен быть от {MinHireYear} до {currentYear}.");
        }

        _hireYear = hireYear;
    }

    /// <summary>Изменяет зарплату на заданный процент (индексация или понижение).</summary>
    public void IndexSalary(decimal percent)
    {
        ChangeSalary(Math.Round(_salary * (1 + percent / 100), 2));
    }

    /// <summary>Стаж в полных годах на указанный год.</summary>
    public int GetExperience(int currentYear) => Math.Max(0, currentYear - _hireYear);

    public int GetExperience() => GetExperience(DateTime.Today.Year);

    /// <summary>Проверяет, что стаж строго больше заданного числа лет.</summary>
    public bool HasExperienceOver(int years, int currentYear) => GetExperience(currentYear) > years;

    public override string Describe() =>
        $"{FullName}; должность: {Position}; зарплата: {Salary.ToString("N2", Russian)} руб.; " +
        $"год поступления: {HireYear}";

    /// <summary>Выводит все поля работника.</summary>
    public void Display(TextWriter output) => output.WriteLine(Describe());

    public void Display() => Display(Console.Out);
}
