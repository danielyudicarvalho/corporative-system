namespace Domain.Logic.Entities.Poco.Autenticacao
{
    public class CertificadoGovBr
    {
        public string Certificado { get; set; }

        public string AcessToken { get; set; }

        public bool EhValido { get; set; }

        public string Mensagem { get; set; }
    }
}