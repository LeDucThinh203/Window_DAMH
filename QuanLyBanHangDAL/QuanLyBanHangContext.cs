using QuanLyBanHangEntity;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace QuanLyBanHangDAL
{
    public class QuanLyBanHangContext : DbContext
    {
        public QuanLyBanHangContext()
            : base("name=QuanLyBanHangDB")
        {
            // Tắt lazy loading nếu không cần, bật lại nếu muốn dùng navigation property
            this.Configuration.LazyLoadingEnabled = false;
        }

        public DbSet<EC_KhachHang>     KhachHangs     { get; set; }
        public DbSet<EC_Hang>          Hangs           { get; set; }
        public DbSet<EC_NhanVien>      NhanViens       { get; set; }
        public DbSet<EC_HoaDon>        HoaDons         { get; set; }
        public DbSet<EC_ChiTietHoaDon> ChiTietHoaDons  { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Tắt convention tự thêm 's' vào tên bảng
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            // Composite key cho ChiTietHoaDon (MaHD + MaHang)
            modelBuilder.Entity<EC_ChiTietHoaDon>()
                .HasKey(c => new { c.MaHD, c.MaHang });

            // Quan hệ KhachHang -> HoaDon
            modelBuilder.Entity<EC_HoaDon>()
                .HasOptional(h => h.KhachHang)
                .WithMany(k => k.HoaDons)
                .HasForeignKey(h => h.MaKH);

            // Quan hệ NhanVien -> HoaDon
            modelBuilder.Entity<EC_HoaDon>()
                .HasOptional(h => h.NhanVien)
                .WithMany(n => n.HoaDons)
                .HasForeignKey(h => h.MaNV);

            // Quan hệ HoaDon -> ChiTietHoaDon (cascade delete)
            modelBuilder.Entity<EC_ChiTietHoaDon>()
                .HasRequired(c => c.HoaDon)
                .WithMany(h => h.ChiTietHoaDons)
                .HasForeignKey(c => c.MaHD)
                .WillCascadeOnDelete(true);

            // Quan hệ Hang -> ChiTietHoaDon
            modelBuilder.Entity<EC_ChiTietHoaDon>()
                .HasRequired(c => c.Hang)
                .WithMany(h => h.ChiTietHoaDons)
                .HasForeignKey(c => c.MaHang)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}
