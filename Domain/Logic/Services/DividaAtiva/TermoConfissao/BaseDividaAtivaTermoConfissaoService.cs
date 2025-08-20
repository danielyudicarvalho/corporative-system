namespace Domain.Logic.Services.DividaAtiva.TermoConfissao
{
    using Architecture;
    using Entities.DividaAtiva.TermoConfissao;
    using Interfaces.Repository.Modules.DividaAtiva;

    public abstract class BaseDividaAtivaTermoConfissaoService : BaseService<DividaAtivaTermoConfissao>
    {
        protected readonly IDividaAtivaTermoConfissaoRepository repository;

        protected BaseDividaAtivaTermoConfissaoService(IDividaAtivaTermoConfissaoRepository repository) : base(repository)
        {
            this.repository = repository;
        }

        protected DividaAtivaTermoConfissao ObterPorID(int dividaAtivaTermoConfissaoID)
        {
            var dividaAtivaTermoConfissao = repository.ObterPorID(dividaAtivaTermoConfissaoID);
            if (dividaAtivaTermoConfissao != null) return dividaAtivaTermoConfissao;

            dividaAtivaTermoConfissao = new DividaAtivaTermoConfissao();
            dividaAtivaTermoConfissao.AdicionarQuebraDeRegra("Termo de Confissão de Dívida não encontrado!");
            return dividaAtivaTermoConfissao;
        }
    }
}