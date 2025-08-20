namespace Domain.Logic.Entities.Fiscalizacao.Auto
{
    using ConstantTypes;
    using ConstantTypes.Fiscalizacao;
    using System;

    public class ConsultaAutoInfracao
    {
        public string NumeroProtocolo { get; set; }
        public int? AutoInfracaoID { get; set; }
        public int? FiscalPessoaID { get; set; }
        public int? TipoLocalMotivoFiscalizacaoID { get; set; }
        public string NomeAutuado { get; set; }
        public string CpfCnpj { get; set; }
        public string Email { get; set; }
        public ESituacaoAutoInfracao? SituacaoValorID { get; set; }
        public ESituacaoPostagem? SituacaoPostagemValorID { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public EFiltroAutoInfracaoAcao? FiltroAutoInfracaoAcao { get; set; }
        public int? MotivoFiscalizacaoID { get; set; }
        public DateTime? DataInicioAtualizacao { get; set; }
        public DateTime? DataFinalAtualizacao { get; set; }
        public int? FichaVisitaID { get; set; }
        public EModalidadeCurso? ModalidadeValorID { get; set; }
        public int? IrregularidadeFiscalizadaID { get; set; }
    }
}