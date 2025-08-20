namespace Domain.Logic.Services.Cadastro.PessoaJuridica.EmpresaSistema
{
    using Architecture;
    using ConstantTypes.Atendimento;
    using ConstantTypes.Cadastro;
    using Entities.Cadastro.PJ.Empresa;
    using Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Interfaces.Service.Modules.Cadastro.PessoaJuridica.EmpresaSistema;

    public class FaixaPontuacaoEmpresaEspecialService : BaseService<FaixaPontuacaoEmpresaEspecial>, IFaixaPontuacaoEmpresaEspecialService
    {
        private new readonly IFaixaPontuacaoEmpresaEspecialRepository _repository;

        public FaixaPontuacaoEmpresaEspecialService(IFaixaPontuacaoEmpresaEspecialRepository repository) : base(repository)
        {
            _repository = repository;
        }

        public FaixaPontuacaoEmpresaEspecial ObterAtivoPor(ETipoFaixaPontuacaoEmpresaEspecial tipoPontuacaoValorID, decimal intervalo)
        {
            var solicitacaoPjFaixaPontuacaoEmpresaEspecial = _repository.ObterAtivoPor(tipoPontuacaoValorID, intervalo);
            if (solicitacaoPjFaixaPontuacaoEmpresaEspecial != null) return solicitacaoPjFaixaPontuacaoEmpresaEspecial;

            solicitacaoPjFaixaPontuacaoEmpresaEspecial = new FaixaPontuacaoEmpresaEspecial();
            solicitacaoPjFaixaPontuacaoEmpresaEspecial.AdicionarQuebraDeRegra("Não existe pontuação ativa para os parâmetros informados!");
            return solicitacaoPjFaixaPontuacaoEmpresaEspecial;
        }

        public FaixaPontuacaoEmpresaEspecial ObterAtivoPorGrauRisco(EGrauRisco grauRisco)
        {
            var solicitacaoPjFaixaPontuacaoEmpresaEspecial = _repository.ObterAtivoPorGrauRisco(grauRisco);
            if (solicitacaoPjFaixaPontuacaoEmpresaEspecial != null) return solicitacaoPjFaixaPontuacaoEmpresaEspecial;

            solicitacaoPjFaixaPontuacaoEmpresaEspecial = new FaixaPontuacaoEmpresaEspecial();
            solicitacaoPjFaixaPontuacaoEmpresaEspecial.AdicionarQuebraDeRegra("Não existe pontuação ativa para o grau de risco informado!");
            return solicitacaoPjFaixaPontuacaoEmpresaEspecial;
        }

        public FaixaPontuacaoEmpresaEspecial CalcularPontuacaoEmpresa(int numeroEmpregados, decimal capitalSocial, EGrauRisco grauRisco)
        {
            return CalcularPontuacaoEmpresa(capitalSocial, numeroEmpregados, grauRisco);
        }

        public FaixaPontuacaoEmpresaEspecial CalcularPontuacaoEmpresa(int numeroEmpregados, decimal capitalSocial)
        {
            return CalcularPontuacaoEmpresa(capitalSocial, numeroEmpregados, null);
        }

        private FaixaPontuacaoEmpresaEspecial CalcularPontuacaoEmpresa(decimal capitalSocial, int numeroEmpregados, EGrauRisco? grauRisco)
        {
            var pontuacaoEmpresa = new FaixaPontuacaoEmpresaEspecial();

            var pontuacaoNumeroEmpregado = ObterAtivoPor(ETipoFaixaPontuacaoEmpresaEspecial.Número_de_Empregados, numeroEmpregados);
            if (!pontuacaoNumeroEmpregado.EhValido)
            {
                pontuacaoEmpresa.EhValido = false;
                pontuacaoEmpresa.AdicionarMensagens(pontuacaoNumeroEmpregado.ObterMensagens());
                return pontuacaoEmpresa;
            }

            var pontuacaoCapitalSocial = ObterAtivoPor(ETipoFaixaPontuacaoEmpresaEspecial.Capital_Social, capitalSocial);
            if (!pontuacaoCapitalSocial.EhValido)
            {
                pontuacaoEmpresa.EhValido = false;
                pontuacaoEmpresa.AdicionarMensagens(pontuacaoCapitalSocial.ObterMensagens());
                return pontuacaoEmpresa;
            }

            pontuacaoEmpresa.Ponto = pontuacaoNumeroEmpregado.Ponto + pontuacaoCapitalSocial.Ponto;
            if (!grauRisco.HasValue) return pontuacaoEmpresa;

            var pontuacaoGrauRisco = ObterAtivoPorGrauRisco(grauRisco.Value);
            if (!pontuacaoGrauRisco.EhValido)
            {
                pontuacaoEmpresa.EhValido = false;
                pontuacaoEmpresa.AdicionarMensagens(pontuacaoGrauRisco.ObterMensagens());
                return pontuacaoEmpresa;
            }

            pontuacaoEmpresa.Ponto += pontuacaoGrauRisco.Ponto;
            return pontuacaoEmpresa;
        }
    }
}