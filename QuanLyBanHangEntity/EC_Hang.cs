using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyBanHangEntity
{
    [Table("Hang")]
    public class EC_Hang
    {
        [Key]
        [StringLength(50)]
        public string MaHang { get; set; }

        [StringLength(100)]
        public string TenHang { get; set; }

        [StringLength(20)]
        public string DVT { get; set; }

        [Column(TypeName = "decimal")]
        public decimal? DonGiaHang { get; set; }

        [StringLength(100)]
        public string NhaSX { get; set; }

        [StringLength(500)]
        public string MoTa { get; set; }

        public int? SoLuongCon { get; set; }

        // Tên property cũ là SLCon nhưng cột DB là SoLuongCon — dùng NotMapped alias
        [NotMapped]
        public string SLCon
        {
            get { return SoLuongCon.HasValue ? SoLuongCon.Value.ToString() : "0"; }
            set { if (int.TryParse(value, out int v)) SoLuongCon = v; }
        }

        [StringLength(500)]
        public string HinhAnh { get; set; }

        // Navigation property
        public virtual ICollection<EC_ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<EC_ChiTietHoaDon>();
    }
}
