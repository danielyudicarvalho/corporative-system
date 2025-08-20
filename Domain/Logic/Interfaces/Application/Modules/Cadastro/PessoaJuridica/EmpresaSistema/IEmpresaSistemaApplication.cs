namespace Domain.Logic.Interfaces.Application.Modules.Cadastro.PessoaJuridica.EmpresaSistema
{
    using Entities.Cadastro;
    using Architecture;

    public interface IEmpresaSistemaApplication : IBaseApplication<EmpresaSistema>
    {
        EmpresaSistema Obter(int empresaSistemaID);
    }
}