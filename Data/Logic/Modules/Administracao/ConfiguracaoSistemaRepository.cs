namespace Data.Logic.Modules.Administracao
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Domain.Logic.ConstantTypes;

    public class ConfiguracaoSistemaRepository : BaseRepositorio<ConfiguracaoSistema, ECreaContext>, IConfiguracaoSistemaRepository
    {
        public ConfiguracaoSistema ObterConfiguracaoAtiva()
        {
            return ObterUltimo(x => x.SituacaoValorID == ESituacao.ATIVO);
        }
    }
}