using System.ComponentModel.DataAnnotations;

namespace Locations.Models
{
    public class BaseEntity
    {
        [Key]
        public int Id { get; set; }
    }
}
