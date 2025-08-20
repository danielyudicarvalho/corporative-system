namespace Business.Logic.Atendimento.PessoaJuridica
{
    using Architecture;
    using Domain.Logic.Entities.Atendimento;
    using Repository.Logic.Modules.Atendimento;
    using Repository.Logic.Modules.IAtendimento;
    using System;
    using System.Linq;

    public class SolicitacaoPessoaJuridicaItemBusiness : BaseBusiness<SolicitacaoPessoaJuridicaItem>
    {
        private ISolicitacaoPessoaJuridicaItemRepository _repository;

        private ISolicitacaoPessoaJuridicaItemRepository repository => _repository ?? (_repository = new SolicitacaoPessoaJuridicaItemRepository());

        public SolicitacaoPessoaJuridicaItem Obter(int solicitacaoProfissionalSistemaID)
        {
            return repository.Obter(sps => sps.SolicitacaoPessoaJuridicaItemID == solicitacaoProfissionalSistemaID);
        }

        public IQueryable<SolicitacaoPessoaJuridicaItem> ObterTodos()
        {
            return repository.ObterTodos();
        }

        public void Excluir(int id)
        {
            SolicitacaoPessoaJuridicaItem sps = Obter(id);
            EhValido = repository.Remover(sps);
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
    }
}
