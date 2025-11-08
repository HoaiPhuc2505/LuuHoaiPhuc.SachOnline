using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(LuuHoaiPhuc.SachOnline.Startup))]
namespace LuuHoaiPhuc.SachOnline
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
