namespace Repository.Logic.Modules.ICadastro
{
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Interfaces.Repository.Architecture;

    public interface IEmpresaSistemaRepository : IBaseRepositorio<EmpresaSistema>
    {
        long ObterNovoNumeroRegistro();
        long ObterNovoNumeroVisto();
        bool InserirEmpresa(EmpresaSistema empresa);
    }
}