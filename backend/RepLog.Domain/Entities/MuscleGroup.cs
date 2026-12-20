using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepLog.Domain.Entities
{
    public class MuscleGroup
    {
        public const int NameMaxLength = 50;
        public Guid Id { get; private set; }
        public string Name { get; private set; } = null!;

        private MuscleGroup() { }

        public MuscleGroup(string name)
        {
            Id = Guid.NewGuid();
            SetName(name);
        }

        private void SetName(string name)
        {
            if (String.IsNullOrWhiteSpace(name)) 
                throw new ArgumentException("Muscle Group name is required.",nameof(name));

            var trimmed = name.Trim();
            if (trimmed.Length > 50) 
                throw new ArgumentException($"Muscle Group name cannot exceed {NameMaxLength} characters", nameof(name));

            Name = trimmed;
        }

    }

}
