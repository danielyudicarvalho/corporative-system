namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;

    public interface IDividaAtivaAdmService : IBaseService<DividaAtiva>
    {
        DividaAtiva ObterParaVisualizarVerificandoSePodeAcessarInformacao(int dividaAtivaID, UsuarioLogado usuarioLogado);
        DividaAtiva AtualizarSituacao(DividaAtiva dividaAtivaAtualizarSituacao, UsuarioLogado usuarioLogado);
        DividaAtiva CancelarCartaCobranca(int dividaAtivaID, UsuarioLogado usuarioLogado);
    }
}