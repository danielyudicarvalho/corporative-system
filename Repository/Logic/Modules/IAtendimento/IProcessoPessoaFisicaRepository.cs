namespace Repository.Logic.Modules.IAtendimento
{
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Interfaces.Repository.Architecture;
    using System.Linq;

    public interface IProcessoPessoaFisicaRepository : IBaseRepositorio<ProcessoPessoaFisica>
    {
        IQueryable<ProcessoPessoaFisica> ObterProcessosDeRegistroDeArtAposterioreQueTenhamExecutadoRotinaQuePossuamArtsAtivas();
    }
}