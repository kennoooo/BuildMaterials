using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildMaterials
{
    /// <summary>Таблица «Поставщики» (dbo.Suppliers).</summary>
    [Table("Suppliers")]
    public class Suppliers
    {
        public Suppliers()
        {
            Products = new HashSet<Products>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SupplierId { get; set; }

        [Required]
        public string SupplierName { get; set; }

        public virtual ICollection<Products> Products { get; set; }
    }
}
