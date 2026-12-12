using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildMaterials
{
    /// <summary>Таблица «Пункты выдачи» (dbo.PickupPoints).</summary>
    [Table("PickupPoints")]
    public class PickupPoints
    {
        public PickupPoints()
        {
            Orders = new HashSet<Orders>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PickupPointId { get; set; }

        [Required]
        public string Address { get; set; }

        public virtual ICollection<Orders> Orders { get; set; }
    }
}
