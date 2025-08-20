namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema
{
    using Architecture;
    using Entities.Cadastro.PJ.Empresa;
    using System.Collections.Generic;
    using System.Linq;
    public interface IEmpresaSistemaRepository : IBaseRepositorio<EmpresaSistema>
    {
        bool ExisteEmpresaComID(int empresaID);
        EmpresaSistema ObterEmpresaPorID(int empresaID);
        EmpresaSistema ObterAtivaPorCnpj(string cnpj);
        EmpresaSistema ObterPorCnpj(string cnpj);
        IQueryable<EmpresaSistema> ObterTodasGeracaoAnuidade(int exercicio, int empresaSistemaID, int quantidadeMaximaRegistros);
        IQueryable<EmpresaSistema> ObterEmpresasParaGerarDividaAutomatica(int exercicio);
        IEnumerable<EmpresaSistema> ObterEmpresasSincronizacaoMobileComIdMaiorQue(int empresaID,int quantidadeMaximaRegistros);
        int TotalEmpresasSincronizacaoMobile();
        IQueryable<EmpresaSistema> ObterPorIds(List<int> ids);
        bool ExistePorEmpresaSistemaID(int empresaSistemaID);
        bool ExistePorCnpj(string cnpj);
        IQueryable<EmpresaSistema> ObterTodosPorNomeOuCnpjOuNumeroRegistroOuNumeroVisto(string parametro);
        IQueryable<EmpresaSistema> ObterEmpresasEmQueProfissionalEhQuadroTecnico(int profissionalID);
        IQueryable<EmpresaSistema> ObterTodasEmpresasQueProfissionalEhOuJaFoiQuadroTecnico(int profissionalID);
        List<EmpresaSistema> ObterPaginacaoComSql(string sql, string ordenacao, int inicioPesquisa, int quantidadeRegistros);
    }
}