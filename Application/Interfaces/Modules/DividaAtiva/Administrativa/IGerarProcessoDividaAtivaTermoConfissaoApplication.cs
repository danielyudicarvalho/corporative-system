namespace Application.Interfaces.Modules.DividaAtiva.Administrativa
{
    using System.Collections.Generic;
    using Application.ViewModel.DividaAtiva.TermoConfissao.Manutencao;
    using Architecture;
    using Application.ViewModel.DividaAtiva.Administrativa.TermoConfissao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    public interface IGerarProcessoDividaAtivaTermoConfissaoApplication : IBaseApplication<DividaAtiva>
    {
        IList<ResultadoConsultaDividaAtivaTermoConfissaoViewModel> ObterTodosTermosDeConfissaoComSituacaoRescindidoNaFaseAdministrativa();
        GerarProcessoDividaAtivaTermoConfissaoViewModel Gerar(int id, UsuarioLogado usuarioLogado);
        GerarProcessoDividaAtivaTermoConfissaoViewModel CalcularValorDevido(GerarProcessoDividaAtivaTermoConfissaoViewModel viewModel);
        GerarProcessoDividaAtivaTermoConfissaoViewModel ObterPorIDParaGerarDividaAtiva(int id, UsuarioLogado usuarioLogado);
    }
}
