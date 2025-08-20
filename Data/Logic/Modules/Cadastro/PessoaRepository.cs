namespace Data.Logic.Modules.Cadastro
{
    using Architecture;
    using Commons.Util;
    using Context;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using System.Linq;

    public class PessoaRepository : BaseRepositorio<Pessoa, ECreaContext>, IPessoaRepository
    {
        public bool ExisteEmailCadastradoParaPessoaDiferente(string email, int pessoaID)
        {
            return Existe(x => x.Email.Equals(email) && x.PessoaID != pessoaID);
        }

        public Pessoa ObterPorEmail(string email, int pessoaID)
        {
            return ObterUltimo(x => x.Email.Equals(email) && x.PessoaID != pessoaID);
        }

        public bool ExistePessoaCadastradaComCpfOuCnpj(string cpfCnpj)
        {
            cpfCnpj = cpfCnpj.RemoveMascara();
            return Existe(x => x.CpfCnpj == cpfCnpj);
        }

        public IQueryable<Pessoa> ObterPessoasPorNome(string nome)
        {
            return ObterSomente(x => x.Nome.Contains(nome)).Take(10).OrderBy(p => p.Nome);
        }

        public IQueryable<Pessoa> ObterPessoasPorEmail(string email)
        {
            return ObterSomente(x => x.Email.StartsWith(email)).Take(10).OrderBy(p => p.Email);
        }

        public Pessoa ObterPorCpfCnpj(string cpfCnpj)
        {
            cpfCnpj = cpfCnpj.RemoveMascara();
            return ObterUltimo(x => x.CpfCnpj == cpfCnpj);
        }

        public IQueryable<Pessoa> ObterPessoasPorNomeCpfCnpj(string parametro)
        {
            parametro = parametro.RemoveMascara();
            return ObterSomente(x => (x.Nome.Contains(parametro) || x.CpfCnpj.StartsWith(parametro)) && x.PessoaID != 1).Take(10);
        }
    }
}