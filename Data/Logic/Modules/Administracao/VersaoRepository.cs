namespace Data.Logic.Modules.Administracao
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using System.Linq;

    public class VersaoRepository : BaseRepositorio<Versao, ECreaContext>, IVersaoRepository
    {
        public IQueryable<Versao> ObterVersoesPorTipo(ETipoVersao tipoVersao)
        {
            return ObterSomente(x => x.TipoVersaoValorID == tipoVersao);
        }

        public bool ExisteVersaoAtivaDoSistema()
        {
            return Existe(x => x.SituacaoValorID == ESituacao.ATIVO && x.TipoVersaoValorID == ETipoVersao.VERSÃO_DO_SISTEMA);
        }

        public bool ExisteVersaoMobile(string versao)
        {
            return Existe(x => x.NomeVersao == versao && x.TipoVersaoValorID == ETipoVersao.APLICATIVO_FICHA_DE_VISITA);
        }

        public Versao ObterVersaoMobileAtiva()
        {
            return ObterUltimo(x => x.SituacaoValorID == ESituacao.ATIVO && x.TipoVersaoValorID == ETipoVersao.APLICATIVO_FICHA_DE_VISITA);
        }

        public Versao ObterUltimaVersaoAtivaPorTipo(ETipoVersao tipoVersao)
        {
            return ObterUltimo(x => x.SituacaoValorID == ESituacao.ATIVO && x.TipoVersaoValorID == tipoVersao);
        }
    }
}
