namespace Application.Logic.Cadastro.PessoaFisica
{
    using System.Collections.Generic;
    using Architecture;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica;
    using Application.ViewModel.Cadastro.Pessoa;
    using Application.ViewModel.Cadastro.Pessoa.Fisica;
    using global::AutoMapper;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using Domain.Logic.Entities.Cadastro.PF;
    using LinqKit;

    public class ConsultaPessoaFisicaApplication : BasePaginacaoPredicadoApplication<PesquisaPessoaFisicaViewModel, PessoaFisica>, IConsultaPessoaFisicaApplication
    {
        private readonly IPessoaFisicaRepository repository;

        public ConsultaPessoaFisicaApplication(IPessoaFisicaRepository repository)
        {
            this.repository = repository;
        }

        public new PesquisaPessoaFisicaViewModel ConsultarPaginacao(PesquisaPessoaFisicaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Pessoas = Mapper.Map<List<ResultadoPesquisaPessoaFisicaViewModel>>(repository.ObterUtlilizandoPredicadoPaginando(Predicado, $" Nome ASC", viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(PesquisaPessoaFisicaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (!string.IsNullOrEmpty(viewModel.Nome))
                Predicado = Predicado.And(e => e.Nome.Contains(viewModel.Nome));

            viewModel.CpfCnpj = viewModel.CpfCnpj.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.CpfCnpj))
                Predicado = Predicado.And(e => e.CpfCnpj == viewModel.CpfCnpj);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(e => e.SituacaoValorID == (ESituacaoPessoa)viewModel.SituacaoValorID);

            if (!string.IsNullOrEmpty(viewModel.Email))
                Predicado = Predicado.And(e => e.Email.Contains(viewModel.Email));

            //Pessoa do sistema

            var pessoaID = EPessoaRestritaECREA.SISTEMA.ToInt32();

            Predicado = Predicado.And(e => e.PessoaID != pessoaID);
        }
    }
}
