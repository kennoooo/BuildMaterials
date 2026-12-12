using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildMaterials
{
    /// <summary>Таблица «Производители» (dbo.Manufacturers).</summary>
    [Table("Manufacturers")]
    public class Manufacturers
    {
        public Manufacturers()
        {
            Products = new HashSet<Products>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ManufacturerId { get; set; }

        [Required]
        public string ManufacturerName { get; set; }

        public virtual ICollection<Products> Products { get; set; }
    }
}
