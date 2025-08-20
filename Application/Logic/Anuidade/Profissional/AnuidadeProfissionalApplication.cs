namespace Application.Logic.Anuidade.Profissional
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Galera.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Profissional;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade.Profissional;
    using global::AutoMapper;
    using Interfaces.Modules.Anuidade.Profissional;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Anuidade.Profissional;
    using ViewModel.Anuidade.Profissional.Visualizar;

    public class AnuidadeProfissionalApplication : BaseApplication<AnuidadeProfissional>, IAnuidadeProfissionalApplication
    {
        private readonly IAnuidadeProfissionalService _service;
        private readonly IAnuidadeProfissionalRepository _repository;
        private readonly IAnuidadeProfissionalParcelaRepository _repositoryParcela;

        public AnuidadeProfissionalApplication(IAnuidadeProfissionalService service, IAnuidadeProfissionalRepository repository, IAnuidadeProfissionalParcelaRepository repositoryParcela)
        {
            _service = service;
            _repository = repository;
            _repositoryParcela = repositoryParcela;
        }

        public void ObterPorID(int anuidadeProfissionalID)
        {
            Entidade = _service.ObterPorID(anuidadeProfissionalID);
        }

        public AnuidadeProfissionalParcela ObterParcelaPorID(int anuidadeProfissionalParcelaID)
        {
            return _repositoryParcela.ObterPorID(anuidadeProfissionalParcelaID);
        }

        public IEnumerable<VisualizarAnuidadeProfissionalViewModel> ObterAnuidadesAtivasNaoRecebidasPorProfissionalID(int profissionalID)
        {
            return Mapper.Map<IEnumerable<VisualizarAnuidadeProfissionalViewModel>>(_repository.ObterAnuidadesAtivasNaoRecebidasPorProfissionalID(profissionalID));
        }

        public IEnumerable<AnuidadeProfissionalParcela> ObterParcelasSemDataDePagamentoQueJaForamBaixadas()
        {
            return _repositoryParcela.ObterParcelasSemPagamentoAutomaticoQueJaForamBaixadas();
        }

        public IEnumerable<AnuidadeProfissionalParcela> ObterParcelasCujoBoletoTenhaSidoSubstituidoOuCancelado()
        {
            return _repositoryParcela.ObterParcelasCujoBoletoTenhaSidoSubstituidoOuCancelado();
        }

        public IEnumerable<AnuidadeProfissionalViewModel> ObterAnuidadesAtivaPorProfissionalID(int profissionalID)
        {
            return Mapper.Map<IEnumerable<AnuidadeProfissionalViewModel>>(_repository.ObterAnuidadesAtivaPorProfissionalID(profissionalID));
        }

        public void AtualizarAnuidadeEnviadaAoConfea(int anuidadeProfissionalID, ESituacaoPagamento situacaoPagamentoValorID, string mensagem, UsuarioLogado usuarioLogado)
        {
            _service.AtualizarAnuidadeEnviadaAoConfea(anuidadeProfissionalID, situacaoPagamentoValorID, mensagem, usuarioLogado);
        }

        public void InserirAnuidadeQuitadaRecebidaDoConfea(List<AnuidadeProfissional> anuidadesDoConfea, ProfissionalSistema profissionalSistema, UsuarioLogado usuarioLogado)
        {
            _service.InserirAnuidadeQuitadaRecebidaDoConfea(anuidadesDoConfea, profissionalSistema, usuarioLogado);
        }

        public void AtualizarParaNovoBoleto(AnuidadeProfissionalParcela anuidadeProfissionalParcela, UsuarioLogado usuarioLogado)
        {
            _service.AtualizarParaNovoBoleto(anuidadeProfissionalParcela, usuarioLogado);
        }

        public void AtualizarInserirParcelasAposParcelamentoDeAnuidade(Titulo titulo, UsuarioLogado usuarioLogado)
        {
            _service.InserirParcelasDeAnuidade(titulo, usuarioLogado);
        }

        public void AtualizarAnuidadeParcelaBaixadaAutomatica(AnuidadeProfissionalParcela anuidadeProfissionalParcela, UsuarioLogado usuarioLogado)
        {
            _service.AtualizarAnuidadeParcelaBaixadaAutomatica(anuidadeProfissionalParcela, usuarioLogado);
        }

        public void AtualizarParcelaEnviadaAoConfea(int anuidadeProfissionalParcelaID, string mensagem, UsuarioLogado usuarioLogado)
        {
            _service.AtualizarParcelaEnviadaAoConfea(anuidadeProfissionalParcelaID, mensagem, usuarioLogado);
        }

        public void AtualizarAnuidadeParcelaBaixadaAutomatica(int profissionalSistemaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AtualizarAnuidadeParcelaBaixadaAutomatica(profissionalSistemaID, usuarioLogado);
        }

        public void AtualizarAnuidadeParcelaBaixadaAutomatica(Action<int, bool, string> processamentoAnuidadeParcelaProfissional, UsuarioLogado usuarioLogado)
        {
            _service.AtualizarAnuidadeParcelaBaixadaAutomatica(processamentoAnuidadeParcelaProfissional, usuarioLogado);
        }

        public List<AnuidadeProfissional> ObterAnuidadesCancelamentoComTituloRenegociacaoParaCancelamento(DateTime dataLimite)
        {
            return _repository.ObterAnuidadesCancelamentoComTituloRenegociacaoParaCancelamento(dataLimite);
        }

        public void InserirLogTransmissaoAnuidadeNaoEnviadaAoConfea(int anuidadeProfissionalID, string mensagem, UsuarioLogado usuarioLogado)
        {
            _service.InserirLogTransmissaoAnuidadeNaoEnviadaAoConfea(anuidadeProfissionalID, mensagem, usuarioLogado);
        }

        public void InserirLogTransmissaoAnuidadeParcelaNaoEnviadaAoConfea(int anuidadeProfissionalParcelaID, string mensagem, UsuarioLogado usuarioLogado)
        {
            _service.InserirLogTransmissaoAnuidadeParcelaNaoEnviadaAoConfea(anuidadeProfissionalParcelaID, mensagem, usuarioLogado);
        }

        public void InserirPorTitulo(Titulo titulo, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado)
        {
            _service.InserirPorTitulo(titulo, tipoAnuidade, usuarioLogado);
        }

        public void AtualizarAnuidadeEParcelas(Titulo anuidadeExercicio, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado)
        {
            _service.AtualizarAnuidadeEParcelas(anuidadeExercicio, tipoAnuidade, usuarioLogado);
        }

        public void Cancelar(int anuidadeProfissionalID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Cancelar(anuidadeProfissionalID, usuarioLogado);
        }
        public AnuidadeProfissionalViewModel Prescrever(int anuidadeProfissionalID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Prescrever(anuidadeProfissionalID, usuarioLogado);

            var viewModel = Mapper.Map<AnuidadeProfissionalViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            return viewModel;
        }

        public void InserirAnuidadeEmAbertoSistemaLegado(Titulo titulo, int ano, List<BoletoGaleraPoco> boletos, UsuarioLogado usuarioLogado)
        {
            _service.InserirAnuidadeEmAbertoSistemaLegado(titulo, ano, boletos, usuarioLogado);
        }

        public void MontarAnuidadeAutomaticaDivida(Titulo titulo, int ano, UsuarioLogado usuarioLogado)
        {
            _service.MontarDivida(titulo, ano, usuarioLogado);
        }

        public List<AnuidadeProfissional> MontarAnuidades(Titulo titulo, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado)
        {
            return _service.MontarAnuidades(titulo, tipoAnuidade, usuarioLogado);
        }

        public DateTime? ObterDataDePagamentoParaRenovacaoDoTerco(ProfissionalSistema profissionalSistema, int exercicio)
        {
            return _service.ObterDataDePagamentoParaRenovacaoDoTerco(profissionalSistema, exercicio);
        }

        public void BaixarManual(BaixaAnuidadeParcelaProfissionalViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.BaixarManual(viewModel.TituloID, viewModel.NumeroParcela, viewModel.DataPagamento ?? DateTime.MinValue, viewModel.ValorPago ?? 0, usuarioLogado);
        }

        public List<AnuidadeProfissionalParcela> ObterParcelasQueDevemSerEnviadasAoConfea(int profissionalSistemaID, bool ignorarLog)
        {
            return _repositoryParcela.ObterParcelasQueDevemSerEnviadasAoConfea(profissionalSistemaID, ignorarLog).ToList();
        }

        public List<AnuidadeProfissional> ObterAnuidadesNaoEnviadasAoConfeaComLimiteDeRegistros(int totalDeRegistros)
        {
            return _repository.ObterAnuidadesNaoEnviadasAoConfeaComLimiteDeRegistros(totalDeRegistros).ToList();
        }

        public List<AnuidadeProfissional> ObterAnuidadesNaoEnviadasAoConfeaPorProfissional(int profissionalSistemaID)
        {
            return _repository.ObterAnuidadesNaoEnviadasAoConfeaPorProfissional(profissionalSistemaID).ToList();
        }

       
    }
}