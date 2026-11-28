using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EJ2MVCSampleBrowser.Models;
namespace EJ2MVCSampleBrowser.Controllers.PdfViewer
{
    public partial class PdfViewerController : Controller
    {
        public ActionResult VisibleDigitalSignature()
        {
            ViewBag.maxDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
            ViewBag.existingFields = new VisibleDigitalSignatureModel().ExistingFieldsList();
            ViewBag.displayModes = new VisibleDigitalSignatureModel().DisplayModesList();
            ViewBag.signatureTypes = new VisibleDigitalSignatureModel().SignatureTypesList();
            ViewBag.digestAlgorithms = new VisibleDigitalSignatureModel().DigestAlgorithmsList();
            return View();
        }
    }
}