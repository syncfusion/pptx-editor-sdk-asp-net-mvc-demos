using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EJ2MVCSampleBrowser.Controllers.PPTXEditor
{
    public partial class PPTXEditorController : Controller
    {
        public ActionResult Default()
        {
            this.PPTXEditorViewResultHelper();
            return View();
        }

        public PartialViewResult PPTXEditorViewResultHelper()
        {
            return PartialView();
        }
    }
}
