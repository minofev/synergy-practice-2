using WorkerApp;
using WorkerLibrary;

namespace WorkerLibrary.Tests;

public class WorkerConsoleAppTests
{
    private static string Run(params string[] lines)
    {
        var input = new StringReader(string.Join(Environment.NewLine, lines));
        var output = new StringWriter();
        new WorkerConsoleApp(input, output, 2025).Run();
        return output.ToString();
    }

    [Fact]
    public void PrintsSurnamesOfExperiencedWorkers()
    {
        string output = Run(
            "2",
            "Иванов И. И.", "Доцент", "к.э.н.", "95000", "2015",
            "Петров П. П.", "Инженер-программист", "80000,5", "2023",
            "5");

        Assert.Contains("Работники со стажем более 5 лет:", output);
        Assert.Contains("- Иванов (стаж: 10 лет)", output);
        Assert.DoesNotContain("- Петров", output);
    }

    [Fact]
    public void AsksAcademicDegreeOnlyForTeachingPositions()
    {
        var input = new StringReader(string.Join(Environment.NewLine,
            "2",
            "Иванов И. И.", "доцент", "к.э.н.", "95000", "2015",
            "Петров П. П.", "Лаборант", "40000", "2023",
            "0"));
        var app = new WorkerConsoleApp(input, new StringWriter(), 2025);

        app.Run();

        var lecturer = Assert.IsType<Lecturer>(app.Registry.Workers[0]);
        Assert.Equal("к.э.н.", lecturer.AcademicDegree);
        Assert.IsType<Worker>(app.Registry.Workers[1]);
    }

    [Fact]
    public void PrintsMessageWhenNobodyMatches()
    {
        string output = Run("1", "Иванов И. И.", "Аналитик", "95000", "2024", "1");

        Assert.Contains("Работников со стажем более 1 года нет.", output);
    }

    [Fact]
    public void RepeatsQuestionsAfterInvalidInput()
    {
        string output = Run(
            "ноль", "1",
            "", "Иванов И. И.",
            "   ", "Аналитик",
            "много", "-5", "95000",
            "1800", "2015",
            "abc", "3");

        Assert.Contains("Ошибка: введите целое число от 1 до 1000.", output);
        Assert.Contains("Ошибка: Фамилия и инициалы не могут быть пустыми. Попробуйте ещё раз.", output);
        Assert.Contains("Ошибка: Название должности не может быть пустым. Попробуйте ещё раз.", output);
        Assert.Contains("Ошибка: введите число не меньше 0.", output);
        Assert.Contains("Ошибка: введите целое число от 1900 до 2025.", output);
        Assert.Contains("- Иванов (стаж: 10 лет)", output);
    }

    [Fact]
    public void PositionCanBeChosenByNumber()
    {
        var input = new StringReader(string.Join(Environment.NewLine,
            "1",
            "Иванов И. И.", "99", "3", "к.э.н.", "95000", "2015",
            "0"));
        var output = new StringWriter();
        var app = new WorkerConsoleApp(input, output, 2025);

        app.Run();

        Assert.Contains("Ошибка: номер должности должен быть от 1 до 8.", output.ToString());
        var lecturer = Assert.IsType<Lecturer>(app.Registry.Workers[0]);
        Assert.Equal("Доцент", lecturer.Position);
    }

    [Theory]
    [InlineData(1, "1 год")]
    [InlineData(3, "3 года")]
    [InlineData(5, "5 лет")]
    [InlineData(11, "11 лет")]
    [InlineData(22, "22 года")]
    public void Years_UsesCorrectForm(int years, string expected)
    {
        Assert.Equal(expected, WorkerConsoleApp.Years(years));
    }

    [Theory]
    [InlineData(1, "1 года")]
    [InlineData(2, "2 лет")]
    [InlineData(11, "11 лет")]
    [InlineData(21, "21 года")]
    public void YearsAfterMore_UsesGenitive(int years, string expected)
    {
        Assert.Equal(expected, WorkerConsoleApp.YearsAfterMore(years));
    }
}
