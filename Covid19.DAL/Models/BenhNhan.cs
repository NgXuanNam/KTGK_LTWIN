using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Covid19.DAL.Models;

[Table("BenhNhan")]
public class BenhNhan
{
    [Key]
    [MaxLength(6)]
    public string MaBN { get; set; } = "";

    [Required]
    [MaxLength(150)]
    public string TenBN { get; set; } = "";

    public int MaTT { get; set; }

    public string? GhiChu { get; set; }

    [MaxLength(6)]
    public string? BNTXG { get; set; }

    public TinhTrang TinhTrang { get; set; } = null!;
}
