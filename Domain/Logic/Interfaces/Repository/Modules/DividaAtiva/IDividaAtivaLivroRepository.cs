namespace Domain.Logic.Interfaces.Repository.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;
    using Architecture;
    public interface IDividaAtivaLivroRepository : IBaseRepositorio<DividaAtivaLivro>
    {
        bool ExisteAtivoParaExercicio(int exercicio);

        bool ExisteTermoAguardandoAssinatura(int dividaAtivaLivroID);

        DividaAtivaLivro ObterUltimoAtivoDoExercicio();
    }
}
