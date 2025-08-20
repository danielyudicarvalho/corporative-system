namespace Repository.Logic.Modules.Cadastro.Avaliacao
{
    using Domain.Logic.Entities.Cadastro.Avaliacao;
    using Architecture;
    using Context;
    using ICadastro.Avaliacao;

    public class AvaliacaoRespostaPessoaRepository : RepositorioGenerico<AvaliacaoRespostaPessoa, CadastroContext>, IAvaliacaoRespostaPessoaRepository
    {
    }
}