namespace Repository.Logic.Modules.IFiscalizacao.FichaVisita
{
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Domain.Logic.Interfaces.Repository.Architecture;
    using System.Linq;

    public interface IIrregularidadeAtividadeResponsavelFichaVisitaRepository : IBaseRepositorio<IrregularidadeAtividadeResponsavelFichaVisita>
    {
        Area ObterAreaPlenario();
        IQueryable<IrregularidadeAtividadeResponsavelFichaVisita> ObterTodasQuePodemGerarComunicadoPorFichaDeVisita(int fichaVisitaID);
        IQueryable<IrregularidadeAtividadeResponsavelFichaVisita> ObterTodasQuePodemGerarAutoInfracaoPorFichaDeVisita(int fichaVisitaID);
    }
}