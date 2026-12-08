using System.Globalization;
using WorkerLibrary;

namespace WorkerApp;

/// <summary>
/// Диалог с пользователем: ввод работников, вывод списка и поиск по стажу.
/// </summary>
public class WorkerConsoleApp
{
    private readonly TextReader _input;
    private readonly TextWriter _output;
    private readonly int _currentYear;

    public WorkerConsoleApp(TextReader input, TextWriter output, int currentYear)
    {
        _input = input;
        _output = output;
        _currentYear = currentYear;
    }

    public WorkerRegistry Registry { get; } = new();

    public void Run()
    {
        _output.WriteLine($"Учёт работников: {Organization.Name}");
        _output.WriteLine("Программа выводит фамилии работников, чей стаж больше заданного.");
        _output.WriteLine();

        int count = ReadInt("Сколько работников нужно ввести? ", 1, 1000);
        for (int number = 1; number <= count; number++)
        {
            _output.WriteLine();
            _output.WriteLine($"Работник № {number}");
            Registry.Add(ReadWorker());
        }

        _output.WriteLine();
        _output.WriteLine("Введённые работники:");
        foreach (Worker worker in Registry.Workers)
        {
            worker.Display(_output);
        }

        _output.WriteLine();
        int years = ReadInt("Введите стаж в годах для поиска: ", 0, 200);
        IReadOnlyList<Worker> experienced = Registry.FindWithExperienceOver(years, _currentYear);

        if (experienced.Count == 0)
        {
            _output.WriteLine($"Работников со стажем более {YearsAfterMore(years)} нет.");
            return;
        }

        _output.WriteLine($"Работники со стажем более {YearsAfterMore(years)}:");
        foreach (Worker worker in experienced)
        {
            _output.WriteLine($"- {worker.Surname} (стаж: {Years(worker.GetExperience(_currentYear))})");
        }
    }

    private Worker ReadWorker()
    {
        var worker = new Worker();
        ReadUntilValid("Фамилия и инициалы: ", worker.ChangeFullName);

        worker.ChangePosition(ReadPosition());

        if (Organization.IsTeaching(worker.Position))
        {
            var lecturer = new Lecturer();
            lecturer.ChangeFullName(worker.FullName);
            lecturer.ChangePosition(worker.Position);
            lecturer.ChangeAcademicDegree(ReadLine("Учёная степень (Enter, если нет): "));
            worker = lecturer;
        }

        worker.ChangeSalary(ReadDecimal("Зарплата, руб.: ", 0));
        worker.ChangeHireYear(ReadInt("Год поступления на работу: ", Worker.MinHireYear, _currentYear));
        return worker;
    }

    private string ReadPosition()
    {
        string[] positions = Organization.Positions.ToArray();
        _output.WriteLine("Должности на кафедре:");
        for (int i = 0; i < positions.Length; i++)
        {
            _output.WriteLine($"  {i + 1}. {positions[i]}");
        }

        while (true)
        {
            string text = ReadLine("Должность (номер из списка или название): ").Trim();
            if (int.TryParse(text, out int number))
            {
                if (number >= 1 && number <= positions.Length)
                {
                    return positions[number - 1];
                }

                _output.WriteLine($"Ошибка: номер должности должен быть от 1 до {positions.Length}.");
                continue;
            }

            if (text.Length > 0)
            {
                return text;
            }

            _output.WriteLine("Ошибка: Название должности не может быть пустым. Попробуйте ещё раз.");
        }
    }

    private void ReadUntilValid(string prompt, Action<string> apply)
    {
        while (true)
        {
            string text = ReadLine(prompt);
            try
            {
                apply(text);
                return;
            }
            catch (ArgumentException error)
            {
                _output.WriteLine($"Ошибка: {FirstSentence(error)} Попробуйте ещё раз.");
            }
        }
    }

    private int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            string text = ReadLine(prompt);
            if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                && value >= min && value <= max)
            {
                return value;
            }

            _output.WriteLine($"Ошибка: введите целое число от {min} до {max}.");
        }
    }

    private decimal ReadDecimal(string prompt, decimal min)
    {
        while (true)
        {
            string text = ReadLine(prompt).Replace(" ", "").Replace(',', '.');
            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value)
                && value >= min)
            {
                return value;
            }

            _output.WriteLine($"Ошибка: введите число не меньше {min}.");
        }
    }

    private string ReadLine(string prompt)
    {
        _output.Write(prompt);
        return _input.ReadLine()
            ?? throw new EndOfStreamException("Ввод завершён до окончания заполнения данных.");
    }

    private static string FirstSentence(ArgumentException error) =>
        error.Message.Split(" (", 2)[0];

    /// <summary>«более 1 года», «более 5 лет».</summary>
    public static string YearsAfterMore(int years) =>
        years % 10 == 1 && years % 100 != 11 ? $"{years} года" : $"{years} лет";

    /// <summary>«1 год», «3 года», «5 лет».</summary>
    public static string Years(int years)
    {
        if (years % 10 == 1 && years % 100 != 11)
        {
            return $"{years} год";
        }

        return years % 10 is >= 2 and <= 4 && years % 100 is not (>= 12 and <= 14)
            ? $"{years} года"
            : $"{years} лет";
    }
}
