using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildMaterials
{
    /// <summary>Таблица «Единицы измерения» (dbo.Units).</summary>
    [Table("Units")]
    public class Units
    {
        public Units()
        {
            Products = new HashSet<Products>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UnitId { get; set; }

        [Required]
        public string UnitName { get; set; }

        public virtual ICollection<Products> Products { get; set; }
    }
}
