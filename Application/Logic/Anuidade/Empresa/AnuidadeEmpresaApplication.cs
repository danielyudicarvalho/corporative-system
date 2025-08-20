namespace Application.Logic.Anuidade.Empresa
{
    using Application.ViewModel.Anuidade.Profissional;
    using Architecture;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Empresa;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade.Empresa;
    using global::AutoMapper;
    using Interfaces.Modules.Anuidade.Empresa;
    using System;
    using System.Collections.Generic;
    using ViewModel.Anuidade.Empresa;
    using ViewModel.Anuidade.Empresa.Visualizar;

    public class AnuidadeEmpresaApplication : BaseApplication<AnuidadeEmpresa>, IAnuidadeEmpresaApplication
    {
        private readonly IAnuidadeEmpresaService _service;
        private readonly IAnuidadeEmpresaRepository _repository;
        private readonly IAnuidadeEmpresaParcelaRepository _repositoryParcela;

        public AnuidadeEmpresaApplication(IAnuidadeEmpresaService service, IAnuidadeEmpresaRepository repository, IAnuidadeEmpresaParcelaRepository repositoryParcela)
        {
            _service = service;
            _repository = repository;
            _repositoryParcela = repositoryParcela;
        }

        public void InserirPorTitulo(Titulo titulo, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado)
        {
            _service.InserirPorTitulo(titulo, tipoAnuidade, usuarioLogado);
        }

        public void ObterPorID(int anuidadeEmpresaID)
        {
            Entidade = _service.ObterPorID(anuidadeEmpresaID);
        }

        public void BaixarManual(BaixaAnuidadeParcelaEmpresaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.BaixarManual(viewModel.TituloID, viewModel.NumeroParcela, viewModel.DataPagamento ?? DateTime.MinValue, viewModel.ValorPago ?? 0, usuarioLogado);
        }

        public void Cancelar(int anuidadeEmpresaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Cancelar(anuidadeEmpresaID, usuarioLogado);
        }

        public AnuidadeEmpresaViewModel Prescrever(int anuidadeEmpresaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Prescrever(anuidadeEmpresaID, usuarioLogado);

            var viewModel = Mapper.Map<AnuidadeEmpresaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            return viewModel;
        }

        public void AtualizarAnuidadeParcelaBaixadaAutomatica(AnuidadeEmpresaParcela anuidadeEmpresaParcela, UsuarioLogado usuarioLogado)
        {
            _service.AtualizarAnuidadeParcelaBaixadaAutomatica(anuidadeEmpresaParcela, usuarioLogado);
        }

        public void AtualizarParaNovoBoleto(AnuidadeEmpresaParcela anuidadeEmpresaParcela, UsuarioLogado usuarioLogado)
        {
            _service.AtualizarParaNovoBoleto(anuidadeEmpresaParcela, usuarioLogado);
        }

        public void AtualizarInserirParcelasAposParcelamentoDeAnuidade(Titulo titulo, UsuarioLogado usuarioLogado)
        {
            _service.InserirParcelasDeAnuidade(titulo, usuarioLogado);
        }

        public IEnumerable<AnuidadeEmpresaViewModel> ObterAnuidadesAtivaPorEmpresaID(int empresaSistemaID)
        {
            return Mapper.Map<IEnumerable<AnuidadeEmpresaViewModel>>(_repository.ObterAnuidadesAtivaPorEmpresaID(empresaSistemaID));
        }

        public IEnumerable<VisualizarAnuidadeEmpresaViewModel> ObterAnuidadesAtivaPorEmpresaIDParaVisualizacao(int empresaSistemaID)
        {
            return Mapper.Map<IEnumerable<VisualizarAnuidadeEmpresaViewModel>>(_repository.ObterAnuidadesAtivaPorEmpresaID(empresaSistemaID));
        }

        public IEnumerable<AnuidadeEmpresaParcela> ObterParcelasSemDataDePagamentoQueJaForamBaixadas()
        {
            return _repositoryParcela.ObterParcelasSemPagamentoAutomaticoQueJaForamBaixadas();
        }

        public IEnumerable<AnuidadeEmpresaParcela> ObterParcelasCujoBoletoTenhaSidoSubstituidoOuCancelado()
        {
            return _repositoryParcela.ObterParcelasCujoBoletoTenhaSidoSubstituidoOuCancelado();
        }

        public void AtualizarAnuidadeParcelaBaixadaAutomatica(Action<int, bool, string> processamentoAnuidadeParcelaEmpresa, UsuarioLogado usuarioLogado)
        {
            _service.AtualizarAnuidadeParcelaBaixadaAutomatica(processamentoAnuidadeParcelaEmpresa, usuarioLogado);
        }

        public void AtualizarAnuidadeParcelaBaixadaAutomatica(int empresaSistemaID, UsuarioLogado usuarioLogado)
        {
           Entidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(empresaSistemaID, usuarioLogado);
        }

        public AnuidadeEmpresaParcela ObterParcelaPorID(int anuidadeEmpresaParcelaID)
        {
            return _repositoryParcela.ObterPorID(anuidadeEmpresaParcelaID);
        }

        public List<AnuidadeEmpresa> ObterAnuidadesComTituloRenegociacaoParaCancelamento(DateTime dataLimite)
        {
            return _repository.ObterAnuidadesComTituloRenegociacaoParaCancelamento(dataLimite);
        }
       
    }
}