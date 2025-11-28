using Mmu.Mlh.BexioIntegration.Abstractions.Areas.Timesheets;

namespace Mmu.Mlh.BexioIntegration.Areas.Timesheets
{
    internal static class TimesheetMapper
    {
        internal static Timesheet MapToModel(this TimesheetDto dto)
        {
            return new Timesheet
            {
                allowable_bill = dto.allowable_bill,
                charge = dto.charge,
                client_service_id = dto.client_service_id,
                contact_id = dto.contact_id,
                Date = DateOnly.FromDateTime(DateTime.ParseExact(dto.date, "yyyy-MM-dd", null)),
                duration = dto.duration,
                estimated_time = dto.estimated_time,
                id = dto.id,
                pr_milestone_id = dto.pr_milestone_id,
                pr_package_id = dto.pr_package_id,
                pr_project_id = dto.pr_project_id,
                running = dto.running,
                status_id = dto.status_id,
                sub_contact_id = dto.sub_contact_id,
                text = dto.text,
                tracking = dto.tracking.MapToModel(),
                travel_charge = dto.travel_charge,
                travel_distance = dto.travel_distance,
                travel_time = dto.travel_time,
                user_id = dto.user_id
            };
        }

        private static Tracking MapToModel(this TrackingDto dto)
        {
            return new Tracking
            {
                date = dto.date,
                duration = dto.duration,
                type = dto.type
            };
        }
    }
}
