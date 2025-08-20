namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.DividaAtiva;

    public interface ICartaCobrancaDividaAtivaService : IBaseService<DividaAtiva>
    {
        DividaAtiva ObterParaGerarCartaCobranca(int dividaAtivaID);
        DividaAtiva Gerar(int dividaAtivaID, DividaAtivaCartaCobranca cartaCobranca, UsuarioLogado usuarioLogado);
        DividaAtiva InformarAnexoECriarVinculoDePostagem(int dividaAtivaID, Anexo anexo, string nomeBanco, UsuarioLogado usuarioLogado);
    }
}