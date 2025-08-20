using Application.ViewModel.Base;
using Domain.Logic.Entities.Fiscalizacao.Comunicado;

namespace Application.ViewModel.Fiscalizacao.Comunicado
{
    public class VisualizarComunicadoFiscalizacaoViewModel : BaseViewModel
    {
        public ComunicadoFiscalizacao Comunicado { get; set; }
        public string NumeroPassadoPeloLink { get; set; }
    }
}