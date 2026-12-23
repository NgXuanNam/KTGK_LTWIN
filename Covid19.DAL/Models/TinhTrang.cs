using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Covid19.DAL.Models;

[Table("TinhTrang")]
public class TinhTrang
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int MaTT { get; set; }

    [Required]
    [MaxLength(150)]
    public string TenTT { get; set; } = "";

    public ICollection<BenhNhan> BenhNhans { get; set; } = new List<BenhNhan>();
}
