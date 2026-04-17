using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskFlow.API.Domain.Entities
{
    // ═══════════════════════════════════════════════════════
    //  USER
    // ═══════════════════════════════════════════════════════
    public class User
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(100)] public string FullName { get; set; } = string.Empty;
        [Required, MaxLength(150)] public string Email { get; set; } = string.Empty;
        [Required] public string PasswordHash { get; set; } = string.Empty;
        /// <summary>admin | team_leader | member</summary>
        [Required] public string Role { get; set; } = "member";
        public int? TeamId { get; set; }
        [ForeignKey("TeamId")] public Team? Team { get; set; }
        public bool IsActive { get; set; } = true;
        public string? PasswordResetCode { get; set; }
        public DateTime? PasswordResetCodeExpiry { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<TaskItem> AssignedTasks { get; set; } = new List<TaskItem>();
        public ICollection<TaskItem> CreatedTasks { get; set; } = new List<TaskItem>();
        public ICollection<ChangeRequest> SubmittedRequests { get; set; } = new List<ChangeRequest>();
        public Team? LedTeam { get; set; }
    }

    // ═══════════════════════════════════════════════════════
    //  TEAM
    // ═══════════════════════════════════════════════════════
    public class Team
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(100)] public string Name { get; set; } = string.Empty;
        public int? TeamLeaderId { get; set; }
        [ForeignKey("TeamLeaderId")] public User? TeamLeader { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<User> Members { get; set; } = new List<User>();
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }

    // ═══════════════════════════════════════════════════════
    //  TASK
    // ═══════════════════════════════════════════════════════
    public class TaskItem
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(200)] public string Title { get; set; } = string.Empty;
        [MaxLength(1000)] public string? Description { get; set; }
        /// <summary>new | in_progress | blocked | done</summary>
        public string Status { get; set; } = "new";
        /// <summary>low | medium | high | critical</summary>
        public string Priority { get; set; } = "medium";
        /// <summary>simple | medium | complex</summary>
        public string Complexity { get; set; } = "medium";
        public double EstimatedEffort { get; set; } = 8;
        public double Weight { get; set; } = 0;
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime DueDate { get; set; } = DateTime.UtcNow.AddDays(7);
        public bool IsAcknowledged { get; set; } = false;
        public int? AssignedToId { get; set; }
        [ForeignKey("AssignedToId")] public User? AssignedTo { get; set; }
        public int? CreatedById { get; set; }
        [ForeignKey("CreatedById")] public User? CreatedBy { get; set; }
        public int? TeamId { get; set; }
        [ForeignKey("TeamId")] public Team? Team { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<ChangeRequest> ChangeRequests { get; set; } = new List<ChangeRequest>();
    }

    // ═══════════════════════════════════════════════════════
    //  CHANGE REQUEST
    // ═══════════════════════════════════════════════════════
    public class ChangeRequest
    {
        [Key] public int Id { get; set; }
        public int TaskId { get; set; }
        [ForeignKey("TaskId")] public TaskItem Task { get; set; } = null!;
        public int RequestedById { get; set; }
        [ForeignKey("RequestedById")] public User RequestedBy { get; set; } = null!;
        /// <summary>due_date_change | effort_increase | owner_change | status_change</summary>
        [Required] public string RequestType { get; set; } = string.Empty;
        [MaxLength(500)] public string Reason { get; set; } = string.Empty;
        [MaxLength(500)] public string CurrentValue { get; set; } = string.Empty;
        [MaxLength(500)] public string RequestedValue { get; set; } = string.Empty;
        /// <summary>pending | approved | rejected</summary>
        public string Status { get; set; } = "pending";
        public int? ReviewedById { get; set; }
        [ForeignKey("ReviewedById")] public User? ReviewedBy { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    // ═══════════════════════════════════════════════════════
    //  SYSTEM SETTINGS  (singleton row — Id always = 1)
    // ═══════════════════════════════════════════════════════
    public class SystemSettings
    {
        [Key] public int Id { get; set; } = 1;
        // Complexity multipliers
        public double ComplexitySimple { get; set; } = 1.0;
        public double ComplexityMedium { get; set; } = 1.5;
        public double ComplexityComplex { get; set; } = 2.0;
        // Priority multipliers
        public double PriorityLow { get; set; } = 1.0;
        public double PriorityMedium { get; set; } = 1.2;
        public double PriorityHigh { get; set; } = 1.5;
        public double PriorityCritical { get; set; } = 2.0;
        // Workload thresholds (weight ranges)
        public double WorkloadAvailableUpperLimit { get; set; } = 15;
        public double WorkloadModerateUpperLimit { get; set; } = 25;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
