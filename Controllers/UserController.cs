using System;
using System.Linq;
using System.Web.Mvc;
using LuuHoaiPhuc.SachOnline.Helpers;
using LuuHoaiPhuc.SachOnline.Models;
using System.Web;
using System.Web.Security;
using System.Data.Entity.Validation;
using System.Text;

namespace LuuHoaiPhuc.SachOnline.Controllers
{
    public class UserController : Controller
    {
        private SachOnlineEntities1 luu_db = new SachOnlineEntities1();

        [HttpGet]
        public ActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangNhap(FormCollection collection)
        {
            var sTenDN = collection["TenDN"];
            var sMatKhau = collection["MatKhau"];
            var fRemember = collection["RememberMe"];

            if (String.IsNullOrEmpty(sTenDN)) { ViewData["Err1"] = "Bạn chưa nhập tên đăng nhập"; }
            else if (String.IsNullOrEmpty(sMatKhau)) { ViewData["Err2"] = "Phải nhập mật khẩu"; }
            else
            {
                KHACHHANG kh = luu_db.KHACHHANGs.SingleOrDefault(n => n.TaiKhoan == sTenDN);
                if (kh != null)
                {
                    if (System.Web.Helpers.Crypto.VerifyHashedPassword(kh.MatKhau, sMatKhau))
                    {
                        Session["TaiKhoan"] = kh;

                        if (fRemember != null && fRemember.Contains("true"))
                        {
                            FormsAuthentication.SetAuthCookie(sTenDN, true);
                        }

                        return RedirectToAction("Index", "SachOnline");
                    }
                    else
                    {
                        ViewBag.ThongBao = "Tên đăng nhập hoặc mật khẩu không đúng";
                    }
                }
                else
                {
                    ViewBag.ThongBao = "Tên đăng nhập hoặc mật khẩu không đúng";
                }
            }
            return View();
        }

        public ActionResult DangXuat()
        {
            Session.Clear();
            FormsAuthentication.SignOut();
            return RedirectToAction("Index", "SachOnline");
        }

        [HttpGet]
        public ActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangKy(KHACHHANG kh)
        {
            if (ModelState.IsValid)
            {
                if (luu_db.KHACHHANGs.Any(x => x.TaiKhoan == kh.TaiKhoan))
                {
                    ModelState.AddModelError("TaiKhoan", "Tên đăng nhập đã tồn tại.");
                    return View(kh);
                }

                if (luu_db.KHACHHANGs.Any(x => x.Email == kh.Email))
                {
                    ModelState.AddModelError("Email", "Email đã được sử dụng");
                    return View(kh);
                }

                kh.MatKhau = System.Web.Helpers.Crypto.HashPassword(kh.MatKhau);
                luu_db.KHACHHANGs.Add(kh);

                luu_db.Configuration.ValidateOnSaveEnabled = false;

                try
                {
                    luu_db.SaveChanges(); 
                }
                catch (DbEntityValidationException ex)
                {
                    StringBuilder sb = new StringBuilder();
                    foreach (var validationErrors in ex.EntityValidationErrors)
                    {
                        foreach (var validationError in validationErrors.ValidationErrors)
                        {
                            sb.Append($"Lỗi: {validationError.PropertyName} - {validationError.ErrorMessage}; ");
                        }
                    }
                    System.Diagnostics.Debug.WriteLine(sb.ToString());
                    ModelState.AddModelError("", "Lỗi Validation: " + sb.ToString());
                    return View(kh);
                }
                finally
                {
                    luu_db.Configuration.ValidateOnSaveEnabled = true;
                }
                // ---------------------------------

                try
                {
                    string content = "<h3>Xin chào " + kh.HoTen + ",</h3>" + "<p>Chúc mừng bạn đã đăng ký tài khoản thành công tại Sách Online!</p>";
                    new MailHelper().SendMail(kh.Email, "Đăng ký tài khoản thành công", content);
                }
                catch (Exception) { }

                return RedirectToAction("DangNhap");
            }

            return View(kh);
        }
    }
}