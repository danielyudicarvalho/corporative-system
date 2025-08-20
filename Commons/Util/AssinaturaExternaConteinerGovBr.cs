using System;
namespace Commons.Util
{
    using iTextSharp.text.pdf;
    using iTextSharp.text.pdf.security;
    using System.IO;

    public class AssinaturaExternaConteinerGovBr : IExternalSignatureContainer
    {
        private byte[] signatureContent;

        public AssinaturaExternaConteinerGovBr(byte[] signatureContent)
        {
            this.signatureContent = signatureContent;
        }

        public byte[] Sign(Stream data)
        {
            return signatureContent;
        }

        public void ModifySigningDictionary(PdfDictionary signDic)
        {

        }
    }
}