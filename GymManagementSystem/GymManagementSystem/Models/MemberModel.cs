using System;

namespace GymManagementSystem.Models
{
    /// <summary>
    /// Represents a row in the Member table.
    /// </summary>
    public class MemberModel
    {
        public int MemberID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Name => $"{FirstName} {LastName}";
        public string Gender { get; set; } = "Male";
        public DateTime DateOfBirth { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? CNIC { get; set; }
        public DateTime JoinDate { get; set; }
        public string? PhotoPath { get; set; }
        public byte[]? FingerprintTemplate { get; set; }

        // ── Facial Recognition (Phase 1: OpenCV encoding stored as bytes) ──
        public byte[]? FaceEncoding { get; set; }
        public DateTime? FaceEnrolledAt { get; set; }

        public string Status { get; set; } = "Active";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }
}
