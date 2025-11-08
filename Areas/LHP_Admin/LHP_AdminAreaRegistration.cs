using System.Web.Mvc;

namespace LuuHoaiPhuc.SachOnline.Areas.LHP_Admin
{
    public class LHP_AdminAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "LHP_Admin";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "LHP_Admin_default",
                "LHP_Admin/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}