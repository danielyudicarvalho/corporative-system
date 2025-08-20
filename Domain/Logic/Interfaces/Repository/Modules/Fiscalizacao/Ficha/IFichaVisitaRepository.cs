namespace Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Ficha
{
    using System.Linq;
    using Architecture;
    using Entities.Fiscalizacao.FichaVisita;
    public interface IFichaVisitaRepository : IBaseRepositorio<FichaVisita>
    {
        bool ExisteFichaMobile(string identificacaoFichaVisita);
        IQueryable<FichaVisita> ObterFichasDeVisitaConcluidasQuePodemGerarAutoInfracao(int? fiscalPessoaID);
        IQueryable<FichaVisita> ObterFichasAguardandoAssinaturaPorFiscalID(int fiscalPessoaID);
        FichaVisita ObterPorResponsavelFichaVisitaID(int responsavelFichaVisitaID);
    }
}