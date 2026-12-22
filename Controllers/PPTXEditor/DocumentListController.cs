using System.Web.Mvc;

namespace EJ2MVCSampleBrowser.Controllers.PPTXEditor
{
    public partial class PPTXEditorController : Controller
    {
        public ActionResult DocumentList()
        {
            this.PPTXEditorViewResultHelper();
            return View();
        }
    }
}
