namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;

    public interface IAtualizarAndamentoDividaAtivaAdmService : IBaseService<DividaAtiva>
    {
        DividaAtiva AtualizarAndamento(int dividaAtivaID, string descricao, UsuarioLogado usuarioLogado);
    }
}