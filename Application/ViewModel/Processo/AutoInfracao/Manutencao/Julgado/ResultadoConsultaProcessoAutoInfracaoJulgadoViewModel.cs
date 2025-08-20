namespace Application.ViewModel.Processo.AutoInfracao.Manutencao.Julgado
{
    using Administrativo;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System.Collections.Generic;

    public class ResultadoConsultaProcessoAutoInfracaoJulgadoViewModel
    {
        public int ProcessoAutoInfracaoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public ESituacaoProcessoAutoInfracao SituacaoValorID { get; set; }
        public ETipoProcessoAutoInfracao TipoProcessoValorID { get; set; }
        public string IrregularidadeFiscalizadaNome { get; set; }
        public string InfracaoPenalidade { get; set; }

        public List<ProcessoAdmInteressadoViewModel> Interessados { get; set; } = new List<ProcessoAdmInteressadoViewModel>();
        public List<ResultadoConsultaProcessoAutoInfracaoJulgadoJulgamentoViewModel> Julgamentos { get; set; } = new List<ResultadoConsultaProcessoAutoInfracaoJulgadoJulgamentoViewModel>();
    }
}