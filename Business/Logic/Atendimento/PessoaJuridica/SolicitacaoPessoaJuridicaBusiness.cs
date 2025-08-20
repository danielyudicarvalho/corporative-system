namespace Business.Logic.Atendimento.PessoaJuridica
{
    using Architecture;
    using Domain.Logic.Entities.Atendimento;
    using Repository.Logic.Modules.Atendimento;
    using Repository.Logic.Modules.IAtendimento;
    using System;
    using System.Linq;

    public class SolicitacaoPessoaJuridicaBusiness : BaseBusiness<SolicitacaoPessoaJuridica>
    {
        private ISolicitacaoPessoaJuridicaRepository _repository;
        private ISolicitacaoPessoaJuridicaRepository repository => _repository ?? (_repository = new SolicitacaoPessoaJuridicaRepository());

        public SolicitacaoPessoaJuridica Obter(int solicitacaoID)
        {
            return repository.Obter(sps => sps.SolicitacaoID == solicitacaoID);
        }

        public IQueryable<SolicitacaoPessoaJuridica> ObterTodos()
        {
            return repository.ObterTodos();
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
