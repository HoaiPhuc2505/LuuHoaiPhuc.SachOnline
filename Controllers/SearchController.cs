using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using PagedList;
using PagedList.Mvc;
using System.Linq.Dynamic;
using LuuHoaiPhuc.SachOnline.Models; 

namespace LuuHoaiPhuc.SachOnline.Controllers 
{
    public class SearchController : Controller
    {
        private SachOnlineEntities1 luu_db = new SachOnlineEntities1();

        public ActionResult Search(string strSearch)
        {
            ViewBag.Search = strSearch;

            if (!string.IsNullOrEmpty(strSearch))
            {
                var searchLower = strSearch.ToLower();

                var results = luu_db.SACHes.Where(s => s.TenSach.ToLower().Contains(searchLower) ||
                                                   s.CHUDE.TenChuDe.ToLower().Contains(searchLower) ||
                                                   s.NHAXUATBAN.TenNXB.ToLower().Contains(searchLower)).ToList();

                ViewBag.Count = results.Count();
                if (results.Count() == 0)
                {
                    ViewBag.Notice = "Không tìm thấy sản phẩm nào phù hợp.";
                }

                return View(results);
            }

            return View();
        }


        public ActionResult SearchTheoChuDe(string strSearch, int? id)
        {
            ViewBag.ChuDe = new SelectList(luu_db.CHUDEs.ToList().OrderBy(n => n.TenChuDe), "MaCD", "TenChuDe", id);
            var results = luu_db.SACHes.AsQueryable();
            if (id != null)
            {
                results = results.Where(s => s.MaCD == id);
            }
            if (!string.IsNullOrEmpty(strSearch))
            {
                results = results.Where(s => s.TenSach.Contains(strSearch) || s.NHAXUATBAN.TenNXB.Contains(strSearch));
            }
            ViewBag.Search = strSearch;
            if (results.Count() == 0)
            {
                ViewBag.Notice = "Không tìm thấy sản phẩm nào phù hợp.";
            }

            return View(results.ToList());
        }

        public ActionResult SearchPhanTrang(string strSearch, int? page)
        {
            ViewBag.Search = strSearch;
            int pageNumber = (page ?? 1);
            int pageSize = 6;

            var results = luu_db.SACHes.Where(s => s.TenSach.Contains(strSearch))
                                       .OrderBy(s => s.TenSach);

            return View(results.ToPagedList(pageNumber, pageSize));
        }

        public ActionResult SearchPhanTrangTuyChon(string strSearch, int? page, int? size)
        {
            List<SelectListItem> items = new List<SelectListItem>();
            items.Add(new SelectListItem { Text = "3", Value = "3" });
            items.Add(new SelectListItem { Text = "6", Value = "6" });
            items.Add(new SelectListItem { Text = "9", Value = "9" });
            items.Add(new SelectListItem { Text = "12", Value = "12" });

            foreach (var item in items)
            {
                if (item.Value == size.ToString())
                {
                    item.Selected = true;
                }
            }
            ViewBag.size = items; 

            int pageNumber = (page ?? 1);
            int pageSize = (size ?? 3); 
            ViewBag.currentSize = pageSize;
            ViewBag.Search = strSearch;

            var results = luu_db.SACHes.OrderBy(s => s.TenSach).AsQueryable();
            if (!string.IsNullOrEmpty(strSearch))
            {
                results = results.Where(s => s.TenSach.Contains(strSearch));
            }
            return View(results.ToPagedList(pageNumber, pageSize));
        }

        public ActionResult SearchPhanTrangSapXep(string strSearch, int? page, string sortProperty, string sortOrder)
        {
            ViewBag.Search = strSearch;
            ViewBag.SortProperty = sortProperty;
            ViewBag.SortOrder = sortOrder == "ascending" ? "descending" : "ascending";

            var results = luu_db.SACHes.AsQueryable();
            if (!string.IsNullOrEmpty(strSearch))
            {
                results = results.Where(s => s.TenSach.Contains(strSearch));
            }

            if (string.IsNullOrEmpty(sortProperty))
            {
                results = results.OrderBy(s => s.TenSach);
            }
            else
            {
                string sortExpression = sortProperty + " " + sortOrder;
                results = results.OrderBy(sortExpression);
            }

            int pageNumber = (page ?? 1);
            int pageSize = 6;

            return View(results.ToPagedList(pageNumber, pageSize));
        }
    }
}