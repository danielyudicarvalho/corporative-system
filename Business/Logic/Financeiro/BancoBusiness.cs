namespace Business.Logic.Financeiro
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Financeiro;
    using Repository.Logic.Modules.Financeiro;
    using Repository.Logic.Modules.IFinanceiro;
    using System;
    using System.Linq;

    public class BancoBusiness : BaseBusiness<Banco>
    {
        private IBancoRepository _repository;
        private IBancoRepository repository => _repository ?? (_repository = new BancoRepository());


        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }
        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public IQueryable<Banco> ObterTodosAtivos()
        {
            return repository.ObterSomente(b => b.SituacaoValorID == ESituacao.ATIVO);
        }
    }
}
