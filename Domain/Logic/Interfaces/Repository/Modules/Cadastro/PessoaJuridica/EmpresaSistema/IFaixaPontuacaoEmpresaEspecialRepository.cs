namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema
{
    using Architecture;
    using ConstantTypes.Atendimento;
    using ConstantTypes.Cadastro;
    using Entities.Cadastro.PJ.Empresa;

    public interface IFaixaPontuacaoEmpresaEspecialRepository : IBaseRepositorio<FaixaPontuacaoEmpresaEspecial>
    {
        FaixaPontuacaoEmpresaEspecial ObterAtivoPor(ETipoFaixaPontuacaoEmpresaEspecial tipoPontuacaoValorID, decimal intervalo);
        FaixaPontuacaoEmpresaEspecial ObterAtivoPorGrauRisco(EGrauRisco grauRisco);
    }
}