namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica
{
    using Architecture;
    using Entities.Cadastro.PF;
    using System.Collections.Generic;
    using System.Linq;

    public interface IPessoaFisicaRepository : IBaseRepositorio<PessoaFisica>
    {
        bool ExisteEmailCadastradoParaPessoaDiferente(string email, int pessoaID);
        PessoaFisica ObterPorEmail(string email, int pessoaID);
        IQueryable<PessoaFisica> ObterPorCpfOuNome(string cpfOuNome);
        IEnumerable<PessoaFisica> ObterPessoasAgentesFiscaisAtivos();
        IQueryable<PessoaFisica> ObterFiscaisQuePreencheramFichaDeVisita();
        PessoaFisica ObterPorAreaECargoValido(int areaID, int cargoID);
        List<PessoaFisica> ObterPaginacaoComSql(string sql, string ordenacao, int inicioPesquisa, int quantidadeRegistros);
        IQueryable<PessoaFisica> ObterAvaliadores();
        IQueryable<PessoaFisica> ObterAvaliados();
        IQueryable<PessoaFisica> ObterPessoasPorNome(string nome);
        IQueryable<PessoaFisica> ObterPessoasPorEmail(string email);
        IQueryable<PessoaFisica> ObterAniverssariantesDoMes();
        IQueryable<PessoaFisica> ObterPessoaPorNome(string nome, int qtdRegistros);
    }
}