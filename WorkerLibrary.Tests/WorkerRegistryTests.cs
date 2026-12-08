using WorkerLibrary;

namespace WorkerLibrary.Tests;

public class WorkerRegistryTests
{
    private static WorkerRegistry CreateRegistry()
    {
        var registry = new WorkerRegistry();
        registry.Add(new Worker("Иванов И. И.", "Аналитик", 1m, 2010));
        registry.Add(new Worker("Петров П. П.", "Тестировщик", 1m, 2020));
        registry.Add(new Worker("Сидоров С. С.", "Инженер", 1m, 2024));
        return registry;
    }

    [Fact]
    public void FindWithExperienceOver_ReturnsOnlyExperiencedWorkers()
    {
        IReadOnlyList<Worker> result = CreateRegistry().FindWithExperienceOver(4, 2025);

        Assert.Equal(["Иванов", "Петров"], result.Select(worker => worker.Surname));
    }

    [Fact]
    public void FindWithExperienceOver_ReturnsEmptyListWhenNobodyMatches()
    {
        Assert.Empty(CreateRegistry().FindWithExperienceOver(30, 2025));
    }

    [Fact]
    public void FindWithExperienceOver_RejectsNegativeYears()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateRegistry().FindWithExperienceOver(-1, 2025));
    }

    [Fact]
    public void AddAndRemove_ChangeCount()
    {
        var registry = new WorkerRegistry();
        var worker = new Worker("Иванов И. И.");

        registry.Add(worker);
        Assert.Equal(1, registry.Count);

        Assert.True(registry.Remove(worker));
        Assert.Equal(0, registry.Count);
    }

    [Fact]
    public void Add_RejectsNull()
    {
        Assert.Throws<ArgumentNullException>(() => new WorkerRegistry().Add(null!));
    }
}
