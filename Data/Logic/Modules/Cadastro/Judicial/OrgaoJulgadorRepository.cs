namespace Data.Logic.Modules.Cadastro.Judicial
{
    using System.Linq;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.Judicial;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Judicial;
    public class OrgaoJulgadorRepository : BaseRepositorio<OrgaoJulgador,ECreaContext>, IOrgaoJulgadorRepository
    {
        public IQueryable<OrgaoJulgador> ObterAtivos()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoOrgaoJulgador.ATIVO).OrderBy(o=>o.Descricao);
        }

        public bool ExisteAtivoPorDescricao(string descricao)
        {
            descricao = descricao.Trim();

            return Existe(x => x.SituacaoValorID == ESituacaoOrgaoJulgador.ATIVO && x.Descricao == descricao);
        }
    }
}
