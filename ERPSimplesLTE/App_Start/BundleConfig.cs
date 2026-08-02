using System.Web;
using System.Web.Optimization;

namespace ERPSimplesLTE
{
    public class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {

            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                  "~/Content/site.css"));

            // ADICIONE ESTA LINHA AQUI EMBAIXO:
            #if DEBUG
            BundleTable.EnableOptimizations = false;
            #endif
        }
    }   
}
