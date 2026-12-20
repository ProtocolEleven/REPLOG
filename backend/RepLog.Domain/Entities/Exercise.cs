using RepLog.Domain.Enums;

namespace RepLog.Domain.Entities;

public class Exercise
{
    public const int NameMaxLength = 100;

    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string? Instructions { get; private set; }
    public Equipment Equipment { get; private set; }
    public MovementPattern MovementPattern { get; private set; }
    public ExerciseType ExerciseType { get; private set; }
    public bool IsArchived { get; private set; }
    public Guid? OwnerId { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private readonly List<ExerciseMuscleGroup> _muscleGroups = new();
    public IReadOnlyCollection<ExerciseMuscleGroup> MuscleGroups => _muscleGroups.AsReadOnly();

    private Exercise() { }

    public Exercise(
        string name,
        Equipment equipment,
        MovementPattern movementPattern,
        ExerciseType exerciseType,
        string? instructions = null,
        Guid? ownerId = null)
    {
        Id = Guid.NewGuid();
        SetName(name);
        Equipment = equipment;
        MovementPattern = movementPattern;
        ExerciseType = exerciseType;
        Instructions = string.IsNullOrWhiteSpace(instructions) ? null : instructions.Trim();
        OwnerId = ownerId;
        CreatedAt = DateTime.UtcNow;
    }

    public void Rename(string newName) => SetName(newName);

    public void Archive() => IsArchived = true;

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Exercise name is required.", nameof(name));

        var trimmed = name.Trim();
        if (trimmed.Length > NameMaxLength)
            throw new ArgumentException($"Exercise name cannot exceed {NameMaxLength} characters.", nameof(name));

        Name = trimmed;
    }

    public void AddMuscleGroup(Guid muscleGroupId, bool isPrimary)
    {
        var existing = _muscleGroups.FirstOrDefault(x => x.MuscleGroupId == muscleGroupId);

        if(existing != null)
        {
            existing.SetPrimary(isPrimary);
            return;
        }

        _muscleGroups.Add(new ExerciseMuscleGroup(Id, muscleGroupId, isPrimary));

    }

    public void RemoveMuscleGroup(Guid muscleGroupId)
    {
        var existing = _muscleGroups.FirstOrDefault(x => x.MuscleGroupId == muscleGroupId);

        if (existing != null)
        {
            _muscleGroups.Remove(existing);
        }
    }
}