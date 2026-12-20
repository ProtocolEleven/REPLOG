using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepLog.Domain.Entities
{
    public class ExerciseMuscleGroup
    {
        public Guid ExerciseId { get; private set; }
        public Guid MuscleGroupId { get; private set; }
        public bool IsPrimary { get; private set; }
        public MuscleGroup MuscleGroup { get; private set; } = null!;

        private ExerciseMuscleGroup() { }

        internal ExerciseMuscleGroup(Guid exerciseId, Guid muscleGroupId, bool isPrimary)
        {
            ExerciseId = exerciseId;
            MuscleGroupId = muscleGroupId;
            IsPrimary = isPrimary;
        }

        internal void SetPrimary(bool isPrimary) => IsPrimary = isPrimary; 
    }
}
