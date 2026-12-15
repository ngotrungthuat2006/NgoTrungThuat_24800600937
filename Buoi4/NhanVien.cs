namespace Buoi4
{
    public class NhanVien
    {
        public string MSNV { get; set; }
        public string TenNV { get; set; }
        public decimal LuongCB { get; set; }

        public NhanVien()
        {
            MSNV = "";
            TenNV = "";
            LuongCB = 0;
        }

        public NhanVien(string msnv, string tenNV, decimal luongCB)
        {
            MSNV = msnv;
            TenNV = tenNV;
            LuongCB = luongCB;
        }
    }
}
