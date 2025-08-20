namespace Business.Logic.Cadastro
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using static System.DateTime;

    public class SalarioMinimoBusiness : BaseBusiness<SalarioMinimo>
    {
        private readonly ISalarioMinimoRepository repository = new SalarioMinimoRepository();

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        public decimal ObterSalarioMinimo()
        {
            return ObterSalarioMinimo(Today.Year);
        }

        public decimal ObterSalarioMinimo(int exercicio)
        {
            return repository.ObterUltimo(x => x.SituacaoValorID == ESituacaoSalarioMinimo.ATIVO && x.Exercicio == exercicio)?.Valor ?? 0;
        }
    }
}