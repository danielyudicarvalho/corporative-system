using System;
using Domain.Logic.ConstantTypes.Atendimento;

namespace Application.ViewModel.Art.Visualizar
{
    public class VisualizarVinculoContratualViewModel
    {
        public int ContratanteArtID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? PrevisaoTermino { get; set; }
        public ETipoVinculo TipoVinculoValorID { get; set; }
        public string DesignacaoCargoFuncao { get; set; }
        public int? UnidadeAdministrativaID { get; set; }
        public int EnderecoArtID { get; set; }

        public UnidadeAdministrativaViewModel UnidadeAdministrativa { get; set; }
        //public VisualizarContratanteArtViewModel ContratanteArt { get; set; }
        public EnderecoArtViewModel EnderecoArt { get; set; }
    }
}
