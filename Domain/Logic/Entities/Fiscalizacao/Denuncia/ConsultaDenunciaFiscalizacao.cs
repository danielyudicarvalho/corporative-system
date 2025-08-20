namespace Domain.Logic.Entities.Fiscalizacao.Denuncia
{
    using System;
    using ConstantTypes;

    public class ConsultaDenunciaFiscalizacao
    {
        public string NumeroProtocolo { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public int? FiscalPessoaID { get; set; }
        public string CPFDenunciante { get; set; }
        public string NomeDenunciante { get; set; }
        public int? MunicipioID { get; set; }
        public string Bairro { get; set; }
        public string Logradouro { get; set; }
        public ESituacaoDenuncia? SituacaoValorID { get; set; }
    }
}
