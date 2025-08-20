namespace Application.Logic.Financeiro.TituloFinanceiro
{
    using Application.ViewModel.Financeiro.TitulosReceber;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro;
    using global::AutoMapper;
    using Interfaces.Modules.Financeiro.TituloFinanceiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Financeiro.TitulosReceber.Visualizar;

    public class TituloFinanceiroApplication : BaseApplication<Titulo>, ITituloFinanceiroApplication
    {
        private readonly ITituloFinanceiroService _service;
        private readonly ITituloFinanceiroRepository _repository;

        public TituloFinanceiroApplication(ITituloFinanceiroService service, ITituloFinanceiroRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        public void ObterPorID(int tituloID)
        {
            Entidade = _service.ObterPorID(tituloID);
        }

        public IQueryable<Titulo> ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(int[] exercicios, int? pessoaID = null)
        {
            return _service.ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(exercicios, pessoaID);
        }

        public IQueryable<Titulo> ObterAnuidadesDeRenegociacaoQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(int[] exercicios, int? pessoaID = null)
        {
            return _service.ObterAnuidadesDeRenegociacaoQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(exercicios, pessoaID);
        }

        public IQueryable<Titulo> ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(int[] exercicios, int? pessoaID = null)
        {
            return _service.ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(exercicios, pessoaID);
        }

        public IQueryable<Titulo> ObterAnuidadesDeRenegociacaoQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(int[] exercicios, int? pessoaID = null)
        {
            return _service.ObterAnuidadesDeRenegociacaoQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(exercicios, pessoaID);
        }

        public bool InserirEmLote(IList<Titulo> titulos)
        {
            return _repository.InserirEmLote(titulos);
        }

        public VisualizarTituloFinanceiroViewModel ObterParaVisualizar(int tituloID)
        {
            Entidade = _service.ObterPorID(tituloID);

            var viewModel = Mapper.Map<VisualizarTituloFinanceiroViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public TituloManualViewModel MontarTituloManual(TituloManualViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.MontarTituloManual(viewModel.PagadorPessoaID, viewModel.TipoCriterioCobrancaID, viewModel.QuantidadeParcelas, viewModel.DataVencimento ?? DateTime.MinValue, viewModel.Valor, viewModel.FaixaCriterioCobrancaID, viewModel.MensagemBoleto, usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            viewModel.Parcelas = Mapper.Map<List<ParcelaTituloManualViewModel>>(Entidade.Guias);

            return viewModel;
        }

        public TituloManualViewModel Inserir(TituloManualViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade =_service.Inserir(viewModel.PagadorPessoaID, viewModel.TipoCriterioCobrancaID, viewModel.QuantidadeParcelas, viewModel.DataVencimento ?? DateTime.MinValue, viewModel.Valor, viewModel.FaixaCriterioCobrancaID, viewModel.MensagemBoleto, usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            viewModel.Parcelas = Mapper.Map<List<ParcelaTituloManualViewModel>>(Entidade.Guias);

            return viewModel;

        }
    }
}