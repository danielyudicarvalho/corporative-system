namespace Repository.Logic.Modules.Cadastro
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Repository.Architecture;
    using Repository.Logic.Context;
    using Repository.Logic.Modules.ICadastro;
    using System.Linq;

    public class PessoaJuridicaRepository : RepositorioGenerico<PessoaJuridica, CadastroContext>, IPessoaJuridicaRepository
    {
        public IQueryable<PessoaJuridica> ObterTodasEntidadesClasse()
        {
            return ObterSomente(pj => pj.TipoEmpresaValorID == ETipoEmpresa.Entidade_de_Classe);
        }
    }
}