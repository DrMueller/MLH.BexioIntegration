using System.Diagnostics.CodeAnalysis;
using JetBrains.Annotations;

namespace Mmu.Mlh.BexioIntegration.Abstractions.Areas.Timesheets
{
    [PublicAPI]
    [SuppressMessage("ReSharper", "InconsistentNaming")]
    public class Timesheet
    {
        public bool allowable_bill { get; set; }
        public object charge { get; set; }
        public int? client_service_id { get; set; }
        public int? contact_id { get; set; }
        public DateOnly Date { get; set; }
        public string duration { get; set; }
        public object estimated_time { get; set; }
        public int id { get; set; }
        public object pr_milestone_id { get; set; }
        public int? pr_package_id { get; set; }
        public int? pr_project_id { get; set; }
        public bool running { get; set; }
        public int? status_id { get; set; }
        public int? sub_contact_id { get; set; }
        public string text { get; set; }
        public Tracking tracking { get; set; }
        public object travel_charge { get; set; }
        public int travel_distance { get; set; }
        public object travel_time { get; set; }
        public int user_id { get; set; }
    }

    [PublicAPI]
    [SuppressMessage("ReSharper", "InconsistentNaming")]
    public class Tracking
    {
        public DateTime date { get; set; }
        public string duration { get; set; }
        public string type { get; set; } = "duration";

        public double CalculateEffort()
        {
            var timeParts = duration.Split(':');
            var hours = int.Parse(timeParts[0]);
            var minutes = int.Parse(timeParts[1]);
            var totalHours = hours + minutes / 60.0;

            return totalHours;
        }
    }
}