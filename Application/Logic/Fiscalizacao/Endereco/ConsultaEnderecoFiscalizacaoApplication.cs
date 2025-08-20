using Application.Architecture;
using Application.Interfaces.Modules.Fiscalizacao.Endereco;
using Application.ViewModel.Fiscalizacao.Endereco;
using AutoMapper;
using Domain.Logic.Entities.Fiscalizacao;
using Domain.Logic.Entities.Poco.Fiscalizacao;
using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Endereco;
using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Endereco;

namespace Application.Logic.Fiscalizacao.Endereco
{
    public class ConsultaEnderecoFiscalizacaoApplication : BaseApplication<EnderecoFiscalizacao>, IConsultaEnderecoFiscalizacaoApplication
    {
        private readonly IEnderecoFiscalizacaoRepository repository;
        private readonly IConsultaEnderecoFiscalizacaoService service;

        public ConsultaEnderecoFiscalizacaoApplication(IEnderecoFiscalizacaoRepository repository, IConsultaEnderecoFiscalizacaoService service)
        {
            this.repository = repository;
            this.service = service;
        }

        public ConsultaEnderecoMapsViewModel ObterEnderecoObraServicoFichaVisitaParaApresentarNoMapa(ConsultaEnderecoMapsViewModel viewModel, string valorCaptchaSessao)
        {
            var consulta = Mapper.Map<ConsultaEnderecoMaps>(viewModel);
            consulta.ValorCaptchaSessao = valorCaptchaSessao;

            var consultaEndereco = service.ObterEnderecoObraServicoFichaVisitaParaApresentarNoMapa(consulta);

            viewModel = Mapper.Map<ConsultaEnderecoMapsViewModel>(consultaEndereco);
            viewModel.AdicionarMensagens(consultaEndereco.ObterMensagens());
            viewModel.EhValido = consultaEndereco.EhValido;

            return viewModel;
        }
    }
}
