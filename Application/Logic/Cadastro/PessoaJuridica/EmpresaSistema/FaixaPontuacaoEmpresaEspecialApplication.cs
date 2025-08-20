namespace Application.Logic.Cadastro.PessoaJuridica.EmpresaSistema
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;

    public class FaixaPontuacaoEmpresaEspecialApplication : BaseApplication<FaixaPontuacaoEmpresaEspecial>, IFaixaPontuacaoEmpresaEspecialApplication
    {
        private readonly IFaixaPontuacaoEmpresaEspecialService _service;

        public FaixaPontuacaoEmpresaEspecialApplication(IFaixaPontuacaoEmpresaEspecialService service)
        {
            _service = service;
        }

        public FaixaPontuacaoEmpresaEspecial ObterAtivoPor(ETipoFaixaPontuacaoEmpresaEspecial tipoPontuacaoValorID, decimal intervalo)
        {
            return _service.ObterAtivoPor(tipoPontuacaoValorID, intervalo);
        }

        public FaixaPontuacaoEmpresaEspecial ObterAtivoPorGrauRisco(EGrauRisco grauRisco)
        {
            return _service.ObterAtivoPorGrauRisco(grauRisco);
        }

        public FaixaPontuacaoEmpresaEspecial CalcularPontuacaoEmpresa(int numeroEmpregados, decimal capitalSocial, EGrauRisco grauRisco)
        {
            return _service.CalcularPontuacaoEmpresa(numeroEmpregados, capitalSocial, grauRisco);
        }

        public FaixaPontuacaoEmpresaEspecial CalcularPontuacaoEmpresa(int numeroEmpregados, decimal capitalSocial)
        {
            return _service.CalcularPontuacaoEmpresa(numeroEmpregados, capitalSocial);
        }
    }
}