using System.ComponentModel.DataAnnotations.Schema;

namespace ProjBookStore.Models
{
    [Table("orders")]
    public class Order
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("article_order")]
        public string? ArticleOrder { get; set; }

        [Column("order_date")]
        public DateTime? OrderDate { get; set; }

        [Column("delivery_date")]
        public DateTime? DeliveryDate { get; set; }

        [Column("pickup_point_id")]
        public int? PickupPointId { get; set; }

        [Column("client_full_name")]
        public string? ClientFullName { get; set; }

        [Column("receive_code")]
        public int? ReceiveCode { get; set; }

        [Column("status")]
        public string? Status { get; set; }

        [ForeignKey("PickupPointId")]
        public PickupPoint? PickupPoint { get; set; }
    }
}
