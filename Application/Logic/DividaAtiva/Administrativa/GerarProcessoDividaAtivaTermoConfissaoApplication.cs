namespace Application.Logic.DividaAtiva.Administrativa
{
    using global::AutoMapper;
    using System.Collections.Generic;
    using Application.ViewModel.DividaAtiva.TermoConfissao.Manutencao;
    using Architecture;
    using Application.Interfaces.Modules.DividaAtiva.Administrativa;
    using Application.ViewModel.DividaAtiva.Administrativa.TermoConfissao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    public class GerarProcessoDividaAtivaTermoConfissaoApplication : BaseApplication<DividaAtiva>, IGerarProcessoDividaAtivaTermoConfissaoApplication
    {
        private readonly IGerarProcessoDividaAtivaTermoConfissaoService service;

        public GerarProcessoDividaAtivaTermoConfissaoApplication(IGerarProcessoDividaAtivaTermoConfissaoService service)
        {
            this.service = service;
        }
        public IList<ResultadoConsultaDividaAtivaTermoConfissaoViewModel> ObterTodosTermosDeConfissaoComSituacaoRescindidoNaFaseAdministrativa()
        {
            return Mapper.Map<IList<ResultadoConsultaDividaAtivaTermoConfissaoViewModel>>(
                service.ObterTodosTermosDeConfissaoComSituacaoRescindidoNaFaseAdministrativa());
        }

        public GerarProcessoDividaAtivaTermoConfissaoViewModel Gerar(int id, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Gerar(id, usuarioLogado);

            var  viewModel = new GerarProcessoDividaAtivaTermoConfissaoViewModel();
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            viewModel.DividaID = Entidade.DividaAtivaID;

            return viewModel;

        }

        public GerarProcessoDividaAtivaTermoConfissaoViewModel CalcularValorDevido(GerarProcessoDividaAtivaTermoConfissaoViewModel viewModel)
        {
            if (viewModel == null) return null;

            foreach (var parcela in viewModel.ParcelasEmAberto)
            {
                parcela.ValorCorrigido = service.ObterValorCorrigidoDaParcela(parcela.Valor, parcela.DataVencimento)
                    .ValorCorrigido;
            }

            return viewModel;
        }

        public GerarProcessoDividaAtivaTermoConfissaoViewModel ObterPorIDParaGerarDividaAtiva(int id, UsuarioLogado usuarioLogado)
        {
            var termo = service.ObterPorIDParaGerarProcessoDaDivida(id, usuarioLogado);

            var viewModel = Mapper.Map<GerarProcessoDividaAtivaTermoConfissaoViewModel>(termo);
            viewModel.EhValido = termo.EhValido;
            viewModel.AdicionarMensagens(termo.ObterMensagens());
            return viewModel;
        }
    }
}
