using FoodDeliveryAPI.Enums;

namespace FoodDeliveryAPI.Models
{
    public class SupportIssue
    {
        public int SupportIssueId { get; set; }

        public int? OrderId { get; set; }

        public int ReportedByUserId { get; set; }

        public IssueType IssueType { get; set; }

        public string Description { get; set; } = string.Empty;

        public SupportIssueStatus Status { get; set; }
            = SupportIssueStatus.Open;

        public SupportIssuePriority Priority { get; set; }
            = SupportIssuePriority.Medium;

        public string? Resolution { get; set; }

       
        public ResolutionType? ResolutionType { get; set; }
         public int? ResolvedByAdminId { get; set; }


        public DateTime CreatedAt { get; set; }

        public DateTime? ResolvedAt { get; set; }
    }
}