namespace Domain.Logic.Entities.Fiscalizacao.Poco
{
    using System;

    public class InformarDataEnvioPostagemPoco
    {
        public int ComunicadoFiscalizacaoID { get; set; }
        public DateTime? DataEnvioPostagem { get; set; }
        public bool InformarEnderecoDiferenteDoComunicado { get; set; }
        public EnderecoFiscalizacao EnderecoComunicado { get; set; }
    }
}
