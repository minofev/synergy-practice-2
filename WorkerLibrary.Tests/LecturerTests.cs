using WorkerLibrary;

namespace WorkerLibrary.Tests;

public class LecturerTests
{
    [Fact]
    public void Constructor_SetsDegreeAndBaseFields()
    {
        var lecturer = new Lecturer("Иванов И. И.", "Доцент", 95000m, 2015, "к.э.н.");

        Assert.Equal("к.э.н.", lecturer.AcademicDegree);
        Assert.Equal("Доцент", lecturer.Position);
        Assert.Equal(10, lecturer.GetExperience(2025));
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void EmptyDegree_MeansNoDegree(string degree)
    {
        var lecturer = new Lecturer("Иванов И. И.", "Преподаватель", 60000m, 2020, degree);

        Assert.Equal(Lecturer.NoDegree, lecturer.AcademicDegree);
    }

    [Fact]
    public void Describe_IsOverriddenAndAddsDegree()
    {
        Worker worker = new Lecturer("Иванов И. И.", "Профессор", 150000m, 2005, "д.э.н.");

        Assert.EndsWith("учёная степень: д.э.н.", worker.Describe());
    }

    [Fact]
    public void Registry_FindsLecturersTogetherWithOtherWorkers()
    {
        var registry = new WorkerRegistry();
        registry.Add(new Lecturer("Иванов И. И.", "Доцент", 95000m, 2010, "к.э.н."));
        registry.Add(new Worker("Петров П. П.", "Лаборант", 40000m, 2012));

        Assert.Equal(2, registry.FindWithExperienceOver(5, 2025).Count);
    }
}
