namespace Domain.Logic.Services.Financeiro
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Entities.Financeiro;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.Financeiro;
    using System.Linq;

    public partial class TituloFinanceiroService : BaseService<Titulo>, ITituloFinanceiroService
    {
        private new readonly ITituloFinanceiroRepository repository;
        private readonly ICriterioCobrancaRepository criterioCobrancaRepository;

        public TituloFinanceiroService(ITituloFinanceiroRepository repository, ICriterioCobrancaRepository criterioCobrancaRepository) : base(repository)
        {
            this.repository = repository;
            this.criterioCobrancaRepository = criterioCobrancaRepository;
        }

        public Titulo ObterPorID(int tituloID)
        {
            var titulo = repository.ObterPorID(tituloID);
            if (titulo != null) return titulo;

            titulo = new Titulo();
            titulo.AdicionarQuebraDeRegra("Não foi possível localizar o título financeiro!");
            return titulo;
        }

        public IQueryable<Titulo> ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(int[] exercicios, int? pessoaID = null)
        {
            return repository.ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(exercicios, pessoaID);
        }

        public IQueryable<Titulo> ObterAnuidadesDeRenegociacaoQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(int[] exercicios, int? pessoaID = null)
        {
            return repository.ObterAnuidadesDeRenegociacaoQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(exercicios, pessoaID);
        }

        public IQueryable<Titulo> ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(int[] exercicios, int? pessoaID = null)
        {
            return repository.ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(exercicios, pessoaID);
        }

        public IQueryable<Titulo> ObterAnuidadesDeRenegociacaoQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(int[] exercicios, int? pessoaID = null)
        {
            return repository.ObterAnuidadesDeRenegociacaoQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(exercicios, pessoaID);
        }       
    }
}