namespace Domain.Logic.Interfaces.Service.Modules.Receiturario
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Receituario;

    public interface IBlocoReceitaAgronomicaService : IBaseService<BlocoReceitaAgronomica>
    {
        BlocoReceitaAgronomica ObterParaVisualizar(int blocoReceitaAgronomicaID, UsuarioLogado usuarioLogado);
        BlocoReceitaAgronomica Gerar(BlocoReceitaAgronomica blocoReceitaAgronomicaTela, UsuarioLogado usuarioLogado);
    }
}