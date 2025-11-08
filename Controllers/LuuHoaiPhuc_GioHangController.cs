using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LuuHoaiPhuc.SachOnline.Helpers;
using LuuHoaiPhuc.SachOnline.Models;

namespace LuuHoaiPhuc.SachOnline.Controllers
{
    public class LuuHoaiPhuc_GioHangController : Controller
    {
        private SachOnlineEntities1 luu_db = new SachOnlineEntities1();
        // GET: LuuHoaiPhuc_GioHang
        public List<GioHang> LayGioHang()
        {
            List<GioHang> lstGioHang = Session["GioHang"] as List<GioHang>;
            if (lstGioHang == null)
            {
                lstGioHang = new List<GioHang>();
                Session["GioHang"] = lstGioHang;
            }
            return lstGioHang;
        }

        public ActionResult ThemGioHang(int ms, string url)
        {
            List<GioHang> lstGioHang = LayGioHang();
            GioHang sp = lstGioHang.Find(n => n.iMaSach == ms);

            if (sp == null)
            {
                sp = new GioHang(ms);
                lstGioHang.Add(sp);
            }
            else
            {
                sp.iSoLuong++;
            }
            return Redirect(url);
        }

        private int TongSoLuong()
        {
            int iTongSoLuong = 0;
            List<GioHang> lstGioHang = Session["GioHang"] as List<GioHang>;
            if (lstGioHang != null)
            {
                iTongSoLuong = lstGioHang.Sum(n => n.iSoLuong);
            }
            return iTongSoLuong;
        }

        private double TongTien()
        {
            double dTongTien = 0;
            List<GioHang> lstGioHang = Session["GioHang"] as List<GioHang>;
            if (lstGioHang != null)
            {
                dTongTien = lstGioHang.Sum(n => n.dThanhTien);
            }
            return dTongTien;
        }

        public ActionResult GioHang()
        {
            List<GioHang> lstGioHang = LayGioHang();
            if (lstGioHang.Count == 0)
            {
                return RedirectToAction("Index", "SachOnline");
            }
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTien = TongTien();
            return View(lstGioHang);
        }

        public ActionResult GioHangPartial()
        {
            ViewBag.TongSoLuong = TongSoLuong();
            return PartialView();
        }

        public ActionResult XoaSPKhoiGio(int ms)
        {
            List<GioHang> lstGioHang = LayGioHang();
            GioHang sp = lstGioHang.SingleOrDefault(n => n.iMaSach == ms);
            if (sp != null)
            {
                lstGioHang.RemoveAll(n => n.iMaSach == ms);
                return RedirectToAction("GioHang");
            }
            if (lstGioHang.Count == 0)
            {
                return RedirectToAction("Index", "SachOnline");
            }
            return RedirectToAction("GioHang");
        }

        public ActionResult XoaGioHang()
        {
            List<GioHang> lstGioHang = LayGioHang();
            lstGioHang.Clear();
            return RedirectToAction("Index", "SachOnline");
        }

        public ActionResult CapNhatGioHang(int ms, FormCollection f)
        {
            List<GioHang> lstGioHang = LayGioHang();
            GioHang sp = lstGioHang.SingleOrDefault(n => n.iMaSach == ms);
            if (sp != null)
            {
                sp.iSoLuong = int.Parse(f["txtSoLuong"].ToString());
            }
            return RedirectToAction("GioHang");
        }

        [HttpGet]
        public ActionResult DatHang()
        {
            if (Session["TaiKhoan"] == null || Session["TaiKhoan"].ToString() == "")
            {
                return RedirectToAction("DangNhap", "User");
            }
            if (Session["GioHang"] == null)
            {
                return RedirectToAction("Index", "SachOnline");
            }
            List<GioHang> lstGioHang = LayGioHang();
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTien = TongTien();
            return View(lstGioHang);
        }

