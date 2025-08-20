namespace Data.Logic.Modules.Administracao
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using System.Linq;

    public class ConfiguracaoModuloRepository : BaseRepositorio<ConfiguracaoModulo, ECreaContext>, IConfiguracaoModuloRepository
    {
        public IQueryable<ConfiguracaoModulo> ObterConfiguracoesAtivasPorModulo(EModulo modulo)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoConfiguracaoModulo.ATIVA && x.ModuloID == (int)modulo);
        }

        public ConfiguracaoModulo ObterConfiguracaoAtivaPorTipo(ETipoConfiguracaoModulo tipo)
        {
            return ObterUltimo(x => x.SituacaoValorID == ESituacaoConfiguracaoModulo.ATIVA && x.TipoValorID == tipo);
        }
    }
}