using System.Linq;
using Domain.Logic.Entities.Autenticacao;

namespace Application.Logic.DividaAtiva.Interessado
{
    using Architecture;
    using Application.Interfaces.Modules.DividaAtiva.Interessado;
    using Application.ViewModel.DividaAtiva.Visualizar.Interessado;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Application.ViewModel.DividaAtiva.Administrativa.Manutencao;
    using Application.ViewModel.DividaAtiva.Executiva.Manutencao;
    using Application.ViewModel.DividaAtiva.TermoConfissao.Manutencao;
    using System.Collections.Generic;
    using global::AutoMapper;
    public class ConsultaDividaAtivaInsteressadoApplication : BaseApplication<DividaAtiva>, IConsultaDividaAtivaInsteressadoApplication
    {
        private readonly IDividaAtivaTermoConfissaoRepository termoConfissaoRepository;
        private readonly IDividaAtivaRepository repository;
        private readonly IDividaAtivaCobrancaExecucaoFiscalRepository dividaAtivaExecutivaRepository;
        private readonly IPessoaRepository pessoaRepository;

        public ConsultaDividaAtivaInsteressadoApplication(IDividaAtivaTermoConfissaoRepository termoConfissaoRepository, IDividaAtivaRepository repository, IDividaAtivaCobrancaExecucaoFiscalRepository dividaAtivaExecutivaRepository, IPessoaRepository pessoaRepository)
        {
            this.termoConfissaoRepository = termoConfissaoRepository;
            this.repository = repository;
            this.dividaAtivaExecutivaRepository = dividaAtivaExecutivaRepository;
            this.pessoaRepository = pessoaRepository;
        }

        public VisualizarDividaAtivaInteressadoViewModel ObterDividasEmAbertoPorPessoaID(int pessoaID, UsuarioLogado usuarioLogado)
        {
            var viewModel = Mapper.Map<VisualizarDividaAtivaInteressadoViewModel>(pessoaRepository.ObterPorID(pessoaID));
            if (viewModel == null)
            {
                viewModel = new VisualizarDividaAtivaInteressadoViewModel();
                viewModel.AdicionarQuebraDeRegra("Interressado não encontrado!");
            }
            viewModel.UsuarioLogado = usuarioLogado;
            if (!viewModel.EhValido) return viewModel;

            viewModel.Termos = Mapper.Map<List<ResultadoConsultaDividaAtivaTermoConfissaoViewModel>>(termoConfissaoRepository.ObterTermosComParcelasEmAbertoPorPessoaID(pessoaID));
            viewModel.DividasAdministrativas = Mapper.Map<List<VisualizarDividaAtivaAdmInteressadoViewModel>>(repository.ObterDividasAdmEmAbertoQueNaoEstaoParceladasPorPessoaID(pessoaID));
            viewModel.DividasExecutivas = Mapper.Map<List<VisualizarDividaAtivaExecutivaInteressadoViewModel>>(dividaAtivaExecutivaRepository.ObterDividasEmAbertoQueNaoEstaoParceladasPorPessoaID(pessoaID));
            
            return viewModel;
        }
    }
}
