namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;

    public interface ICADINDividaAtivaAdmService : IBaseService<DividaAtiva>
    {
        DividaAtiva Enviar(int dividaAtivaID, UsuarioLogado usuarioLogado);
        DividaAtiva InformarDataCADIN(int dividaAtivaID, DividaAtivaCADINHistorico informarDataCADINTela, UsuarioLogado usuarioLogado);
    }
}