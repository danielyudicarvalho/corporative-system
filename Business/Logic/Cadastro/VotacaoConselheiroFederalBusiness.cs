namespace Business.Logic.Cadastro
{
    using Architecture;
    using Domain.Logic.Entities.Cadastro;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Linq;
    using Commons.Util;
    using ProfissionalSistema;

    public class VotacaoConselheiroFederalBusiness : BaseBusiness<VotacaoConselheiroFederal>
    {
        protected IVotacaoConselheiroFederalRepository _repository;
        protected IVotacaoConselheiroFederalRepository repository => _repository ?? (_repository = new VotacaoConselheiroFederalRepository());

        protected ProfissionalSistemaBusiness _profissionalSistemaBusiness;
        protected ProfissionalSistemaBusiness profissionalSistemaBusiness => _profissionalSistemaBusiness ?? (_profissionalSistemaBusiness = new ProfissionalSistemaBusiness());

        public DateTime DataLimitePagamentoAnuidade { get; set; }

        public VotacaoConselheiroFederalBusiness()
        {
        }

        public IQueryable<VotacaoConselheiroFederal> ObterTodos()
        {
            return repository.ObterTodos().OrderBy(x => x.ProfissionalSistema.Nome);
        }

        public VotacaoConselheiroFederal Obter(int id)
        {
            return repository.Obter(x => x.VotacaoConselheiroFederalID == id);
        }

        public void Inserir()
        {
            if (!EstadoValido())
                return;

            EhValido = repository.Inserir(Entidade);
            if (EhValido)
                AdicionarMensagem("Registro inserido com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível inserir o registro!", ETipoMensagem.ERRO);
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
            if (Entidade.ProfissionalSistemaID == 0)
            {
                EhValido = false;
                AdicionarMensagem("Informe o Profissional!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            if (Entidade.Exercicio == 0)
            {
                EhValido = false;
                AdicionarMensagem("Informe o Exercício!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            return EhValido;
        }
    }
}
