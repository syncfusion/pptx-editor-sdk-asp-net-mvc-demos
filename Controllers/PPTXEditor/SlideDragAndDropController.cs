using System.Web.Mvc;

namespace EJ2MVCSampleBrowser.Controllers.PPTXEditor
{
    public partial class PPTXEditorController : Controller
    {
        public ActionResult SlideDragAndDrop()
        {
            this.PPTXEditorViewResultHelper();
            return View();
        }
    }
}
