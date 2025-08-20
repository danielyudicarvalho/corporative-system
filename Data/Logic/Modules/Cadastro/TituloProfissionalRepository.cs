namespace Data.Logic.Modules.Cadastro
{
    using System.Linq;
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Domain.Logic.ConstantTypes;
    public class TituloProfissionalRepository : BaseRepositorio<TituloProfissional,ECreaContext>, ITituloProfissionalRepository
    {
        public IQueryable<TituloProfissional> ObterAtvios()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO).OrderBy(t=>t.TituloMasculino);
        }
    }
}
