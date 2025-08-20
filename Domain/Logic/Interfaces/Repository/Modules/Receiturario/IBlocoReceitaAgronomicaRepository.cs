namespace Domain.Logic.Interfaces.Repository.Modules.Receiturario
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Receituario;

    public interface IBlocoReceitaAgronomicaRepository : IBaseRepositorio<BlocoReceitaAgronomica>
    {
        bool EstaAtivoParaImpressao(int blocoReceitaAgronomicaID, UsuarioLogado usuarioLogado);
        int TotalDeBlocosAtivosComArtAtivaPorProfissional(int profissionalSistemaID);
    }
}