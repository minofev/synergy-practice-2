namespace WorkerLibrary;

/// <summary>
/// Преподаватель кафедры: работник с учёной степенью.
/// </summary>
public class Lecturer : Worker
{
    public const string NoDegree = "без степени";

    private string _academicDegree = NoDegree;

    public Lecturer()
    {
    }

    public Lecturer(string fullName, string position, decimal salary, int hireYear, string academicDegree)
        : base(fullName, position, salary, hireYear)
    {
        ChangeAcademicDegree(academicDegree);
    }

    public string AcademicDegree => _academicDegree;

    public void ChangeAcademicDegree(string academicDegree)
    {
        _academicDegree = string.IsNullOrWhiteSpace(academicDegree) ? NoDegree : academicDegree.Trim();
    }

    public override string Describe() => $"{base.Describe()}; учёная степень: {AcademicDegree}";
}
