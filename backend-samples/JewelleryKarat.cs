using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRent.Api.Models.Jewellery;

[Table("tbl_JewelleryKarat")]
public class JewelleryKarat
{
    [Key]
    [Column("karatId")]
    public decimal KaratId { get; set; }

    [Column("karatCode")]
    [MaxLength(20)]
    public string KaratCode { get; set; } = string.Empty;

    [Column("karatName")]
    [MaxLength(100)]
    public string KaratName { get; set; } = string.Empty;

    [Column("karatValue")]
    public decimal KaratValue { get; set; }

    [Column("purityPercent")]
    public decimal PurityPercent { get; set; }

    [Column("fineness")]
    public decimal Fineness { get; set; }

    [Column("sortOrder")]
    public int SortOrder { get; set; }

    [Column("isActive")]
    public bool IsActive { get; set; }

    [Column("narration")]
    [MaxLength(500)]
    public string? Narration { get; set; }

    [Column("createdAt")]
    public DateTime CreatedAt { get; set; }

    [Column("createdBy")]
    public decimal? CreatedBy { get; set; }

    [Column("modifiedAt")]
    public DateTime? ModifiedAt { get; set; }

    [Column("modifiedBy")]
    public decimal? ModifiedBy { get; set; }
}