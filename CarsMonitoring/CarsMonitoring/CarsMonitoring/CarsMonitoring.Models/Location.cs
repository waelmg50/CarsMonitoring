namespace Locations.Models
{
    public class Location : BaseEntity
    {
        public string LocationName { get; set; } = string.Empty;
        public int LocationTypeId { get; set; }
        public string BoardIPAddress { get; set; } = string.Empty;
        public int BoardSerialPortNumber { get; set; }
        public int SerailNumber { get; set; }
        public string DomainName { get; set; }
        public string ComminucationPassword { get; set; }
        public byte NoOfGates { get; set; }
        public string CameraIPAddress { get; set; }
        public string CameraUserName { get; set; }
        public string CameraPassword { get; set; }
        public string CameraUrl { get; set; }
    }
}
