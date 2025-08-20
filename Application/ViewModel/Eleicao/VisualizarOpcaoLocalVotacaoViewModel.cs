using Commons.Util;

namespace Application.ViewModel.Eleicao
{
    using System;
    using Domain.Logic.ConstantTypes;
    public class VisualizarOpcaoLocalVotacaoViewModel
    {
        public int OpcaoLocalVotacaoID { get; set; }
        public long ProtocoloID { get; set; }
        public string Protocolo { get; set; }
        public string NomeLocal { get; set; }
        public int LocalVotacaoID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public ESituacaoOpcaoLocalVotacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string CalendarioDescricao { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public ETipoCalendarioEleitoral TipoCalendarioEleitoralValorID { get; set; }

        public string ObterCalendarioFormatado()
        {
            return  $"{TipoCalendarioEleitoralValorID.Descricao()} - Período de {DataInicio.ToShortDateString()} a {DataFim.ToShortDateString()}.";
        }

    }
}
