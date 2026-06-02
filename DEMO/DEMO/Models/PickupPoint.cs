using System.ComponentModel.DataAnnotations.Schema;

namespace ProjBookStore.Models
{
    [Table("pickup_points")]
    public class PickupPoint
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("address")]
        public string Address { get; set; } = "";
    }
}
