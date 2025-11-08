using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LuuHoaiPhuc.SachOnline.Models;
using System.Net;
using System.Net.Mail;
using PagedList;
using PagedList.Mvc;
using System.Data.Entity;
namespace LuuHoaiPhuc.SachOnline.Controllers
{
    public class SachOnlineController : Controller
    {
        
        private SachOnlineEntities1 Luu_db = new SachOnlineEntities1();

        private List<SACH> LaySachMoi(int count)
        {
            return Luu_db.SACHes.OrderByDescending(a => a.NgayCapNhat).Take(count).ToList();
        }

        public ActionResult ChuDePartial()  
        {
            var listChuDe = Luu_db.CHUDEs.ToList();
            return PartialView(listChuDe);
        }
        // GET: SachOnline
        public ActionResult Index(int? page)
        {
            int pageNumber = (page ?? 1);
            int pageSize = 6; 
            var listSachMoi = Luu_db.SACHes
                                    .OrderByDescending(s => s.NgayCapNhat)
                                    .ToPagedList(pageNumber, pageSize);

            return View(listSachMoi);
        }

        public ActionResult NavPartial()
        {
            var lstMenu = Luu_db.MENUs.Include("MENU1")
                            .Where(m => m.ParentId == null)
                            .OrderBy(m => m.OrderNumber)
                            .ToList();

            return PartialView(lstMenu);
        }

        private ActionResult NewMethod(List<MENU> lstMenu)
        {
            return PartialView(lstMenu);
        }

        public ActionResult NhaXuatBanPartial()
        {
            var listNXB = Luu_db.NHAXUATBANs.ToList();
            return PartialView(listNXB);
        }

        public ActionResult SliderPartial()
        {
            return PartialView();
        }

        public ActionResult FooterPartial()
        {
            return PartialView();
        }
        private List<SACH> LaySachBanNhieu(int count)
        {
            return Luu_db.SACHes
                         .OrderByDescending(s => s.SoLuongBan)
                         .Take(count)
                         .ToList();
        }
        public ActionResult SachBanNhieuPartial()
        {
            var listSachBanNhieu = LaySachBanNhieu(6);
            return PartialView(listSachBanNhieu);
        }

        public ActionResult SachTheoChuDe(int id, int? page)
        {
            int pageNumber = (page ?? 1);
            int pageSize = 6;

            var tenChuDe = Luu_db.CHUDEs.SingleOrDefault(c => c.MaCD == id);
            if (tenChuDe == null)
            {
                Response.StatusCode = 404;
                return null;
            }

            ViewBag.TenCD = tenChuDe;

            var sach = Luu_db.SACHes
                             .Where(s => s.MaCD  == id)
                             .OrderBy(s => s.TenSach)
                             .ToPagedList(pageNumber, pageSize);

            return View(sach);
        }

        public ActionResult SachTheoNXB(int id, int? page)
        {
            int pageNumber = (page ?? 1);
            int pageSize = 6;

            var tenNXB = Luu_db.NHAXUATBANs.SingleOrDefault(n => n.MaNXB == id);
            if (tenNXB == null)
            {
                Response.StatusCode = 404;
                return null;
            }

            ViewBag.TenNXB = tenNXB;

            var sach = Luu_db.SACHes
                             .Where(s => s.MaNXB == id)
                             .OrderBy(s => s.TenSach)
                             .ToPagedList(pageNumber, pageSize);

            return View(sach);
        }

        public ActionResult ChiTietSach(int id )
        {
            var sach = Luu_db.SACHes.SingleOrDefault(s => s.MaSach == id);
            if (sach == null)
            {
                return HttpNotFound();
            }
            return View(sach);
        }

        public ActionResult LoginLogout()
        {
            return PartialView("LoginLogoutPartial");
        }
    }
}