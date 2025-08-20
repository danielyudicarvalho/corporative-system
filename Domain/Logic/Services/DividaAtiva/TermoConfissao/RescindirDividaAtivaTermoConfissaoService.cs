namespace Domain.Logic.Services.DividaAtiva.TermoConfissao
{
    using Entities.Autenticacao;
    using Entities.DividaAtiva.TermoConfissao;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Service.Modules.DividaAtiva.TermoConfissao;

    public class RescindirDividaAtivaTermoConfissaoService : BaseDividaAtivaTermoConfissaoService, IRescindirDividaAtivaTermoConfissaoService
    {
        public RescindirDividaAtivaTermoConfissaoService(IDividaAtivaTermoConfissaoRepository repository) : base(repository) { }

        public DividaAtivaTermoConfissao Rescindir(int dividaAtivaTermoConfissaoID, UsuarioLogado usuarioLogado)
        {
            var termoConfissao = ObterPorID(dividaAtivaTermoConfissaoID);
            if (!termoConfissao.EhValido) return termoConfissao;

            termoConfissao.Rescindir(usuarioLogado.UsuarioID);
            if (!termoConfissao.EhValido) return termoConfissao;

            if(repository.Atualizar(termoConfissao))
                termoConfissao.AdicionarMensagemDeSucesso($"Termo de Confissão de Dívida {termoConfissao.Numero} rescindido com sucesso!");
            else
                termoConfissao.AdicionarQuebraDeRegra($"Não foi possível rescindir o Termo de Confissão de Dívida {termoConfissao.Numero}!");
            
            return termoConfissao;
        }
    }
}