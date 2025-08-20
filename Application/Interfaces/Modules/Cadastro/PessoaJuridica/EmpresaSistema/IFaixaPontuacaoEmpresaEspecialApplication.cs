namespace Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;

    public interface IFaixaPontuacaoEmpresaEspecialApplication : IBaseApplication<FaixaPontuacaoEmpresaEspecial>
    {
        FaixaPontuacaoEmpresaEspecial ObterAtivoPor(ETipoFaixaPontuacaoEmpresaEspecial tipoPontuacaoValorID, decimal intervalo);
        FaixaPontuacaoEmpresaEspecial ObterAtivoPorGrauRisco(EGrauRisco grauRisco);
        FaixaPontuacaoEmpresaEspecial CalcularPontuacaoEmpresa(int numeroEmpregados, decimal capitalSocial, EGrauRisco grauRisco);
        FaixaPontuacaoEmpresaEspecial CalcularPontuacaoEmpresa(int numeroEmpregados, decimal capitalSocial);
    }
}