namespace Repository.Logic.Modules.Art
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Art;
    using IArt;

    public class ClassificacaoAtividadeArtRepository : RepositorioGenerico<ClassificacaoAtividadeArt, CadastroContext>, IClassificacaoAtividadeArtRepository
    {
    }
}
