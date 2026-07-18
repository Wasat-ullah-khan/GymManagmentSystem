using System;

namespace GymManagementSystem.Models
{
    /// <summary>
    /// Represents a row in the Exercise table.
    /// </summary>
    public class ExerciseModel
    {
        public int ExerciseID { get; set; }
        public string ExerciseName { get; set; } = string.Empty;
        public string MuscleGroup { get; set; } = string.Empty;
        public string Difficulty { get; set; } = "Beginner";
        public string Equipment { get; set; } = "Body Weight";
        public string Instructions { get; set; } = string.Empty;
        public string? VideoURL { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }
}
