using WorkerLibrary;

namespace WorkerLibrary.Tests;

public class WorkerTests
{
    [Fact]
    public void DefaultConstructor_FillsPlaceholders()
    {
        var worker = new Worker();

        Assert.Equal(Person.UnknownName, worker.FullName);
        Assert.Equal(Worker.UnknownPosition, worker.Position);
        Assert.Equal(0, worker.Salary);
        Assert.Equal(DateTime.Today.Year, worker.HireYear);
    }

    [Fact]
    public void FullConstructor_SetsAllFields()
    {
        var worker = new Worker("Иванов И. И.", "Инженер-программист", 120000m, 2018);

        Assert.Equal("Иванов И. И.", worker.FullName);
        Assert.Equal("Иванов", worker.Surname);
        Assert.Equal("Инженер-программист", worker.Position);
        Assert.Equal(120000m, worker.Salary);
        Assert.Equal(2018, worker.HireYear);
    }

    [Fact]
    public void PartialConstructors_KeepDefaultsForMissingFields()
    {
        var onlyName = new Worker("Петров П. П.");
        var nameAndPosition = new Worker("Петров П. П.", "Аналитик");

        Assert.Equal(Worker.UnknownPosition, onlyName.Position);
        Assert.Equal("Аналитик", nameAndPosition.Position);
        Assert.Equal(0, nameAndPosition.Salary);
    }

    [Fact]
    public void CopyConstructor_CreatesIndependentCopy()
    {
        var original = new Worker("Иванов И. И.", "Тестировщик", 90000m, 2020);
        var copy = new Worker(original);

        copy.ChangeSalary(100000m);

        Assert.Equal(90000m, original.Salary);
        Assert.Equal(original.FullName, copy.FullName);
    }

    [Fact]
    public void ChangeFullName_NormalizesSpaces()
    {
        var worker = new Worker();

        worker.ChangeFullName("  Сидоров    С.  С. ");

        Assert.Equal("Сидоров С. С.", worker.FullName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void EmptyNameOrPosition_IsRejected(string value)
    {
        var worker = new Worker();

        Assert.Throws<ArgumentException>(() => worker.ChangeFullName(value));
        Assert.Throws<ArgumentException>(() => worker.ChangePosition(value));
    }

    [Fact]
    public void NegativeSalary_IsRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Worker().ChangeSalary(-1));
    }

    [Theory]
    [InlineData(1899)]
    [InlineData(3000)]
    public void HireYearOutOfRange_IsRejected(int year)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Worker().ChangeHireYear(year));
    }

    [Fact]
    public void IndexSalary_ChangesSalaryByPercent()
    {
        var worker = new Worker("Иванов И. И.", "Аналитик", 100000m, 2020);

        worker.IndexSalary(10);

        Assert.Equal(110000m, worker.Salary);
    }

    [Theory]
    [InlineData(2015, 2025, 10)]
    [InlineData(2025, 2025, 0)]
    public void GetExperience_ReturnsFullYears(int hireYear, int currentYear, int expected)
    {
        var worker = new Worker("Иванов И. И.", "Аналитик", 1m, hireYear);

        Assert.Equal(expected, worker.GetExperience(currentYear));
    }

    [Fact]
    public void HasExperienceOver_IsStrict()
    {
        var worker = new Worker("Иванов И. И.", "Аналитик", 1m, 2020);

        Assert.True(worker.HasExperienceOver(4, 2025));
        Assert.False(worker.HasExperienceOver(5, 2025));
    }

    [Fact]
    public void Display_WritesAllFields()
    {
        var worker = new Worker("Иванов И. И.", "Аналитик", 1500.5m, 2020);
        var output = new StringWriter();

        worker.Display(output);

        string text = output.ToString();
        Assert.Contains("Иванов И. И.", text);
        Assert.Contains("Аналитик", text);
        Assert.Contains("1 500,50", text.Replace('\u00a0', ' ').Replace('\u202f', ' '));
        Assert.Contains("2020", text);
    }
}
