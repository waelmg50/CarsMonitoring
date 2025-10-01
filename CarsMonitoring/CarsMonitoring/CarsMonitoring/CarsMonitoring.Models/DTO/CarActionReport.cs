using System;

namespace CarsMonitoring.Models.DTO
{
    public class CarActionReport
    {
        public string CardNo { get; set; }
        public string CarNo { get; set; }
        public DateTime? SourceActionDate { get; set; }
        public string SourceImage { get; set; }
        public DateTime? TargetActionDate { get; set; }
        public string TargetImage { get; set; }
        public string Duration { get; set; }
    }
}
