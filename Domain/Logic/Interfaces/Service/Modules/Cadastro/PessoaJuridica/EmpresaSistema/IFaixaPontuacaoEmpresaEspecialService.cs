namespace Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaJuridica.EmpresaSistema
{
    using Architecture;
    using ConstantTypes.Atendimento;
    using ConstantTypes.Cadastro;
    using Entities.Cadastro.PJ.Empresa;

    public interface IFaixaPontuacaoEmpresaEspecialService : IBaseService<FaixaPontuacaoEmpresaEspecial>
    {
        FaixaPontuacaoEmpresaEspecial ObterAtivoPor(ETipoFaixaPontuacaoEmpresaEspecial tipoPontuacaoValorID, decimal intervalo);
        FaixaPontuacaoEmpresaEspecial ObterAtivoPorGrauRisco(EGrauRisco grauRisco);
        FaixaPontuacaoEmpresaEspecial CalcularPontuacaoEmpresa(int numeroEmpregados, decimal capitalSocial, EGrauRisco grauRisco);
        FaixaPontuacaoEmpresaEspecial CalcularPontuacaoEmpresa(int numeroEmpregados, decimal capitalSocial);
    }
}