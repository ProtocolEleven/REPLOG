using RepLog.Domain.Entities;
using RepLog.Domain.Enums;
using System.Xml.Linq;

namespace RepLog.Tests.Domain;

public class ExerciseTest
{
    [Fact]
    public void Constructor_trims_name()
    {
        var exercise = new Exercise("  Bench Press  ", Equipment.Barbell, MovementPattern.Push, ExerciseType.Compound);

        Assert.Equal("Bench Press", exercise.Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public void Constructor_rejects_blank_name(string? name)
    {
        Assert.Throws<ArgumentException>(() => new Exercise(name!, Equipment.Dumbbell, MovementPattern.Pull, ExerciseType.Isolation));
    }

    [Fact]
    public void Constructor_rejects_name_longer_than_100_char()
    {
        var toolong = new string('a', Exercise.NameMaxLength + 1);

        Assert.Throws<ArgumentException>(() => new Exercise(toolong, Equipment.Dumbbell, MovementPattern.Pull, ExerciseType.Isolation));
    }

    [Fact]
    public void Rename_changes_name()
    {
        var exercise = new Exercise("BenchPress", Equipment.Barbell, MovementPattern.Push, ExerciseType.Compound);

        exercise.Rename("Incline bench Press");

        Assert.Equal("Incline bench Press", exercise.Name);
    }

    [Fact]
    public void Archive_sets_IsArchived()
    {
        var exercise = new Exercise("BenchPress", Equipment.Barbell, MovementPattern.Push, ExerciseType.Compound);
        exercise.Archive();

        Assert.True(exercise.IsArchived);
    }

    [Fact]
    public void Rename_rejects_blank_name()
    {
        var exercise = new Exercise("BenchPress", Equipment.Barbell, MovementPattern.Push, ExerciseType.Compound);

        Assert.Throws<ArgumentException>(() => exercise.Rename(""));
    }
}

