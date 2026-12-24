
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepLog.Domain.Entities;

namespace RepLog.Infrastructure.Persistence.Configuration
{
    public class ExerciseMuscleGroupConfiguration : IEntityTypeConfiguration<ExerciseMuscleGroup>
    {
        public void Configure(EntityTypeBuilder<ExerciseMuscleGroup> builder)
        {
            builder.HasKey(x => new { x.ExerciseId, x.MuscleGroupId });

            builder.HasOne(x => x.MuscleGroup)
                .WithMany()
                .HasForeignKey(x => x.MuscleGroupId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
