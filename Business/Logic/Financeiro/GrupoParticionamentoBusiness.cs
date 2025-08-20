namespace Business.Logic.Financeiro
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Financeiro;
    using Repository.Logic.Modules.Financeiro;
    using Repository.Logic.Modules.IFinanceiro;
    using System;
    using System.Linq;

    public class GrupoParticionamentoBusiness : BaseBusiness<GrupoParticionamento>
    {
        private readonly IGrupoParticionamentoRepository repository = new GrupoParticionamentoRepository();

        public void Obter(int id)
        {
            Entidade = repository.Obter(gp => gp.GrupoParticionamentoID == id);
        }

        public IQueryable<GrupoParticionamento> ObterTodosAtivos()
        {
            return repository.ObterSomente(gp => gp.SituacaoValorID == ESituacao.ATIVO);
        }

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

        public IQueryable<GrupoParticionamento> ObterTodos()
        {
            return repository.ObterTodos();
        }
    }
}
