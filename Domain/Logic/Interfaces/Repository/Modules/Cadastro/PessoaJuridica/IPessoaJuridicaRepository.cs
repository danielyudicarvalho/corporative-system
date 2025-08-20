namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica
{
    using System.Linq;
    using Architecture;
    using ConstantTypes.Cadastro;
    using Entities.Cadastro.PJ;
    public interface IPessoaJuridicaRepository : IBaseRepositorio<PessoaJuridica>
    {
        IQueryable<PessoaJuridica> ObterAtivasPorTipos(ETipoEmpresa[] tipos);
        IQueryable<PessoaJuridica> ObterInstituicaoDeEnsinoParaCadastroConselheiro();
        IQueryable<PessoaJuridica> ObterPessoaPorRazaoSocial(string razaoSocial, int qtdRegistros);
    }
}