using System;
namespace Commons.Util
{
    using iTextSharp.text.pdf.security;
    public class AssinaturaExternaGovBr : IExternalSignature
    {
        private byte[] signature;
        public AssinaturaExternaGovBr(byte[] signature)
        {
            this.signature = signature;
        }
        public byte[] Sign(byte[] message)
        {
            return signature;
        }
        public String GetHashAlgorithm()
        {
            return "SHA-256";
        }
        public String GetEncryptionAlgorithm()
        {
            return "RSA";
        }
    }
}