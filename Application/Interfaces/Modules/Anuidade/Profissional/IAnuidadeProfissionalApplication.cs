namespace Application.Interfaces.Modules.Anuidade.Profissional
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Galera.Financeiro;
    using System;
    using System.Collections.Generic;
    using ViewModel.Anuidade.Profissional;
    using ViewModel.Anuidade.Profissional.Visualizar;

    public interface IAnuidadeProfissionalApplication : IBaseApplication<AnuidadeProfissional>
    {
        void ObterPorID(int anuidadeProfissionalID);
        AnuidadeProfissionalParcela ObterParcelaPorID(int anuidadeProfissionalParcelaID);
        IEnumerable<AnuidadeProfissionalViewModel> ObterAnuidadesAtivaPorProfissionalID(int profissionalID);
        List<AnuidadeProfissionalParcela> ObterParcelasQueDevemSerEnviadasAoConfea(int profissionalSistemaID, bool ignorarLog = false);
        List<AnuidadeProfissional> ObterAnuidadesNaoEnviadasAoConfeaComLimiteDeRegistros(int totalDeRegistros);
        List<AnuidadeProfissional> ObterAnuidadesNaoEnviadasAoConfeaPorProfissional(int profissionalSistemaID);
        IEnumerable<VisualizarAnuidadeProfissionalViewModel> ObterAnuidadesAtivasNaoRecebidasPorProfissionalID(int profissionalID);
        IEnumerable<AnuidadeProfissionalParcela> ObterParcelasSemDataDePagamentoQueJaForamBaixadas();
        IEnumerable<AnuidadeProfissionalParcela> ObterParcelasCujoBoletoTenhaSidoSubstituidoOuCancelado();
        void BaixarManual(BaixaAnuidadeParcelaProfissionalViewModel viewModel, UsuarioLogado usuarioLogado);
        void InserirPorTitulo(Titulo titulo, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado);
        void AtualizarAnuidadeEParcelas(Titulo anuidadeExercicio, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado);
        void Cancelar(int anuidadeProfissionalID, UsuarioLogado usuarioLogado);
        AnuidadeProfissionalViewModel Prescrever(int anuidadeProfissionalID, UsuarioLogado usuarioLogado);
        void InserirAnuidadeEmAbertoSistemaLegado(Titulo titulo, int ano, List<BoletoGaleraPoco> boletos, UsuarioLogado usuarioLogado);
        void MontarAnuidadeAutomaticaDivida(Titulo titulo, int ano, UsuarioLogado usuarioLogado);
        List<AnuidadeProfissional> MontarAnuidades(Titulo titulo, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado);
        DateTime? ObterDataDePagamentoParaRenovacaoDoTerco(ProfissionalSistema profissionalSistema, int exercicio);
        void AtualizarAnuidadeEnviadaAoConfea(int anuidadeProfissionalID, ESituacaoPagamento situacaoPagamentoValorID, string mensagem, UsuarioLogado usuarioLogado);
        void InserirAnuidadeQuitadaRecebidaDoConfea(List<AnuidadeProfissional> anuidadesDoConfea, ProfissionalSistema profissionalSistema, UsuarioLogado usuarioLogado);
        void AtualizarParaNovoBoleto(AnuidadeProfissionalParcela anuidadeProfissionalParcela, UsuarioLogado usuarioLogado);
        void AtualizarInserirParcelasAposParcelamentoDeAnuidade(Titulo titulo, UsuarioLogado usuarioLogado);
        void AtualizarAnuidadeParcelaBaixadaAutomatica(AnuidadeProfissionalParcela anuidadeProfissionalParcela, UsuarioLogado usuarioLogado);
        void AtualizarParcelaEnviadaAoConfea(int anuidadeProfissionalParcelaID, string mensagem, UsuarioLogado usuarioLogado);
        void AtualizarAnuidadeParcelaBaixadaAutomatica(int profissionalSistemaID, UsuarioLogado usuarioLogado);
        void AtualizarAnuidadeParcelaBaixadaAutomatica(Action<int, bool, string> processamentoAnuidadeParcelaProfissional, UsuarioLogado usuarioLogado);
        List<AnuidadeProfissional> ObterAnuidadesCancelamentoComTituloRenegociacaoParaCancelamento(DateTime dataLimite);
        void InserirLogTransmissaoAnuidadeNaoEnviadaAoConfea(int anuidadeProfissionalID, string mensagem, UsuarioLogado usuarioLogado);
        void InserirLogTransmissaoAnuidadeParcelaNaoEnviadaAoConfea(int anuidadeProfissionalParcelaID, string mensagem, UsuarioLogado usuarioLogado);
    }
}