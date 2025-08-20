namespace Data.Logic.Modules.Cadastro
{
    using System.Linq;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    public class CartorioRepository : BaseRepositorio<Cartorio, ECreaContext>, ICartorioRepository
    {
        public IQueryable<Cartorio> ObterAtivos()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoCartorio.ATIVO).OrderBy(t=>t.Nome);
        }

        public bool ExisteAtivoComNome(string nome)
        {
            return Existe(x => x.Nome.Equals(nome));
        }
    }
}
