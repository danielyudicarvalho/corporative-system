namespace Data.Logic.Modules.Cadastro
{
    using Architecture;
    using Context;
    using System.Linq;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;

    public class EntidadeClasseRepository : BaseRepositorio<EntidadeClasse, ECreaContext>, IEntidadeClasseRepository
    {
        public IQueryable<EntidadeClasse> ObterTodasAtivas()
        {
            return ObterSomente(pj => pj.TipoEmpresaValorID == ETipoEmpresa.Entidade_de_Classe &&
                                      pj.SituacaoEntidadeValorID == ESituacao.ATIVO)
                .OrderBy(x => x.RazaoSocial);
        }
    }
}