using System.Collections.Generic;
using Application.Interfaces.Architecture;
using Application.ViewModel.Fiscalizacao.Endereco;
using Application.ViewModel.Fiscalizacao.FichaVisita;
using Domain.Logic.Entities.Fiscalizacao;

namespace Application.Interfaces.Modules.Fiscalizacao.Endereco
{
    public interface IEnderecoFiscalizacaoApplication : IBaseApplication<EnderecoFiscalizacao>
    {
        IEnumerable<VisualizarEnderecoFiscalizacaoViewModel> ObterEndereObraServicoFichaVisitaParaAtualizarCoordenadaDoGoogleMaps();
        void AtualizarCoordenadaMaps(int enderecoFiscalizacaoID, decimal latitude, decimal longitude);
        void AtualizarEnderecoNaoEncontradoNoGoogleMaps(int enderecoFiscalizacaoID);
        void AtualizarEndereco(EnderecoFiscalizacaoViewModel viewModel);
        EnderecoFiscalizacaoViewModel ObterPorID (int enderecoFiscalizacaoID);
        VisualizarEnderecoFiscalizacaoViewModel ObterParaVisualizarPorID(int enderecoFiscalizacaoID);

    }
}


