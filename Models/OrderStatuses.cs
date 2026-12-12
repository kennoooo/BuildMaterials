using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildMaterials
{
    /// <summary>Таблица «Статусы заказов» (dbo.OrderStatuses).</summary>
    [Table("OrderStatuses")]
    public class OrderStatuses
    {
        public OrderStatuses()
        {
            Orders = new HashSet<Orders>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderStatusId { get; set; }

        [Required]
        public string StatusName { get; set; }

        public virtual ICollection<Orders> Orders { get; set; }
    }
}
