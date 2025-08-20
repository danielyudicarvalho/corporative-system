using Domain.Logic.Entities.Atendimento.Certidao.PF;

namespace Repository.Logic.Modules.Atendimento
{
    using Architecture;
    using Context;
    using IAtendimento;

    public class TituloCertidaoPessoaFisicaRepository : RepositorioGenerico<TituloCertidaoPessoaFisica, AtendimentoContext>, ITituloCertidaoPessoaFisicaRepository
    {
    }
}
