using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Identity;
using System.Text.Json;

namespace WebQLBH.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }
        //1. Lập trình các hàm thao tác trên bảng DonViTinh
        public DbSet<DonViTinh> DonViTinhs { get; set; }
        public List<DonViTinh> DonViTinh_DS()
        {
            return DonViTinhs.FromSqlRaw("EXEC DonViTinh_DS").ToList();
        }
        public DonViTinh? DonViTinh_CT(byte MaDVT)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaDVT", MaDVT)
            };
            return DonViTinhs.FromSqlRaw("EXEC DonViTinh_CT @MaDVT", p).ToList().FirstOrDefault();
        }
        public int DonViTinh_Them(DonViTinh dvt) {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonViTinh_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenDVT", dvt.TenDVT));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq; 
        }
        public int DonViTinh_Sua(DonViTinh dvt)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonViTinh_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaDVT", dvt.MaDVT));
            cmd.Parameters.Add(new SqlParameter("@TenDVT", dvt.TenDVT));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int DonViTinh_Xoa(byte MaDVT)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonViTinh_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaDVT", MaDVT));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        //2. Lập trình các hàm thao tác trên bảng NhomSP
        public DbSet<NhomSP> NhomSPs { get; set; }
        public List<NhomSP> NhomSP_DS()
        {
            return NhomSPs.FromSqlRaw("EXEC NhomSP_DS").ToList();
        }
        public NhomSP? NhomSP_CT(byte MaNSP)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaNSP", MaNSP)
            };
            return NhomSPs.FromSqlRaw("EXEC NhomSP_CT @MaNSP", p).ToList().FirstOrDefault();
        }
        public int NhomSP_Them(NhomSP nsp)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhomSP_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenNSP", nsp.TenNSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int NhomSP_Sua(NhomSP nsp)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhomSP_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaNSP", nsp.MaNSP));
            cmd.Parameters.Add(new SqlParameter("@TenNSP", nsp.TenNSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int NhomSP_Xoa(byte MaNSP)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhomSP_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaNSP", MaNSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        //3. Lập trình các hàm thao tác trên bảng LoaiSP
        public DbSet<LoaiSP> LoaiSPs { get; set; }
        public List<LoaiSP> LoaiSP_DS()
        {
            var dsLoaiSP = LoaiSPs.FromSqlRaw("EXEC LoaiSP_DS").ToList();
            //Sau khi lấy dữ liệu từ bảng LoaiSP, duyệt qua từng dòng (từng
            //item), thêm thông tin chi tiết về nhóm sản phẩm liên quan từ bảng
            //NhomSP, để hiển thị tên nhóm sp thay vì hiển thị mã nhóm sp
            foreach(var item in dsLoaiSP)
            {
                item.NhomSP = NhomSP_CT(item.MaNSP);
            }
            return dsLoaiSP;
        }
        public LoaiSP LoaiSP_CT(short MaLSP)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaLSP", MaLSP)
            };
            var loaiSP = LoaiSPs.FromSqlRaw("EXEC LoaiSP_CT @MaLSP", p).ToList()
                .FirstOrDefault();
            if (loaiSP == null)
            {
                return null;
            }
            loaiSP.NhomSP = NhomSP_CT(loaiSP.MaNSP); // Sau khi lấy dữ liệu chi tiết từ bảng LoaiSP, thêm thông tin chi tiết về nhóm sản phẩm liên quan từ bảng NhómSP
            return loaiSP;
        }
        public int LoaiSP_Them(LoaiSP lsp)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "LoaiSP_Them";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@TenLSP", lsp.TenLSP));
            cmd.Parameters.Add(new SqlParameter("@MaNSP", lsp.MaNSP));

            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int LoaiSP_Sua(LoaiSP lsp)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "LoaiSP_Sua";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MaLSP", lsp.MaLSP));
            cmd.Parameters.Add(new SqlParameter("@TenLSP", lsp.TenLSP));
            cmd.Parameters.Add(new SqlParameter("@MaNSP", lsp.MaNSP));

            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();

            return kq;
        }
        public int LoaiSP_Xoa(short MaLSP)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "LoaiSP_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaLSP", MaLSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        //4. Lập trình các hàm thao tác trên bảng SanPham
        public DbSet<SanPham> SanPhams { get; set; }
        public List<SanPham> SanPham_DS()
        {
            var dsSanPham = SanPhams.FromSqlRaw("EXEC SanPham_DS").ToList();
            foreach (var item in dsSanPham)
            {
                item.LoaiSP = LoaiSP_CT(item.MaLSP);
                item.DonViTinh = DonViTinh_CT(item.MaDVT);
            }
            return dsSanPham;
        }
        public SanPham SanPham_CT(string MaSP)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaSP", MaSP)
            };
            var SP = SanPhams.FromSqlRaw("EXEC SanPham_CT @MaSP", p).ToList()
                .FirstOrDefault();
            if (SP == null)
            {
                return null;
            }
            SP.LoaiSP = LoaiSP_CT(SP.MaLSP); 
            SP.DonViTinh = DonViTinh_CT(SP.MaDVT);
            return SP;
        }
        public int SanPham_Them(SanPham sp)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "SanPham_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenSP", sp.TenSP));
            cmd.Parameters.Add(new SqlParameter("@AnhSP", sp.AnhSP));
            cmd.Parameters.Add(new SqlParameter("@MoTaCT", sp.MoTaCT));
            cmd.Parameters.Add(new SqlParameter("@DonGia", sp.DonGia));
            cmd.Parameters.Add(new SqlParameter("@MaLSP", sp.MaLSP));
            cmd.Parameters.Add(new SqlParameter("@MaDVT", sp.MaDVT));

            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();

            return kq;
        }
        public int SanPham_Sua(SanPham sp)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "SanPham_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaSP", sp.MaSP));
            cmd.Parameters.Add(new SqlParameter("@TenSP", sp.TenSP));
            cmd.Parameters.Add(new SqlParameter("@AnhSP", sp.AnhSP));
            cmd.Parameters.Add(new SqlParameter("@MoTaCT", sp.MoTaCT));
            cmd.Parameters.Add(new SqlParameter("@DonGia", sp.DonGia));
            cmd.Parameters.Add(new SqlParameter("@MaLSP", sp.MaLSP));
            cmd.Parameters.Add(new SqlParameter("@MaDVT", sp.MaDVT));

            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();

            return kq;
        }
        public int SanPham_Xoa(string MaSP)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "SanPham_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaSP", MaSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        //5. Lập trình các hàm thao tác trên bảng Tinh
        public DbSet<Tinh> Tinhs { get; set; }
        public List<Tinh> Tinh_DS()
        {
            return Tinhs.FromSqlRaw("EXEC Tinh_DS").ToList();
        }
        public Tinh? Tinh_CT(string MaTinh)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaTinh", MaTinh)
            };
            return Tinhs.FromSqlRaw("EXEC Tinh_CT @MaTinh", p).ToList().FirstOrDefault();
        }
        public int Tinh_Them(Tinh tinh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "Tinh_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenTinh", tinh.TenTinh));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int Tinh_Sua(Tinh tinh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "Tinh_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaTinh", tinh.MaTinh));
            cmd.Parameters.Add(new SqlParameter("@TenTinh", tinh.TenTinh));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int Tinh_Xoa(string MaTinh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "Tinh_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaTinh", MaTinh));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        //6. Lập trình các hàm thao tác trên bảng XaPhuong
        public DbSet<XaPhuong> XaPhuongs { get; set; }
        public List<XaPhuong> XaPhuong_DS()
        {
            var dsXaPhuong = XaPhuongs.FromSqlRaw("EXEC XaPhuong_DS").ToList();

            foreach (var item in dsXaPhuong)
            {
                item.Tinh = Tinh_CT(item.MaTinh);
            }

            return dsXaPhuong;
        }
        public XaPhuong XaPhuong_CT(string MaXP)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaXP", MaXP)
            };

            var xaPhuong = XaPhuongs.FromSqlRaw("EXEC XaPhuong_CT @MaXP", p)
                .ToList().FirstOrDefault();

            if (xaPhuong == null)
            {
                return null;
            }

            xaPhuong.Tinh = Tinh_CT(xaPhuong.MaTinh);
            return xaPhuong;
        }
        public int XaPhuong_Them(XaPhuong xp)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "XaPhuong_Them";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@TenXP", xp.TenXP));
            cmd.Parameters.Add(new SqlParameter("@MaTinh", xp.MaTinh));

            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int XaPhuong_Sua(XaPhuong xp)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "XaPhuong_Sua";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MaXP", xp.MaXP));
            cmd.Parameters.Add(new SqlParameter("@TenXP", xp.TenXP));
            cmd.Parameters.Add(new SqlParameter("@MaTinh", xp.MaTinh));

            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();

            return kq;
        }
        public int XaPhuong_Xoa(string MaXP)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "XaPhuong_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaXP", MaXP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        //7. Lập trình các hàm thao tác trên bảng PhongBan
        public DbSet<PhongBan> PhongBans { get; set; }
        public List<PhongBan> PhongBan_DS()
        {
            return PhongBans.FromSqlRaw("EXEC PhongBan_DS").ToList();
        }
        public PhongBan? PhongBan_CT(byte MaPB)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaPB", MaPB)
            };
            return PhongBans.FromSqlRaw("EXEC PhongBan_CT @MaPB", p).ToList().FirstOrDefault();
        }
        public int PhongBan_Them(PhongBan pb)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "PhongBan_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenPB", pb.TenPB));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int PhongBan_Sua(PhongBan pb)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "PhongBan_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaPB", pb.MaPB));
            cmd.Parameters.Add(new SqlParameter("@TenPB", pb.TenPB));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int PhongBan_Xoa(byte MaPB)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "PhongBan_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaPB", MaPB));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        //5. Thao tác trên bảng NhanVien
        public DbSet<NhanVien> NhanViens { get; set; }
        public List<NhanVien> NhanVien_DS()
        {
            var dsNhanVien = NhanViens.FromSqlRaw("EXEC NhanVien_DS").ToList();

            foreach (var item in dsNhanVien)
            {
                item.PhongBan = PhongBan_CT(item.MaPB);
            }
            return dsNhanVien;
        }
        public NhanVien NhanVien_CT(byte MaNV)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaNV", MaNV)
            };
            var nhanVien = NhanViens.FromSqlRaw("EXEC NhanVien_CT @MaNV", p).ToList().FirstOrDefault();
            nhanVien.PhongBan = PhongBan_CT(nhanVien.MaPB);
            return nhanVien;
        }
        public int NhanVien_Them(NhanVien nv)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhanVien_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@HoNV", nv.HoNV));
            cmd.Parameters.Add(new SqlParameter("@TenNV", nv.TenNV));
            cmd.Parameters.Add(new SqlParameter("@DienThoai", nv.DienThoai));
            cmd.Parameters.Add(new SqlParameter("@Email", nv.Email));
            cmd.Parameters.Add(new SqlParameter("@TenDN", nv.TenDN));
            cmd.Parameters.Add(new SqlParameter("@AnhNV", nv.AnhNV ?? (object)DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@MaPB", nv.MaPB));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int NhanVien_Sua(NhanVien nv)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhanVien_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaNV", nv.MaNV));
            cmd.Parameters.Add(new SqlParameter("@HoNV", nv.HoNV));
            cmd.Parameters.Add(new SqlParameter("@TenNV", nv.TenNV));
            cmd.Parameters.Add(new SqlParameter("@DienThoai", nv.DienThoai));
            cmd.Parameters.Add(new SqlParameter("@Email", nv.Email));
            cmd.Parameters.Add(new SqlParameter("@TenDN", nv.TenDN));
            cmd.Parameters.Add(new SqlParameter("@AnhNV", nv.AnhNV ?? (object)DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@MaPB", nv.MaPB));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int NhanVien_Xoa(byte MaNV)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhanVien_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaNV", MaNV));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public byte NhanVien_DangNhap(string TenDN, string MatKhau) //Trả về Mã nhân viên nếu đăng nhập thành công
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhanVien_DangNhap";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenDN", TenDN));
            cmd.Parameters.Add(new SqlParameter("@MatKhau", MatKhau));
            Database.OpenConnection();
            var reader = cmd.ExecuteReader();
            byte maNV = 0;
            if (reader.Read())//Nếu có dữ liệu để đọc
            {
                maNV = byte.Parse(reader["MaNV"].ToString());
            }
            Database.CloseConnection();
            return maNV;
        }
        public int NhanVien_DoiMatKhau(string TenDN, string MatKhauCu, string MatKhauMoi)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhanVien_DoiMatKhau";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenDN", TenDN));
            cmd.Parameters.Add(new SqlParameter("@MatKhauCu", MatKhauCu));
            cmd.Parameters.Add(new SqlParameter("@MatKhauMoi", MatKhauMoi));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int NhanVien_ResetMatKhau(string TenDN)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhanVien_ResetMatKhau";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenDN", TenDN));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }

        //Lay danh sach quyen cua nhan vien
        public List<byte> NhanVien_LayQuyen(byte MaNV)
        {
            var dsQuyen = new List<byte>();

            var connection = Database.GetDbConnection();

            bool moKetNoi = connection.State != ConnectionState.Open;

            if (moKetNoi)
            {
                Database.OpenConnection();
            }

            try
            {
                using var cmd = connection.CreateCommand();

                cmd.CommandText = "NhanVien_LayQuyen";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MaNV", MaNV));

                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    dsQuyen.Add(Convert.ToByte(reader["MaQuyen"]));
                }
            }
            finally
            {
                if (moKetNoi)
                {
                    Database.CloseConnection();
                }
            }

            return dsQuyen;
        }
        //9. Thao tác trên bảng Quyen
        public DbSet<Quyen> Quyens { get; set; }
        public List<Quyen> Quyen_DS()
        {
            return Quyens.FromSqlRaw("EXEC Quyen_DS").ToList();
        }
        public Quyen? Quyen_CT(byte MaQuyen)
        {
            var p = new[]
            {
        new Microsoft.Data.SqlClient.SqlParameter("@MaQuyen", MaQuyen)
    };
            return Quyens.FromSqlRaw("EXEC Quyen_CT @MaQuyen", p).ToList().FirstOrDefault();
        }
        public int Quyen_Them(Quyen q)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "Quyen_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenQuyen", q.TenQuyen));
            cmd.Parameters.Add(new SqlParameter("@MoTa", q.MoTa ?? (object)DBNull.Value));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int Quyen_Sua(Quyen q)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "Quyen_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaQuyen", q.MaQuyen));
            cmd.Parameters.Add(new SqlParameter("@TenQuyen", q.TenQuyen));
            cmd.Parameters.Add(new SqlParameter("@MoTa", q.MoTa ?? (object)DBNull.Value));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int Quyen_Xoa(byte MaQuyen)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "Quyen_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaQuyen", MaQuyen));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        //10. Thao tác trên bảng PhanQuyen
        public DbSet<PhanQuyen> PhanQuyens { get; set; }
        public List<PhanQuyen> PhanQuyen_DS()
        {
            var dsPhanQuyen = PhanQuyens.FromSqlRaw("EXEC PhanQuyen_DS").ToList();

            foreach (var item in dsPhanQuyen)
            {
                item.Quyen = Quyen_CT(item.MaQuyen);
                item.NhanVien = NhanVien_CT(item.MaNV);
            }

            return dsPhanQuyen;
        }
        public PhanQuyen PhanQuyen_CT(byte MaQuyen, byte MaNV)
        {
            var p = new[]
            {
        new Microsoft.Data.SqlClient.SqlParameter("@MaQuyen", MaQuyen),
        new Microsoft.Data.SqlClient.SqlParameter("@MaNV", MaNV)
    };

            var phanQuyen = PhanQuyens.FromSqlRaw(
                "EXEC PhanQuyen_CT @MaQuyen, @MaNV", p).ToList().FirstOrDefault();

            phanQuyen.Quyen = Quyen_CT(phanQuyen.MaQuyen);
            phanQuyen.NhanVien = NhanVien_CT(phanQuyen.MaNV);

            return phanQuyen;
        }
        public int PhanQuyen_Them(PhanQuyen pq)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "PhanQuyen_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaQuyen", pq.MaQuyen));
            cmd.Parameters.Add(new SqlParameter("@MaNV", pq.MaNV));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int PhanQuyen_Sua(byte MaQuyenCu, byte MaNVCu, PhanQuyen pq)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "PhanQuyen_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaQuyenCu", MaQuyenCu));
            cmd.Parameters.Add(new SqlParameter("@MaNVCu", MaNVCu));
            cmd.Parameters.Add(new SqlParameter("@MaQuyen", pq.MaQuyen));
            cmd.Parameters.Add(new SqlParameter("@MaNV", pq.MaNV));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int PhanQuyen_Xoa(byte MaQuyen, byte MaNV)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "PhanQuyen_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaQuyen", MaQuyen));
            cmd.Parameters.Add(new SqlParameter("@MaNV", MaNV));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        //11. Thao tác trên bảng NhaCC
        public DbSet<NhaCC> NhaCCs { get; set; }
        public List<NhaCC> NhaCC_DS()
        {
            var dsNhaCC = NhaCCs.FromSqlRaw("EXEC NhaCC_DS").ToList();

            foreach (var item in dsNhaCC)
            {
                item.XaPhuong = XaPhuong_CT(item.MaXP);
            }
            return dsNhaCC;
        }
        public NhaCC NhaCC_CT(short MaNCC)
        {
            var p = new[]
            {
        new Microsoft.Data.SqlClient.SqlParameter("@MaNCC", MaNCC)
    };

            var nhaCC = NhaCCs.FromSqlRaw("EXEC NhaCC_CT @MaNCC", p).ToList().FirstOrDefault();

            nhaCC.XaPhuong = XaPhuong_CT(nhaCC.MaXP);
            return nhaCC;
        }
        public int NhaCC_Them(NhaCC ncc)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhaCC_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenNCC", ncc.TenNCC));
            cmd.Parameters.Add(new SqlParameter("@DienThoai", ncc.DienThoai ?? (object)DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@Email", ncc.Email ?? (object)DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@DiaChi", ncc.DiaChi));
            cmd.Parameters.Add(new SqlParameter("@MaXP", ncc.MaXP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int NhaCC_Sua(NhaCC ncc)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhaCC_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaNCC", ncc.MaNCC));
            cmd.Parameters.Add(new SqlParameter("@TenNCC", ncc.TenNCC));
            cmd.Parameters.Add(new SqlParameter("@DienThoai", ncc.DienThoai ?? (object)DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@Email", ncc.Email ?? (object)DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@DiaChi", ncc.DiaChi));
            cmd.Parameters.Add(new SqlParameter("@MaXP", ncc.MaXP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int NhaCC_Xoa(short MaNCC)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhaCC_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaNCC", MaNCC));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        //12. Thao tác trên bảng DonMH
        public DbSet<DonMH> DonMHs { get; set; }
        public List<DonMH> DonMH_DS()
        {
            var dsDonMH = DonMHs.FromSqlRaw("EXEC DonMH_DS").ToList();

            foreach (var item in dsDonMH)
            {
                item.NhanVien = NhanVien_CT(item.MaNV);
                item.NhaCC = NhaCC_CT(item.MaNCC);
            }
            return dsDonMH;
        }
        public DonMH DonMH_CT(string MaDMH)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaDMH", MaDMH)
            };

            var donMH = DonMHs.FromSqlRaw("EXEC DonMH_CT @MaDMH", p).ToList().FirstOrDefault();

            donMH.NhanVien = NhanVien_CT(donMH.MaNV);
            donMH.NhaCC = NhaCC_CT(donMH.MaNCC);
            return donMH;
        }
        public int DonMH_Them(DonMH dmh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonMH_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@NgayDat", dmh.NgayDat));
            cmd.Parameters.Add(new SqlParameter("@NgayGiao", dmh.NgayGiao ?? (object)DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@MaNV", dmh.MaNV));
            cmd.Parameters.Add(new SqlParameter("@MaNCC", dmh.MaNCC));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int DonMH_Sua(DonMH dmh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonMH_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaDMH", dmh.MaDMH));
            cmd.Parameters.Add(new SqlParameter("@NgayDat", dmh.NgayDat));
            cmd.Parameters.Add(new SqlParameter("@NgayGiao", dmh.NgayGiao ?? (object)DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@MaNV", dmh.MaNV));
            cmd.Parameters.Add(new SqlParameter("@MaNCC", dmh.MaNCC));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int DonMH_Xoa(string MaDMH)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonMH_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaDMH", MaDMH));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int DonMH_XacNhanNhanHang(string MaDMH)
        {
            var cmd = Database.GetDbConnection().CreateCommand();

            cmd.CommandText = "DonMH_XacNhanNhanHang";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MaDMH", MaDMH));

            Database.OpenConnection();

            try
            {
                var kq = cmd.ExecuteNonQuery();
                return kq;
            }
            finally
            {
                Database.CloseConnection();
            }
        }
        //13. Thao tác trên bảng CTMH
        public DbSet<CTMH> CTMHs { get; set; }
        public List<CTMH> CTMH_DS()
        {
            var dsCTMH = CTMHs.FromSqlRaw("EXEC CTMH_DS").ToList();

            foreach (var item in dsCTMH)
            {
                item.DonMH = DonMH_CT(item.MaDMH);
                item.SanPham = SanPham_CT(item.MaSP);
            }
            return dsCTMH;
        }
        public List<CTMH> CTMH_DS_TheoDon(string MaDMH)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaDMH", MaDMH)
            };

            var dsCTMH = CTMHs.FromSqlRaw(
                "EXEC CTMH_DS_TheoDon @MaDMH", p).ToList();

            foreach (var item in dsCTMH)
            {
                item.SanPham = SanPham_CT(item.MaSP);
            }

            return dsCTMH;
        }
        public CTMH CTMH_CT(string MaDMH, string MaSP)
        {
            var p = new[]
            {
        new Microsoft.Data.SqlClient.SqlParameter("@MaDMH", MaDMH),
        new Microsoft.Data.SqlClient.SqlParameter("@MaSP", MaSP)
    };

            var ctmh = CTMHs.FromSqlRaw("EXEC CTMH_CT @MaDMH, @MaSP", p).ToList().FirstOrDefault();

            ctmh.DonMH = DonMH_CT(ctmh.MaDMH);
            ctmh.SanPham = SanPham_CT(ctmh.MaSP);
            return ctmh;
        }
        public int CTMH_Them(CTMH ct)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "CTMH_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaDMH", ct.MaDMH));
            cmd.Parameters.Add(new SqlParameter("@MaSP", ct.MaSP));
            cmd.Parameters.Add(new SqlParameter("@SLM", ct.SLM));
            cmd.Parameters.Add(new SqlParameter("@DGM", ct.DGM));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int CTMH_Sua(CTMH ct)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "CTMH_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaDMH", ct.MaDMH));
            cmd.Parameters.Add(new SqlParameter("@MaSP", ct.MaSP));
            cmd.Parameters.Add(new SqlParameter("@SLM", ct.SLM));
            cmd.Parameters.Add(new SqlParameter("@DGM", ct.DGM));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int CTMH_Xoa(string MaDMH, string MaSP)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "CTMH_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaDMH", MaDMH));
            cmd.Parameters.Add(new SqlParameter("@MaSP", MaSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        //14. Thao tác trên bảng KhachHang
        public DbSet<KhachHang> KhachHangs { get; set; }
        public List<KhachHang> KhachHang_DS()
        {
            var dsKhachHang = KhachHangs.FromSqlRaw("EXEC KhachHang_DS").ToList();

            foreach (var item in dsKhachHang)
            {
                item.XaPhuong = XaPhuong_CT(item.MaXP);
            }
            return dsKhachHang;
        }
        public KhachHang KhachHang_CT(short MaKH)
        {
            var p = new[]
            {
        new Microsoft.Data.SqlClient.SqlParameter("@MaKH", MaKH)
    };

            var khachHang = KhachHangs.FromSqlRaw("EXEC KhachHang_CT @MaKH", p).ToList().FirstOrDefault();

            khachHang.XaPhuong = XaPhuong_CT(khachHang.MaXP);
            return khachHang;
        }
        public int KhachHang_Them(KhachHang kh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "KhachHang_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@HoKH", kh.HoKH));
            cmd.Parameters.Add(new SqlParameter("@TenKH", kh.TenKH));
            cmd.Parameters.Add(new SqlParameter("@DienThoai", kh.DienThoai ?? (object)DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@Email", kh.Email ?? (object)DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@DiaChi", kh.DiaChi));
            cmd.Parameters.Add(new SqlParameter("@MaXP", kh.MaXP));
            cmd.Parameters.Add(new SqlParameter("@TenDN", kh.TenDN));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int KhachHang_Sua(KhachHang kh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "KhachHang_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaKH", kh.MaKH));
            cmd.Parameters.Add(new SqlParameter("@HoKH", kh.HoKH));
            cmd.Parameters.Add(new SqlParameter("@TenKH", kh.TenKH));
            cmd.Parameters.Add(new SqlParameter("@DienThoai", kh.DienThoai ?? (object)DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@Email", kh.Email ?? (object)DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@DiaChi", kh.DiaChi));
            cmd.Parameters.Add(new SqlParameter("@MaXP", kh.MaXP));
            cmd.Parameters.Add(new SqlParameter("@TenDN", kh.TenDN));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int KhachHang_Xoa(short MaKH)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "KhachHang_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaKH", MaKH));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public short KhachHang_DangNhap(string TenDN, string MatKhau)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "KhachHang_DangNhap";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenDN", TenDN));
            cmd.Parameters.Add(new SqlParameter("@MatKhau", MatKhau));
            Database.OpenConnection();
            var reader = cmd.ExecuteReader();

            short maKH = 0;
            if (reader.Read())
            {
                maKH = short.Parse(reader["MaKH"].ToString());
            }

            Database.CloseConnection();
            return maKH;
        }
        public int KhachHang_DoiMatKhau(string TenDN, string MatKhauCu, string MatKhauMoi)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "KhachHang_DoiMatKhau";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenDN", TenDN));
            cmd.Parameters.Add(new SqlParameter("@MatKhauCu", MatKhauCu));
            cmd.Parameters.Add(new SqlParameter("@MatKhauMoi", MatKhauMoi));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int KhachHang_ResetMatKhau(string TenDN)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "KhachHang_ResetMatKhau";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenDN", TenDN));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        //Khách hàng tự đăng ký tài khoản, trả về mã khách hàng mới
        public short KhachHang_DangKy(KhachHang kh, string MatKhau)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "KhachHang_DangKy";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@HoKH", kh.HoKH));
            cmd.Parameters.Add(new SqlParameter("@TenKH", kh.TenKH));
            cmd.Parameters.Add(new SqlParameter("@DienThoai", kh.DienThoai ?? (object)DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@Email", kh.Email ?? (object)DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@DiaChi", kh.DiaChi));
            cmd.Parameters.Add(new SqlParameter("@MaXP", kh.MaXP));
            cmd.Parameters.Add(new SqlParameter("@TenDN", kh.TenDN));
            cmd.Parameters.Add(new SqlParameter("@MatKhau", MatKhau));
            Database.OpenConnection();
            try
            {
                return Convert.ToInt16(cmd.ExecuteScalar());
            }
            finally
            {
                Database.CloseConnection();
            }
        }
        //15. Thao tác trên bảng DonBH
        public DbSet<DonBH> DonBHs { get; set; }
        public List<DonBH> DonBH_DS()
        {
            var dsDonBH = DonBHs.FromSqlRaw("EXEC DonBH_DS").ToList();

            foreach (var item in dsDonBH)
            {
                item.XaPhuong = XaPhuong_CT(item.MaXP);
                item.NhanVien = NhanVien_CT(item.MaNV);
                item.KhachHang = KhachHang_CT(item.MaKH);
            }
            return dsDonBH;
        }
        public DonBH DonBH_CT(string MaDBH)
        {
            var p = new[]
            {
        new Microsoft.Data.SqlClient.SqlParameter("@MaDBH", MaDBH)
    };

            var donBH = DonBHs.FromSqlRaw("EXEC DonBH_CT @MaDBH", p).ToList().FirstOrDefault();

            donBH.XaPhuong = XaPhuong_CT(donBH.MaXP);
            donBH.NhanVien = NhanVien_CT(donBH.MaNV);
            donBH.KhachHang = KhachHang_CT(donBH.MaKH);

            return donBH;
        }
        public int DonBH_Them(DonBH dbh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonBH_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@NgayDat", dbh.NgayDat));
            cmd.Parameters.Add(new SqlParameter("@NgayGiao", dbh.NgayGiao ?? (object)DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@DCGH", dbh.DCGH));
            cmd.Parameters.Add(new SqlParameter("@MaXP", dbh.MaXP));
            cmd.Parameters.Add(new SqlParameter("@MaNV", dbh.MaNV));
            cmd.Parameters.Add(new SqlParameter("@MaKH", dbh.MaKH));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int DonBH_Sua(DonBH dbh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonBH_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaDBH", dbh.MaDBH));
            cmd.Parameters.Add(new SqlParameter("@NgayDat", dbh.NgayDat));
            cmd.Parameters.Add(new SqlParameter("@NgayGiao", dbh.NgayGiao ?? (object)DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@DCGH", dbh.DCGH));
            cmd.Parameters.Add(new SqlParameter("@MaXP", dbh.MaXP));
            cmd.Parameters.Add(new SqlParameter("@MaNV", dbh.MaNV));
            cmd.Parameters.Add(new SqlParameter("@MaKH", dbh.MaKH));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int DonBH_Xoa(string MaDBH)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonBH_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaDBH", MaDBH));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        //16. Thao tác trên bảng CTBH
        public DbSet<CTBH> CTBHs { get; set; }
        public List<CTBH> CTBH_DS()
        {
            var dsCTBH = CTBHs.FromSqlRaw("EXEC CTBH_DS").ToList();

            foreach (var item in dsCTBH)
            {
                item.DonBH = DonBH_CT(item.MaDBH);
                item.SanPham = SanPham_CT(item.MaSP);
            }
            return dsCTBH;
        }
        public CTBH CTBH_CT(string MaDBH, string MaSP)
        {
            var p = new[]
            {
        new Microsoft.Data.SqlClient.SqlParameter("@MaDBH", MaDBH),
        new Microsoft.Data.SqlClient.SqlParameter("@MaSP", MaSP)
    };

            var ctbh = CTBHs.FromSqlRaw(
                "EXEC CTBH_CT @MaDBH, @MaSP", p).ToList().FirstOrDefault();

            ctbh.DonBH = DonBH_CT(ctbh.MaDBH);
            ctbh.SanPham = SanPham_CT(ctbh.MaSP);
            return ctbh;
        }
        public int CTBH_Them(CTBH ct)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "CTBH_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaDBH", ct.MaDBH));
            cmd.Parameters.Add(new SqlParameter("@MaSP", ct.MaSP));
            cmd.Parameters.Add(new SqlParameter("@SLB", ct.SLB));
            cmd.Parameters.Add(new SqlParameter("@DGB", ct.DGB));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int CTBH_Sua(CTBH ct)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "CTBH_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaDBH", ct.MaDBH));
            cmd.Parameters.Add(new SqlParameter("@MaSP", ct.MaSP));
            cmd.Parameters.Add(new SqlParameter("@SLB", ct.SLB));
            cmd.Parameters.Add(new SqlParameter("@DGB", ct.DGB));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int CTBH_Xoa(string MaDBH, string MaSP)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "CTBH_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaDBH", MaDBH));
            cmd.Parameters.Add(new SqlParameter("@MaSP", MaSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int SanPham_TonKho(string MaSP)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = @"
                SELECT
                    ISNULL((SELECT SUM(ct.SLM)
                            FROM CTMH ct
                            INNER JOIN DonMH dm ON ct.MaDMH = dm.MaDMH
                            WHERE ct.MaSP = @MaSP AND dm.NgayGiao IS NOT NULL), 0)
                  - ISNULL((SELECT SUM(ct.SLB)
                            FROM CTBH ct
                            WHERE ct.MaSP = @MaSP), 0)";
            cmd.Parameters.Add(new SqlParameter("@MaSP", MaSP));
            Database.OpenConnection();
            var kq = Convert.ToInt32(cmd.ExecuteScalar());
            Database.CloseConnection();
            return kq;
        }
        public List<CTBH> CTBH_DS_TheoDon(string MaDBH)
        {
            var dsCTBH = CTBHs.FromSqlRaw("EXEC CTBH_DS").ToList()
                .Where(ct => ct.MaDBH.Trim() == MaDBH.Trim())
                .OrderBy(ct => ct.MaSP)
                .ToList();

            foreach (var item in dsCTBH)
            {
                item.SanPham = SanPham_CT(item.MaSP);
            }

            return dsCTBH;
        }
        //Khách đặt hàng: tạo đơn và toàn bộ chi tiết trong một giao dịch
        //dsMua: danh sách (mã sản phẩm, số lượng). Trả về mã đơn mới
        public string DonBH_DatHang(short MaKH, byte MaNV, string DCGH,
            string MaXP, List<KeyValuePair<string, int>> dsMua)
        {
            var chiTiet = JsonSerializer.Serialize(
                dsMua.Select(x => new { MaSP = x.Key, SLB = x.Value }));

            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonBH_DatHang";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaKH", MaKH));
            cmd.Parameters.Add(new SqlParameter("@MaNV", MaNV));
            cmd.Parameters.Add(new SqlParameter("@DCGH", DCGH));
            cmd.Parameters.Add(new SqlParameter("@MaXP", MaXP));
            cmd.Parameters.Add(new SqlParameter("@ChiTiet", chiTiet));
            Database.OpenConnection();
            try
            {
                return Convert.ToString(cmd.ExecuteScalar())!.Trim();
            }
            finally
            {
                Database.CloseConnection();
            }
        }

        //17. Thống kê Dashboard
        public DashboardViewModel Dashboard_ThongKe()
        {
            var dashboard = new DashboardViewModel();

            using var cmd = Database.GetDbConnection().CreateCommand();

            cmd.CommandText = "Dashboard_ThongKe";
            cmd.CommandType = CommandType.StoredProcedure;

            Database.OpenConnection();

            try
            {
                using var reader = cmd.ExecuteReader();

                //Đọc bảng kết quả thứ nhất
                if (reader.Read())
                {
                    dashboard.SoSanPham = reader.GetInt32(0);
                    dashboard.SoKhachHang = reader.GetInt32(1);
                    dashboard.SoDonBH = reader.GetInt32(2);
                    dashboard.SoNhanVien = reader.GetInt32(3);
                    dashboard.SoDonDaGiao = reader.GetInt32(4);
                    dashboard.SoDonChuaGiao = reader.GetInt32(5);
                    dashboard.TongGiaTriDonBan = reader.GetDecimal(6);
                }

                //Chuyển sang bảng kết quả thứ hai
                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        var donBH = new DonBHGanDay
                        {
                            MaDBH = reader.GetString(0),
                            NgayDat = reader.GetDateTime(1),

                            NgayGiao = reader.IsDBNull(2)
                                ? null
                                : reader.GetDateTime(2),

                            HoTenKH = reader.GetString(3),
                            TongTien = reader.GetDecimal(4)
                        };

                        dashboard.DonBHGanDays.Add(donBH);
                    }
                }
            }
            finally
            {
                Database.CloseConnection();
            }

            return dashboard;
        }
    }
}
