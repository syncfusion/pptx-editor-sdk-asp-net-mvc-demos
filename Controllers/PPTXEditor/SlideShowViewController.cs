using System.Web.Mvc;

namespace EJ2MVCSampleBrowser.Controllers.PPTXEditor
{
    public partial class PPTXEditorController : Controller
    {
        public ActionResult SlideShowView()
        {
            this.PPTXEditorViewResultHelper();
            return View();
        }
    }
}
