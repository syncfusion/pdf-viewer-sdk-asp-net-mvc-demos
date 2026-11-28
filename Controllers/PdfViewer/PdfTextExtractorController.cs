using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Http;

namespace EJ2MVCSampleBrowser.Controllers.PdfViewer
{
    public partial class PdfViewerController : Controller
    {
        // GET: PdfTextExtractor
        public ActionResult PdfTextExtractor()
        {
            return View();
        }
    }
}