        [HttpPost]
        public ActionResult DatHang(FormCollection f)
        {
            DONDATHANG ddh = new DONDATHANG();
            KHACHHANG kh = (KHACHHANG)Session["TaiKhoan"];
            List<GioHang> lstGioHang = LayGioHang();

            var sNgayGiao = f["NgayGiao"];

            if (string.IsNullOrEmpty(sNgayGiao))
            {
                ViewBag.ErrorGiaoHang = "Vui lòng chọn ngày giao hàng.";
                ViewBag.TongSoLuong = TongSoLuong();
                ViewBag.TongTien = TongTien();
                return View(lstGioHang);
            }

            DateTime dNgayGiao;
            if (!DateTime.TryParseExact(sNgayGiao, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out dNgayGiao))
            {
                ViewBag.ErrorGiaoHang = "Định dạng ngày giao hàng không hợp lệ.";
                ViewBag.TongSoLuong = TongSoLuong();
                ViewBag.TongTien = TongTien();
                return View(lstGioHang);
            }

            if (dNgayGiao.Date <= DateTime.Now.Date)
            {
                ViewBag.ErrorGiaoHang = "Ngày giao hàng phải sau ngày đặt hàng.";
                ViewBag.TongSoLuong = TongSoLuong();
                ViewBag.TongTien = TongTien();
                return View(lstGioHang);
            }

            ddh.MaKH = kh.MaKH;
            ddh.NgayDat = DateTime.Now;
            ddh.NgayGiao = dNgayGiao;
            ddh.DaThanhToan = false;
            ddh.TinhTrangGiaoHang = 1;

            luu_db.DONDATHANGs.Add(ddh);
            luu_db.SaveChanges();

            foreach (var item in lstGioHang)
            {
                CHITIETDATHANG ctdh = new CHITIETDATHANG();
                ctdh.MaDonHang = ddh.MaDonHang;
                ctdh.MaSach = item.iMaSach;
                ctdh.SoLuong = item.iSoLuong;
                ctdh.DonGia = (decimal)item.dDonGia;
                luu_db.CHITIETDATHANGs.Add(ctdh);
            }

            luu_db.SaveChanges();

            // Gửi email
            try
            {
                System.Text.StringBuilder contentBuilder = new System.Text.StringBuilder();
                contentBuilder.Append("<h3>Xin chào " + kh.HoTen + ",</h3>");
                contentBuilder.Append("<p>Cảm ơn bạn đã đặt hàng tại Sách Online. Đơn hàng của bạn đã được ghi nhận.</p>");
                contentBuilder.Append("<h4>Chi tiết đơn hàng:</h4>");
                contentBuilder.Append("<table border='1' cellpadding='5' cellspacing='0'>");
                contentBuilder.Append("<tr><th>Tên sách</th><th>Số lượng</th><th>Đơn giá</th><th>Thành tiền</th></tr>");
                foreach (var item in lstGioHang)
                {
                    contentBuilder.Append("<tr>");
                    contentBuilder.Append("<td>" + item.sTenSach + "</td>");
                    contentBuilder.Append("<td>" + item.iSoLuong + "</td>");
                    contentBuilder.Append("<td>" + string.Format("{0:N0}", item.dDonGia) + " VNĐ</td>");
                    contentBuilder.Append("<td>" + string.Format("{0:N0}", item.dThanhTien) + " VNĐ</td>");
                    contentBuilder.Append("</tr>");
                }
                contentBuilder.Append("<tr><td colspan='3' style='text-align:right; font-weight:bold;'>Tổng cộng:</td><td style='font-weight:bold; color:red;'>" + string.Format("{0:N0}", TongTien()) + " VNĐ</td></tr>");
                contentBuilder.Append("</table>");
                contentBuilder.Append("<p>Đơn hàng sẽ được giao đến bạn vào ngày: <b>" + dNgayGiao.ToString("dd/MM/yyyy") + "</b></p>");
                contentBuilder.Append("<p>Xin cảm ơn!</p>");

                new MailHelper().SendMail(kh.Email, "Xác nhận đơn hàng #" + ddh.MaDonHang, contentBuilder.ToString());
            }
            catch (System.Exception)
            {            }

            Session["GioHang"] = null;

            return RedirectToAction("XacNhanDonHang", "LuuHoaiPhuc_GioHang");
        }
        public ActionResult XacNhanDonHang()
        {
            return View();
        }
    }
}