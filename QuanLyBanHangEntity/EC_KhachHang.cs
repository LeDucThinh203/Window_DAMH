using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyBanHangEntity
{
    [Table("KhachHang")]
    public class EC_KhachHang
    {
        [Key]
        [StringLength(50)]
        public string MaKh { get; set; }

        [StringLength(100)]
        public string TenKH { get; set; }

        [Column("MaLoaiKH")]
        [StringLength(50)]
        public string MaLoai { get; set; }

        [StringLength(200)]
        public string DiaChi { get; set; }

        [StringLength(20)]
        public string DienThoai { get; set; }

        [StringLength(50)]
        public string TinhTrang { get; set; }

        // Navigation property
        public virtual ICollection<EC_HoaDon> HoaDons { get; set; } = new List<EC_HoaDon>();
    }
}
