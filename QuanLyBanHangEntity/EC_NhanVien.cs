using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyBanHangEntity
{
    [Table("NhanVien")]
    public class EC_NhanVien
    {
        [Key]
        [StringLength(50)]
        public string MaNV { get; set; }

        [StringLength(100)]
        public string TenNV { get; set; }

        [StringLength(200)]
        public string DiaChi { get; set; }

        [StringLength(20)]
        public string DienThoai { get; set; }

        [StringLength(500)]
        public string HinhAnh { get; set; }

        [StringLength(50)]
        public string TenDN { get; set; }

        [StringLength(50)]
        public string MatKhau { get; set; }

        [StringLength(50)]
        public string TinhTrang { get; set; }

        // Navigation property
        public virtual ICollection<EC_HoaDon> HoaDons { get; set; } = new List<EC_HoaDon>();
    }
}
