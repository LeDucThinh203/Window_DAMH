using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyBanHangEntity
{
    [Table("ChiTietHoaDon")]
    public class EC_ChiTietHoaDon
    {
        // Khóa chính ghép (MaHD + MaHang) — cấu hình trong DbContext
        [StringLength(50)]
        public string MaHD { get; set; }

        [StringLength(50)]
        public string MaHang { get; set; }

        [Column("SoLuongMua")]
        public int? SoLuong { get; set; }

        [Column("DonGiaBan", TypeName = "decimal")]
        public decimal? DonGia { get; set; }

        [Column(TypeName = "decimal")]
        public decimal? ThanhTien { get; set; }

        // Navigation properties
        [ForeignKey("MaHD")]
        public virtual EC_HoaDon HoaDon { get; set; }

        [ForeignKey("MaHang")]
        public virtual EC_Hang Hang { get; set; }
    }
}
