using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Web.Mvc;
using LuuHoaiPhuc.SachOnline.Models;
namespace LuuHoaiPhuc.SachOnline.Areas.LHP_Admin.Controllers
{
    
    public class NhaXuatBanController : Controller
    {
        SachOnlineEntities1 Phuc_db = new SachOnlineEntities1();
        // GET: LHP_Admin/NhaXuatBan
        public ActionResult Index()
        {
            var list = Phuc_db.NHAXUATBANs.ToList();
            return View(list);
        }

        public ActionResult Details(int id)
        {
            var nxb = Phuc_db.NHAXUATBANs.Find(id);
            if (nxb == null)
            {
                return HttpNotFound();
            }
            return View(nxb);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaNXB,TenNXB,DiaChi,DienThoai")]NHAXUATBAN nxb)
        {
            if (ModelState.IsValid)
            {
                Phuc_db.NHAXUATBANs.Add(nxb);
                Phuc_db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(nxb);
        }

        public ActionResult Edit (int id)
        {
            var nxb = Phuc_db.NHAXUATBANs.Find(id);
            if (nxb == null)
            {
                return HttpNotFound();
            }
            return View(nxb);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include ="MaNXB,TenNXB,DiaChi,DienThoai")] NHAXUATBAN nxb)
        {
            if (ModelState.IsValid)
            {
                Phuc_db.Entry(nxb).State = System.Data.Entity.EntityState.Modified;
                Phuc_db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(nxb);
        }

        public ActionResult Delete(int id)
        {
            var nxb = Phuc_db.NHAXUATBANs.Find(id);
            if (nxb == null)
            {
                return HttpNotFound();
            }
            return View(nxb);
        }

        // POST: LHP_Admin/NhaXuatBan/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var nxb = Phuc_db.NHAXUATBANs.Find(id);
            if (nxb == null)
            {
                return HttpNotFound();
            }

            Phuc_db.NHAXUATBANs.Remove(nxb);
            Phuc_db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}