using System.Text.Json.Serialization;

namespace Mmu.Mlh.BexioIntegration.Areas.Workpackages
{
    internal class WorkPackageDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("pr_milestone_id")]
        public int MilestoneId { get; set; }

        [JsonPropertyName("spent_time_in_hours")]
        public double SpentTimeInHours { get; set; }

        [JsonPropertyName("estimated_time_in_hours")]
        public double EstimatedTimeInHours { get; set; }

        [JsonPropertyName("comment")]
        public string Comment { get; set; }
    }
}
