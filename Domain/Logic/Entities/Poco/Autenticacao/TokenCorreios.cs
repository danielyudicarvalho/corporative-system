namespace Domain.Logic.Entities.Poco.Autenticacao
{
    using System;
    public class TokenCorreios
    {
        public string emissao { get; set; }
        public string expiraEm { get; set; }
        public string zoneOffset { get; set; }
        public string token { get; set; }     

        public DateTime ObterDataExpirassao()
        {
            return DateTime.Parse(expiraEm);
        }

        public DateTime ObterDataEmissao()
        {
            return DateTime.Parse(emissao);
        }
    }
}
