using System.Linq;
using System.Web.Mvc;
using LuuHoaiPhuc.SachOnline.Models;

namespace LuuHoaiPhuc.SachOnline.Areas.LHP_Admin.Controllers
{
    public class ChuDeController : Controller
    {
        SachOnlineEntities1 db = new SachOnlineEntities1();

        // GET: LHP_Admin/ChuDe
        public ActionResult Index()
        {
            var listChuDe = db.CHUDEs.ToList();
            return View(listChuDe);
        }
    }
}
