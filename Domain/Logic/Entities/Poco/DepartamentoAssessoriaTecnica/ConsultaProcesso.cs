namespace Domain.Logic.Entities.Poco.DepartamentoAssessoriaTecnica
{
    using ConstantTypes;
    using ConstantTypes.Administracao;

    public class ConsultaProcesso
    {
        public string CpfCnpj { get; set; }
        public string NomeSolicitante { get; set; }
        public string NumeroProtocoloProcesso { get; set; }
        public int? ServicoID { get; set; }
        public EAreaInstancia? CamaraID { get; set; }
        public EAreaInstancia? CamaraIDAtual { get; set; }
        public EBoleano? EhSecai { get; set; }
        public bool ComRegistroAtestado { get; set; }

        // quem interagiu
        public int? PessoaIDUltimoRelato { get; set; }
        public int? PessoaIDNoHistorico { get; set; }

        // situacao relato
        public ESituacaoHistoricoRelatoConsulta? SituacaoHistoricoRelatoValorIDUltimoRelato { get; set; }
        public ESituacaoHistoricoRelatoConsulta? SituacaoHistoricoRelatoValorIDNoHistorico { get; set; }
        public ESituacaoProcessoConsulta? SituacaoValorID { get; set; }
    }
}
