namespace Repository.Logic.Modules.ICadastro
{
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Interfaces.Repository.Architecture;
    using System.Linq;

    public interface IPessoaJuridicaRepository : IBaseRepositorio<PessoaJuridica>
    {
        IQueryable<PessoaJuridica> ObterTodasEntidadesClasse();
    }
}