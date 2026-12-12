using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildMaterials
{
    /// <summary>Таблица «Товары» (dbo.Products).</summary>
    [Table("Products")]
    public class Products
    {
        public Products()
        {
            OrderItems = new HashSet<OrderItems>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ProductId { get; set; }

        [Required]
        public string Article { get; set; }

        [Required]
        public string ProductName { get; set; }

        public int UnitId { get; set; }

        public decimal Price { get; set; }

        public int SupplierId { get; set; }

        public int ManufacturerId { get; set; }

        public int CategoryId { get; set; }

        public decimal Discount { get; set; }

        public int Quantity { get; set; }

        public string Description { get; set; }

        public string Photo { get; set; }

        [ForeignKey("UnitId")]
        public virtual Units Units { get; set; }

        [ForeignKey("SupplierId")]
        public virtual Suppliers Suppliers { get; set; }

        [ForeignKey("ManufacturerId")]
        public virtual Manufacturers Manufacturers { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Categories Categories { get; set; }

        public virtual ICollection<OrderItems> OrderItems { get; set; }
    }
}
