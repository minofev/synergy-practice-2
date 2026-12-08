namespace WorkerApp;

/// <summary>
/// Подразделение, на базе которого проходила практика.
/// </summary>
public static class Organization
{
    public const string Name = "кафедра цифровой экономики Университета «Синергия»";

    public static readonly string[] TeachingPositions =
    [
        "Заведующий кафедрой",
        "Профессор",
        "Доцент",
        "Старший преподаватель",
        "Преподаватель",
    ];

    public static readonly string[] SupportPositions =
    [
        "Специалист по учебно-методической работе",
        "Инженер-программист",
        "Лаборант",
    ];

    public static IEnumerable<string> Positions => TeachingPositions.Concat(SupportPositions);

    public static bool IsTeaching(string position) =>
        TeachingPositions.Contains(position.Trim(), StringComparer.OrdinalIgnoreCase);
}
