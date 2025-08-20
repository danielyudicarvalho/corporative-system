namespace MVC.Architecture
{
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.Entities.Poco;
    using iText.Forms;
    using iText.Kernel.Pdf;
    using iText.Signatures;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    public class PDFAssinadoDigitalmente
    {
        public List<Firma> Firmas { get; set; } = new List<Firma>();

        public bool ValidarDocumentoAssinadoDigitalmente(byte[] arquivo)
        {
            try
            {
                var reader = new PdfReader(new MemoryStream(arquivo));
                var doc = new PdfDocument(reader);
                PdfAcroForm.GetAcroForm(doc, false);
                var signUtil = new SignatureUtil(doc);
                var assinaturas = signUtil.GetSignatureNames();

                if (assinaturas == null || !assinaturas.Any() || assinaturas.Any(assinatura => !ValidarAssinatura(signUtil, assinatura))) return false;

                return true;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }

        private bool ValidarAssinatura(SignatureUtil signUtil, string assinatura)
        {
            //Verifica se é a ultima revisão do documento
            if (signUtil.GetRevision(assinatura) != signUtil.GetTotalRevisions()) return false;

            // Verifica se a assinatura está no documento por completo
            if (!signUtil.SignatureCoversWholeDocument(assinatura)) return false;

            var firma = signUtil.ReadSignatureData(assinatura);
            if (!firma.VerifySignatureIntegrityAndAuthenticity()) return false;            

            if (!firma.GetSigningCertificate().GetSubjectDN().ToString().Split('=').Any(x => x.SoNumeros().ValidarCPF())) return false;

            var parametros = firma.GetSigningCertificate().GetSubjectDN().ToString().Split('=').First(x => x.SoNumeros().ValidarCPF()).Split(':');
            Firmas.Add(new Firma { Nome = parametros[0], Cpf = parametros[1] });

            return true;
        }
    }
}