using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildMaterials
{
    /// <summary>Таблица «Заказы» (dbo.Orders).</summary>
    [Table("Orders")]
    public class Orders
    {
        public Orders()
        {
            OrderItems = new HashSet<OrderItems>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int OrderId { get; set; }

        [Column(TypeName = "date")]
        public DateTime OrderDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime DeliveryDate { get; set; }

        public int PickupPointId { get; set; }

        public int UserId { get; set; }

        public int ReceiveCode { get; set; }

        public int OrderStatusId { get; set; }

        [ForeignKey("PickupPointId")]
        public virtual PickupPoints PickupPoints { get; set; }

        [ForeignKey("UserId")]
        public virtual Users Users { get; set; }

        [ForeignKey("OrderStatusId")]
        public virtual OrderStatuses OrderStatuses { get; set; }

        public virtual ICollection<OrderItems> OrderItems { get; set; }
    }
}
