using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LuuHoaiPhuc.SachOnline.Models;
using PagedList;
using PagedList.Mvc;
using System.IO;

namespace LuuHoaiPhuc.SachOnline.Areas.LHP_Admin.Controllers
{
    public class SachController : Controller
    {
        private SachOnlineEntities1 db = new SachOnlineEntities1();

        // GET: LHP_Admin/Sach
        public ActionResult Index(int? page)
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Login", "Home", new { area = "LHP_Admin" });
            }

            int iPageNum = (page ?? 1);
            int iPageSize = 7;

            return View(db.SACHes.ToList().OrderBy(n => n.MaSach).ToPagedList(iPageNum, iPageSize));
        }

        public ActionResult Create()
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Login", "Home", new { area = "LHP_Admin" });
            }

            ViewBag.MaCD = new SelectList(db.CHUDEs.ToList().OrderBy(n => n.TenChuDe), "MaCD", "TenChuDe");
            ViewBag.MaNXB = new SelectList(db.NHAXUATBANs.ToList().OrderBy(n => n.TenNXB), "MaNXB", "TenNXB");
            return View();
        }

        [HttpPost]
        [ValidateInput(false)] 
        public ActionResult Create(SACH sach, HttpPostedFileBase fFileUpload)
        {
            ViewBag.MaCD = new SelectList(db.CHUDEs.ToList().OrderBy(n => n.TenChuDe), "MaCD", "TenChuDe");
            ViewBag.MaNXB = new SelectList(db.NHAXUATBANs.ToList().OrderBy(n => n.TenNXB), "MaNXB", "TenNXB");

            if (fFileUpload == null)
            {
                ViewBag.ThongBao = "Hãy chọn ảnh bìa.";
                return View(sach);
            }
            else
            {
                if (ModelState.IsValid)
                {
                    var sFileName = Path.GetFileName(fFileUpload.FileName);

                    var path = Path.Combine(Server.MapPath("~/Images"), sFileName);

                    if (System.IO.File.Exists(path))
                    {
                        ViewBag.ThongBao = "Hình ảnh đã tồn tại";
                    }
                    else
                    {
                        fFileUpload.SaveAs(path);
                    }

                    sach.AnhBia = sFileName;

                    sach.NgayCapNhat = DateTime.Now;

                    db.SACHes.Add(sach);
                    db.SaveChanges();

                    return RedirectToAction("Index");
                }
            }

            return View(sach);
        }
        public ActionResult Details(int id)
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Login", "Home", new { area = "LHP_Admin" });
            }

            var sach = db.SACHes.SingleOrDefault(n => n.MaSach == id);
            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            return View(sach);
        }

        public ActionResult Edit(int id)
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Login", "Home", new { area = "LHP_Admin" });
            }

            var sach = db.SACHes.SingleOrDefault(n => n.MaSach == id);
            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }

            ViewBag.MaCD = new SelectList(db.CHUDEs.ToList().OrderBy(n => n.TenChuDe), "MaCD", "TenChuDe", sach.MaCD);
            ViewBag.MaNXB = new SelectList(db.NHAXUATBANs.ToList().OrderBy(n => n.TenNXB), "MaNXB", "TenNXB", sach.MaNXB);

            return View(sach);
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Edit(SACH sach, HttpPostedFileBase fFileUpload)
        {
            ViewBag.MaCD = new SelectList(db.CHUDEs.ToList().OrderBy(n => n.TenChuDe), "MaCD", "TenChuDe", sach.MaCD);
            ViewBag.MaNXB = new SelectList(db.NHAXUATBANs.ToList().OrderBy(n => n.TenNXB), "MaNXB", "TenNXB", sach.MaNXB);

            if (ModelState.IsValid)
            {
                if (fFileUpload != null)
                {
                    var sFileName = Path.GetFileName(fFileUpload.FileName);
                    var path = Path.Combine(Server.MapPath("~/Images"), sFileName);

                    if (!System.IO.File.Exists(path))
                    {
                        fFileUpload.SaveAs(path);
                    }
                    sach.AnhBia = sFileName; 
                }


                sach.NgayCapNhat = DateTime.Now;
                db.Entry(sach).State = System.Data.Entity.EntityState.Modified;

                if (fFileUpload == null)
                {
                    db.Entry(sach).Property(s => s.AnhBia).IsModified = false;
                }

                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(sach);
        }

        // GET: LHP_Admin/Sach/Delete/5
        public ActionResult Delete(int id)
        {
            var sach = db.SACHes.SingleOrDefault(n => n.MaSach == id);
            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            return View(sach);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var sach = db.SACHes.SingleOrDefault(n => n.MaSach == id);
            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }

            var vietsach = db.VIETSACHes.Where(vs => vs.MaSach == id);
            if (vietsach.Any())
            {
                db.VIETSACHes.RemoveRange(vietsach);
            }

            var chiTietDH = db.CHITIETDATHANGs.Where(ct => ct.MaSach == id);
            if (chiTietDH.Any())
            {
                db.CHITIETDATHANGs.RemoveRange(chiTietDH);
            }

            // var path = Path.Combine(Server.MapPath("~/Images"), sach.AnhBia);
            // if (System.IO.File.Exists(path))
            // {
            //     System.IO.File.Delete(path);
            // }

            db.SACHes.Remove(sach);

            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}