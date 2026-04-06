using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ShoesShop.Models;

[Table("product")]
public partial class Product
{
    [Key]
    [Column("article")]
    [StringLength(255)]
    public string Article { get; set; } = null!;

    [Column("name_product_id")]
    public int? NameProductId { get; set; }

    [Column("unit_id")]
    public int? UnitId { get; set; }

    [Column("price")]
    [Precision(10, 2)]
    public decimal? Price { get; set; }

    [Column("supplier_id")]
    public int? SupplierId { get; set; }

    [Column("producer_id")]
    public int? ProducerId { get; set; }

    [Column("category_id")]
    public int? CategoryId { get; set; }

    [Column("discount")]
    public int? Discount { get; set; }

    [Column("remains")]
    public int? Remains { get; set; }

    [Column("description")]
    [StringLength(1000)]
    public string? Description { get; set; }

    [Column("image")]
    public byte[]? Image { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("Products")]
    public virtual Category? Category { get; set; }

    [ForeignKey("NameProductId")]
    [InverseProperty("Products")]
    public virtual GoodsName? NameProduct { get; set; }

    [InverseProperty("Product")]
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    [ForeignKey("ProducerId")]
    [InverseProperty("Products")]
    public virtual Producer? Producer { get; set; }

    [ForeignKey("SupplierId")]
    [InverseProperty("Products")]
    public virtual Supplier? Supplier { get; set; }

    [ForeignKey("UnitId")]
    [InverseProperty("Products")]
    public virtual Unit? Unit { get; set; }

    public String RowBackground
    {
        get
        {
            if (Discount > 15) return "#2E8B57";
            if (Remains == 0) return "LightBlue";
            return "White";
        }
    }

    public string HasDiscount => Discount > 0 ? "Visible" : "Collapsed";
    public decimal? FinalPrice => Price * (1 - Discount/100m);
}
