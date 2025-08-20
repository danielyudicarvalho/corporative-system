namespace Application.ViewModel.Processo.AutoInfracao.Manutencao
{
    using Administrativo;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Visualizar;

    public class ResultadoConsultaProcessoAutoInfracaoViewModel
    {
        public int ProcessoAutoInfracaoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public DateTime? DataRecebimentoProcesso { get; set; }
        public DateTime DataAutuacao { get; set; }
        public ESituacaoPostagem SituacaoPostagemValorID { get; set; }
        public ESituacaoProcessoAutoInfracao SituacaoValorID { get; set; }
        public ESituacaoProcessoAdministrativo SituacaoProcessoAdmValorID { get; set; }
        public string MotivoProcessoAdm { get; set; }
        public EFiltroAcaoProcessoAutoInfracao NovaAcao { get; set; }
        public ETipoProcessoAutoInfracao TipoProcessoValorID { get; set; }
        public string IrregularidadeFiscalizadaNome { get; set; }
        public string NivelInstanciaDescricao { get; set; }
        public string SiglaArea { get; set; }
        public int? AutoInfracaoID { get; set; }
        public string NumeroAutoInfracao { get; set; }
        public int? FichaVisitaID { get; set; }
        public bool BloquearEmissaoDeCertidao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string AnalistaRelatorDiligenciaImpedimento { get; set; }
        public ETipoDiligenciaImpedimentoProcessoAutoInfracao? TipoDiligenciaImpedimentoValorID { get; set; }
        public IEnumerable<ProcessoAdmInteressadoViewModel> Interessados { get; set; } = new List<ProcessoAdmInteressadoViewModel>();
        public List<VisualizarProcessoAIJulgamentoViewModel> JulgamentosAtivos { get; set; } = new List<VisualizarProcessoAIJulgamentoViewModel>();

        public VisualizarProcessoAIJulgamentoViewModel JulgamentoFiltro(ConsultaProcessoAutoInfracaoViewModel model) => JulgamentosAtivos.LastOrDefault(x => x.RelatorPessoaID == model.UsuarioLogado.PessoaID
            && (!model.NivelInstancia.HasValue || x.NivelInstanciaValorID == model.NivelInstancia) && (!model.ProcessoInstanciaID.HasValue || x.ProcessoAIInstanciaJulgadoraID == model.ProcessoInstanciaID));
    }
}