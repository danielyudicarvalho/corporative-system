using System.Collections.Generic;
using Application.Architecture;
using Application.Interfaces.Modules.Fiscalizacao.Endereco;
using Application.ViewModel.Fiscalizacao.Endereco;
using Application.ViewModel.Fiscalizacao.FichaVisita;
using AutoMapper;
using Domain.Logic.Entities.Fiscalizacao;
using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Endereco;
using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Endereco;

namespace Application.Logic.Fiscalizacao.Endereco
{
    public class EnderecoFiscalizacaoApplication : BaseApplication<EnderecoFiscalizacao>, IEnderecoFiscalizacaoApplication
    {
        private readonly IEnderecoFiscalizacaoRepository repository;
        private readonly IEnderecoFiscalizacaoService enderecoFiscalizacaoService;
        public EnderecoFiscalizacaoApplication(IEnderecoFiscalizacaoRepository repository, IEnderecoFiscalizacaoService enderecoFiscalizacaoService)
        {
            this.repository = repository;
            this.enderecoFiscalizacaoService = enderecoFiscalizacaoService;
        }

        public IEnumerable<VisualizarEnderecoFiscalizacaoViewModel> ObterEndereObraServicoFichaVisitaParaAtualizarCoordenadaDoGoogleMaps()
        {
            var enderecos = repository.ObterEnderecoObraServicoFichaVisitaParaAtualizarCoordenadaGoogleMaps();

            return Mapper.Map<IEnumerable<VisualizarEnderecoFiscalizacaoViewModel>>(enderecos);
        }

        public void AtualizarCoordenadaMaps(int enderecoFiscalizacaoID, decimal latitude, decimal longitude)
        {
            Entidade = enderecoFiscalizacaoService.AtualizarCoordenadaMaps(enderecoFiscalizacaoID, latitude, longitude);
        }

        public void AtualizarEnderecoNaoEncontradoNoGoogleMaps(int enderecoFiscalizacaoID)
        {
            Entidade = enderecoFiscalizacaoService.AtualizarEnderecoNaoEncontradoNoGoogleMaps(enderecoFiscalizacaoID);
        }

        public void AtualizarEndereco(EnderecoFiscalizacaoViewModel viewModel)
        {
            Entidade = enderecoFiscalizacaoService.AtualizarEndereco(Mapper.Map<EnderecoFiscalizacao>(viewModel));
        }

        public EnderecoFiscalizacaoViewModel ObterPorID(int enderecoFiscalizacaoID)
        {
            return Mapper.Map<EnderecoFiscalizacaoViewModel>(repository.ObterPorID(enderecoFiscalizacaoID));
        }

        public VisualizarEnderecoFiscalizacaoViewModel ObterParaVisualizarPorID(int enderecoFiscalizacaoID)
        {
            return Mapper.Map<VisualizarEnderecoFiscalizacaoViewModel>(repository.ObterPorID(enderecoFiscalizacaoID));
        }
    }
}
