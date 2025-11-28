namespace Mmu.Mlh.BexioIntegration.Abstractions.Areas.WorkPackages
{
    public class WorkPackage
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int MilestoneId { get; set; }
        public double SpentTimeInHours { get; set; }
        public double EstimatedTimeInHours { get; set; }
        public string Comment { get; set; }
    }
}
