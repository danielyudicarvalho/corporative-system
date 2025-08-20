using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Text;
using Commons.Log;
using Domain.Logic.Entities.Poco.Autenticacao;
using iText.Signatures;

namespace MVC.Architecture
{
    public class GovBrAssinaturaContainer : IExternalSignatureContainer
    {
        private byte[] assinatura;
        private CertificadoGovBr certificado;

        public GovBrAssinaturaContainer(CertificadoGovBr certificado)
        {
            this.certificado = certificado;
        }

        public void ModifySigningDictionary(iText.Kernel.Pdf.PdfDictionary signDic)
        {
            // Configura o tipo de assinatura (adicionar / configurar o campo de assinatura)
            signDic.Put(iText.Kernel.Pdf.PdfName.Filter, iText.Kernel.Pdf.PdfName.Adobe_PPKLite);
            signDic.Put(iText.Kernel.Pdf.PdfName.SubFilter, iText.Kernel.Pdf.PdfName.Adbe_pkcs7_detached);
        }

        public byte[] Sign(Stream data)
        {
            var sha256 = SHA256.Create();
            sha256.ComputeHash(data);
            string hashBase64 = Convert.ToBase64String(sha256.Hash);
            try
            {
                var httpClientHandler = new HttpClientHandler { SslProtocols = SslProtocols.Tls12 };
                using (var client = new HttpClient(httpClientHandler))
                {
                    HttpRequestMessage request = new HttpRequestMessage();
                    string assinaturaUri = $"{Configuracao.ServidorCertificadoGovBr}/externo/v2/assinarPKCS7";

                    request.RequestUri = new Uri(assinaturaUri);
                    request.Method = HttpMethod.Post;
                    request.Headers.Add("Authorization", $"Bearer {certificado.AcessToken}");

                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    string body = $"{{\"hashBase64\":\"{hashBase64}\"}}";

                    request.Content = new StringContent(body, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = client.SendAsync(request).Result;

                    if (response.IsSuccessStatusCode) assinatura = response.Content.ReadAsByteArrayAsync().Result;
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
            }
            return assinatura;
        }
    }
}
