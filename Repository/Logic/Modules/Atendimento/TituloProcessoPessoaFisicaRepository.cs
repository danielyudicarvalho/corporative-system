namespace Repository.Logic.Modules.Atendimento
{
    using Domain.Logic.Entities.Atendimento;
    using Architecture;
    using Context;
    using IAtendimento;

    public class TituloProcessoPessoaFisicaRepository : RepositorioGenerico<TituloProcessoPessoaFisica, AtendimentoContext>, ITituloProcessoPessoaFisicaRepository
    {
    }
}
