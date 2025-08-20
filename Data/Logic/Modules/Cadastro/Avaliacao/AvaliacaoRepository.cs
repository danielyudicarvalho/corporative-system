namespace Data.Logic.Modules.Cadastro.Avaliacao
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Cadastro.Avaliacao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Avalicao;
    public class AvaliacaoRepository : BaseRepositorio<Avaliacao,ECreaContext>, IAvaliacaoRepository
    {
    }
}
