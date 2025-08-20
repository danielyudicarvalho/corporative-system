namespace Application.Logic.Financeiro.Boleto
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro.Boleto;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using global::AutoMapper;
    using Interfaces.Modules.Financeiro.Boleto;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Financeiro.Boleto.ConsultaPublica;
    using static System.DateTime;

    public class ConsultaPublicaBoletoApplication : BasePaginacaoPredicadoApplication<ConsultaPublicaBoletoViewModel, Boleto>, IConsultaPublicaBoletoApplication
    {
        private readonly IBoletoRepository _repository;

        public ConsultaPublicaBoletoApplication(IBoletoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaPublicaBoletoViewModel ConsultarPaginacao(ConsultaPublicaBoletoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel.EstadoValido();
            if (!viewModel.EhValido) return viewModel;

            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Boletos = Mapper.Map<List<ResultadoConsultaPublicaBoletoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.BoletoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaPublicaBoletoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(b => b.SituacaoValorID == ESituacaoBoleto.PENDENTE && b.DataVencimento >= Today && !b.BloqueiaImpressaoManutencao);

            viewModel.CpfCnpj = viewModel.CpfCnpj.RemoveMascara();
            Predicado = Predicado.And(b => b.PagadorPessoa.CpfCnpj.Equals(viewModel.CpfCnpj) || b.PessoaCorresponsavelID.HasValue && b.Corresponsavel.CpfCnpj.Equals(viewModel.CpfCnpj));
        }
    }
}