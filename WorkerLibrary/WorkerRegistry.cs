namespace WorkerLibrary;

/// <summary>
/// Список работников организации на основе стандартного List.
/// </summary>
public class WorkerRegistry
{
    private readonly List<Worker> _workers = [];

    public IReadOnlyList<Worker> Workers => _workers;

    public int Count => _workers.Count;

    public void Add(Worker worker)
    {
        ArgumentNullException.ThrowIfNull(worker);
        _workers.Add(worker);
    }

    public bool Remove(Worker worker) => _workers.Remove(worker);

    /// <summary>Работники, чей стаж на указанный год строго больше <paramref name="years"/>.</summary>
    public IReadOnlyList<Worker> FindWithExperienceOver(int years, int currentYear)
    {
        if (years < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(years), "Стаж не может быть отрицательным.");
        }

        return _workers.Where(worker => worker.HasExperienceOver(years, currentYear)).ToList();
    }
}
