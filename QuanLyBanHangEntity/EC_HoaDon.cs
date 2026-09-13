using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyBanHangEntity
{
    [Table("HoaDon")]
    public class EC_HoaDon
    {
        [Key]
        [StringLength(50)]
        public string MaHD { get; set; }

        public DateTime? NgayLap { get; set; }

        [StringLength(50)]
        public string MaKH { get; set; }

        [StringLength(50)]
        public string MaNV { get; set; }

        // Navigation properties
        [ForeignKey("MaKH")]
        public virtual EC_KhachHang KhachHang { get; set; }

        [ForeignKey("MaNV")]
        public virtual EC_NhanVien NhanVien { get; set; }

        public virtual ICollection<EC_ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<EC_ChiTietHoaDon>();
    }
}
