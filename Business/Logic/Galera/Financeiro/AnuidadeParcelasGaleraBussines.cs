namespace Business.Logic.Galera.Financeiro
{
    using System;
    using Architecture;
    using Domain.Logic.Entities.Galera.Financeiro;
    using Repository.Logic.Modules.Galera.Financeiro;
    using Repository.Logic.Modules.IGalera.IFinanceiro;

    public class AnuidadeParcelasGaleraBussines : BaseBusiness<AnuidadeParcelasGalera>
    {
        private readonly IAnuidadeParcelasGaleraRepository repository;

        public AnuidadeParcelasGaleraBussines()
        {
            repository = new AnuidadeParcelasGaleraRepository();
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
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

        public AnuidadeParcelasGalera Obter(string nossoNumero)
        {
            return repository.ObterUltimo(x => x.NossoNumero == nossoNumero);
        }

        public AnuidadeParcelasGalera Obter(string nossoNumero, int exercicio)
        {
            return repository.ObterUltimo(x => x.NossoNumero == nossoNumero && x.Exercicio == exercicio);
        }
    }
}
