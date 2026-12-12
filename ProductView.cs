using System;
using System.Windows.Media;

namespace BuildMaterials
{
    /// <summary>Товар в виде, удобном для вывода в списке: цвета, цены, текст.</summary>
    internal class ProductView
    {
        private const decimal DiscountLimit = 12m;
        private static readonly Brush HighDiscountBrush = CreateBrush("#F4A460");
        private static readonly Brush OutOfStockBrush = CreateBrush("LightBlue");
        private static readonly Brush LightTextBrush = Brushes.White;
        private static readonly Brush DarkTextBrush = Brushes.Black;

        public ProductView(Products product)
        {
            Product = product;
        }

        public Products Product { get; private set; }

        public string Title
        {
            get { return Product.Categories.CategoryName + " | " + Product.ProductName; }
        }

        public string Description
        {
            get { return Product.Description; }
        }

        public string Manufacturer
        {
            get { return Product.Manufacturers.ManufacturerName; }
        }

        public string Supplier
        {
            get { return Product.Suppliers.SupplierName; }
        }

        public string Unit
        {
            get { return Product.Units.UnitName; }
        }

        public int Quantity
        {
            get { return Product.Quantity; }
        }

        public decimal Price
        {
            get { return Product.Price; }
        }

        public decimal Discount
        {
            get { return Product.Discount; }
        }

        public decimal FinalPrice
        {
            get { return Math.Round(Product.Price * (100 - Product.Discount) / 100, 2); }
        }

        /// <summary>Старая цена показывается (перечёркнутой красной) только если цена снижена.</summary>
        public string OldPriceText
        {
            get { return Product.Discount > 0 ? Product.Price.ToString("N2") + " " : string.Empty; }
        }

        public string FinalPriceText
        {
            get { return FinalPrice.ToString("N2") + " руб."; }
        }

        public string DiscountText
        {
            get { return Product.Discount.ToString("0.##") + "%"; }
        }

        public string QuantityText
        {
            get { return Product.Quantity.ToString(); }
        }

        public ImageSource Photo
        {
            get { return ImageHelper.Load(Product.Photo); }
        }

        /// <summary>Фон строки: нет на складе — приоритетнее, затем большая скидка.</summary>
        public Brush RowBackground
        {
            get
            {
                if (Product.Quantity <= 0)
                {
                    return OutOfStockBrush;
                }

                if (Product.Discount > DiscountLimit)
                {
                    return HighDiscountBrush;
                }

                return Brushes.White;
            }
        }

        /// <summary>Цвет остального текста (на тёмном фоне — светлый, чтобы текст читался).</summary>
        public Brush TextBrush
        {
            get { return DarkTextBrush; }
        }

        /// <summary>Строка для поиска по всем текстовым полям.</summary>
        public string SearchText
        {
            get
            {
                return string.Join(" ", Product.Article, Product.ProductName, Product.Description,
                    Product.Categories.CategoryName, Product.Manufacturers.ManufacturerName,
                    Product.Suppliers.SupplierName, Product.Units.UnitName).ToLower();
            }
        }

        private static Brush CreateBrush(string color)
        {
            Brush brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
            brush.Freeze();
            return brush;
        }
    }
}
