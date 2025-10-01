using System;

namespace Locations.Models
{
    public class CarAction : BaseEntity
    {
        public int? CarId { get; set; }
        public string CardNo { get; set; } = string.Empty;
        public string CarNo { get; set; }
        public int? SourceLocationId { get; set; }
        public DateTime? SourceActionDate { get; set; }
        public string SourceImage { get; set; }
        public int? TargetLocationId { get; set; }
        public DateTime? TargetActionDate { get; set; }
        public string TargetImage { get; set; }
    }
}
