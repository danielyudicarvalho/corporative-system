namespace Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaJuridica.EmpresaSistema
{
    using Architecture;
    using Entities.Cadastro.PJ.Empresa;

    public interface IEmpresaSistemaService : IBaseService<Entities.Cadastro.PJ.Empresa.EmpresaSistema>
    {
        EmpresaSistema ObterEmpresaValidandoCadastroEAnuidade(int empresaPessoaID);
        EmpresaSistema ObterEmpresaValidandoCadastroEAnuidadeComQuadroTecnico(int empresaPessoaID);
        EmpresaSistema ObterEmpresaValidandoCadastroEAnuidade(string cnpj);
        EmpresaSistema ObterEmpresaValidandoCadastroEAnuidadeComQuadroTecnico(string cnpj);
        EmpresaSistema ObterEmpresaValidandoParaEmissaoDeCertidao(int empresaPessoaID);
        EmpresaSistema ObterEmpresaValidandoParaEmissaoDeCertidao(string cnpj);
    }
}
