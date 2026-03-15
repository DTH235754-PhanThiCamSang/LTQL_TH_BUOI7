using QuanLyBanHang.Forms;

namespace QuanLyBanHang
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
              Application.Run(new fmLoaiSanPham());
          //   Application.Run(new fmHangSanXuat());
            //  Application.Run(new fmKhachHang());
             //Application.Run(new fmNhanVien());

           //Application.Run(new fmSanPham());
           // Application.Run(new frmHoaDon());
            // Application.Run(new frmHoaDon_ChiTiet());
        }
    }
}