namespace Application.Logic.Cadastro.Pessoa.Simplificada
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro.Pessoa.Simplificada;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Cadastro.Pessoa.Simplificada;

    public class ConsultaPessoaSimplificadaApplication : BasePaginacaoPredicadoApplication<ConsultaPessoaSimplificadaViewModel, Pessoa>, IConsultaPessoaSimplificadaApplication
    {
        private readonly IPessoaRepository _repository;

        public ConsultaPessoaSimplificadaApplication(IPessoaRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaPessoaSimplificadaViewModel ConsultarPaginacao(ConsultaPessoaSimplificadaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Pessoas = Mapper.Map<List<ResultadoConsultaPessoaSimplificadaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.Nome, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaPessoaSimplificadaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            viewModel.CpfCnpj = viewModel.CpfCnpj.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpj))
                Predicado = Predicado.And(x => x.CpfCnpj.Equals(viewModel.CpfCnpj));

            if (!string.IsNullOrWhiteSpace(viewModel.Nome))
                Predicado = Predicado.And(x => x.Nome.Contains(viewModel.Nome));

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoValorID == viewModel.SituacaoValorID);

            if (!string.IsNullOrWhiteSpace(viewModel.Email))
                Predicado = Predicado.And(x => x.Email.Contains(viewModel.Email));
        }
    }
}