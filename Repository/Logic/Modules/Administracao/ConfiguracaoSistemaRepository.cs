namespace Repository.Logic.Modules.Administracao
{
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;

    public class ConfiguracaoSistemaRepository : RepositorioGenerico<ConfiguracaoSistema,AdministracaoContext>, IConfiguracaoSistemaRepository
    {
        public ConfiguracaoSistema ObterConfiguracaoAtiva()
        {
            return ObterUltimo(x => x.SituacaoValorID == ESituacao.ATIVO);
        }
    }
}
