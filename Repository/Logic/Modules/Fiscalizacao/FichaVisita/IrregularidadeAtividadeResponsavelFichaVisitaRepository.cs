namespace Repository.Logic.Modules.Fiscalizacao.FichaVisita
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using LinqKit;
    using Repository.Logic.Modules.IFiscalizacao.FichaVisita;
    using System;
    using System.Linq;
    using System.Linq.Expressions;

    public class IrregularidadeAtividadeResponsavelFichaVisitaRepository : RepositorioGenerico<IrregularidadeAtividadeResponsavelFichaVisita, FiscalizacaoContext>, IIrregularidadeAtividadeResponsavelFichaVisitaRepository
    {
        public Area ObterAreaPlenario()
        {
            return context.Area.FirstOrDefault(x => x.AreaID == (int)EAreaInstancia.Plenário);
        }

        public IQueryable<IrregularidadeAtividadeResponsavelFichaVisita> ObterTodasQuePodemGerarComunicadoPorFichaDeVisita(int fichaVisitaID)
        {
            var predicado = ObterTodasQuePodemGerarAutoInfracaoOuComunicadoPorFichaDeVisita(fichaVisitaID);
            predicado = predicado.And(p => p.DeveGerarComunicado);

            return ObterSomenteComPredicado(predicado);
        }

        public IQueryable<IrregularidadeAtividadeResponsavelFichaVisita> ObterTodasQuePodemGerarAutoInfracaoPorFichaDeVisita(int fichaVisitaID)
        {
            var predicado = ObterTodasQuePodemGerarAutoInfracaoOuComunicadoPorFichaDeVisita(fichaVisitaID);
            var tiposNaoPermitidos = IrregularidadeFiscalizada.TiposQueNaoGeramAutoDeInfracao();
            predicado = predicado.And(p => !tiposNaoPermitidos.Contains((EIrregularidadeFiscalizada)p.IrregularidadeFiscalizadaID));

            return ObterSomenteComPredicado(predicado);
        }

        private Expression<Func<IrregularidadeAtividadeResponsavelFichaVisita, bool>> ObterTodasQuePodemGerarAutoInfracaoOuComunicadoPorFichaDeVisita(int fichaVisitaID)
        {
            Expression<Func<IrregularidadeAtividadeResponsavelFichaVisita, bool>> predicado = c => true;
            predicado = predicado.And(p => p.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisitaID == fichaVisitaID
                && !p.Comunicados.Any()
                && !p.AutosDeInfracao.Any()
                && p.DeveGerarComunicado);
            return predicado;
        }
    }
}