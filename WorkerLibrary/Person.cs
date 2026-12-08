namespace WorkerLibrary;

/// <summary>
/// Общие данные любого человека в организации: фамилия и инициалы.
/// </summary>
public abstract class Person
{
    public const string UnknownName = "Не указано";

    private string _fullName = UnknownName;

    protected Person()
    {
    }

    protected Person(string fullName)
    {
        ChangeFullName(fullName);
    }

    /// <summary>Фамилия и инициалы, например «Иванов И. И.».</summary>
    public string FullName => _fullName;

    /// <summary>Фамилия — первое слово из <see cref="FullName"/>.</summary>
    public string Surname => _fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];

    public void ChangeFullName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("Фамилия и инициалы не могут быть пустыми.", nameof(fullName));
        }

        _fullName = string.Join(' ', fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    /// <summary>Текстовое описание объекта для вывода на экран.</summary>
    public abstract string Describe();

    public override string ToString() => Describe();
}
