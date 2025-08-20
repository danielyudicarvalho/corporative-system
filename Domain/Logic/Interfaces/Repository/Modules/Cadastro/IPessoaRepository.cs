namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro
{
    using Entities.Cadastro;
    using Architecture;
    using System.Linq;
    public interface IPessoaRepository : IBaseRepositorio<Pessoa>
    {
        bool ExisteEmailCadastradoParaPessoaDiferente(string email, int pessoaID);
        Pessoa ObterPorEmail(string email, int pessoaID);
        bool ExistePessoaCadastradaComCpfOuCnpj(string cpfCnpj);
        IQueryable<Pessoa> ObterPessoasPorNome(string nome);
        IQueryable<Pessoa> ObterPessoasPorEmail(string email);
        Pessoa ObterPorCpfCnpj(string cpfCnpj);
        IQueryable<Pessoa> ObterPessoasPorNomeCpfCnpj(string parametro);
    }
}