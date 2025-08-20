namespace Repository.Logic.Modules.ICadastro
{
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Interfaces.Repository.Architecture;

    public interface IFaixaPontuacaoEmpresaEspecialRepository : IBaseRepositorio<FaixaPontuacaoEmpresaEspecial>
    {
        FaixaPontuacaoEmpresaEspecial ObterPorID(int faixaPontuacaoEmpresaEspecialID);
    }
}