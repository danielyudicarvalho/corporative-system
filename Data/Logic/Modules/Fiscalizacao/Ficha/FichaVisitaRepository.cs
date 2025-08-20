namespace Data.Logic.Modules.Fiscalizacao.Ficha
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Ficha;
    using System.Linq;
    public class FichaVisitaRepository : BaseRepositorio<FichaVisita, ECreaContext>, IFichaVisitaRepository
    {
        public bool ExisteFichaMobile(string identificacaoFichaVisita)
        {
            return Existe(x => x.NumeroFichaVisitaMobile.Equals(identificacaoFichaVisita));
        }

        public IQueryable<FichaVisita> ObterFichasDeVisitaConcluidasQuePodemGerarAutoInfracao(int? fiscalPessoaID)
        {
            var tiposNaoPermitidos = IrregularidadeFiscalizada.TiposQueNaoGeramAutoDeInfracao();

            return ObterSomente(x => x.SituacaoValorID == ESituacaoFichaVisita.CONCLUÍDA
                && (fiscalPessoaID == null || x.FiscalPessoaID == fiscalPessoaID)
                && x.Responsaveis.Any(r => r.Atividades.Any(a => a.IrregularidadesFiscalizadas.Any()
                    && a.IrregularidadesFiscalizadas.Any(ir => !tiposNaoPermitidos.Contains((EIrregularidadeFiscalizada)ir.IrregularidadeFiscalizadaID))
                    && a.IrregularidadesFiscalizadas.Any(ir => !tiposNaoPermitidos.Contains((EIrregularidadeFiscalizada)ir.IrregularidadeFiscalizadaID) && ir.DeveGerarComunicado && !ir.Comunicados.Any() && !ir.AutosDeInfracao.Any()))));
        }

        public IQueryable<FichaVisita> ObterFichasAguardandoAssinaturaPorFiscalID(int fiscalPessoaID)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoFichaVisita.AGUARDANDO_ASSINATURA && x.FiscalPessoaID == fiscalPessoaID);
        }

        public FichaVisita ObterPorResponsavelFichaVisitaID(int responsavelFichaVisitaID)
        {
            return Obter(a => a.Responsaveis.Any(x => x.ResponsavelFichaVisitaID == responsavelFichaVisitaID));
        }
    }
}