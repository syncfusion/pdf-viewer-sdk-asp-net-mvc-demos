using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.Owin.Security;
namespace EJ2MVCSampleBrowser.Models
{
    public class VisibleDigitalSignatureModel
    {   
        public string ID { get; set; }
        public string Text { get; set; }
        public List<VisibleDigitalSignatureModel> ExistingFieldsList()
        {
            List<VisibleDigitalSignatureModel> existingFields = new List<VisibleDigitalSignatureModel>();
            existingFields.Add(new VisibleDigitalSignatureModel { ID = "Signature Field 1", Text = "Signature Field 1" });
            return existingFields;
        }
        public List<VisibleDigitalSignatureModel> DisplayModesList()
        {
            List<VisibleDigitalSignatureModel> displayModes = new List<VisibleDigitalSignatureModel>();
            displayModes.Add(new VisibleDigitalSignatureModel { ID = "Image only", Text = "Image only" });
            displayModes.Add(new VisibleDigitalSignatureModel { ID = "With signer details", Text = "With signer details" });
            displayModes.Add(new VisibleDigitalSignatureModel { ID = "Signer details only", Text = "Signer details only" });
            return displayModes;
        }
        public List<VisibleDigitalSignatureModel> SignatureTypesList()
        {
            List<VisibleDigitalSignatureModel> signatureTypes = new List<VisibleDigitalSignatureModel>();
            signatureTypes.Add(new VisibleDigitalSignatureModel { ID = "CAdES", Text = "CAdES" });
            signatureTypes.Add(new VisibleDigitalSignatureModel { ID = "CMS", Text = "CMS" });
            return signatureTypes;
        }
        public List<VisibleDigitalSignatureModel> DigestAlgorithmsList()
        {
            List<VisibleDigitalSignatureModel> digestAlgorithms = new List<VisibleDigitalSignatureModel>();
            digestAlgorithms.Add(new VisibleDigitalSignatureModel { ID = "SHA1", Text = "SHA1" });
            digestAlgorithms.Add(new VisibleDigitalSignatureModel { ID = "SHA256", Text = "SHA256" });
            digestAlgorithms.Add(new VisibleDigitalSignatureModel { ID = "SHA384", Text = "SHA384" });
            digestAlgorithms.Add(new VisibleDigitalSignatureModel { ID = "SHA512", Text = "SHA512" });
            digestAlgorithms.Add(new VisibleDigitalSignatureModel { ID = "RIPEMD160", Text = "RIPEMD160" });
            return digestAlgorithms;
        }
    }
}