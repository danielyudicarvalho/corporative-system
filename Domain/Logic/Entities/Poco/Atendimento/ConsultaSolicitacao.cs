namespace Domain.Logic.Entities.Poco.Atendimento
{
    using ConstantTypes;
    using System;

    public class ConsultaSolicitacao
    {
        public int? PessoaID;
        public string Cpf { get; set; }
        public string Cnpj { get; set; }
        public string NomePessoaJuridica { get; set; }
        public string NomePessoaFisica { get; set; }
        public string NomeResponsavel { get; set; }
        public string NumeroRegistro { get; set; }
        public int? ServicoID { get; set; }
        public string NumeroProtocolo { get; set; }
        public ESituacaoPesquisaSolicitacaoPF? SituacaoValorID { get; set; }
        public DateTime? DataInicial { get; set; }
        public DateTime? DataFinal { get; set; }

        public bool ComRegistroAtestado { get; set; }

        public string NumeroArt { get; set; }

    }
}
