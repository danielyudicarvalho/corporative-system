namespace Application.Interfaces.Modules.Anuidade.Empresa
{
    using Application.ViewModel.Anuidade.Profissional;
    using Architecture;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro;
    using System;
    using System.Collections.Generic;
    using ViewModel.Anuidade.Empresa;
    using ViewModel.Anuidade.Empresa.Visualizar;

    public interface IAnuidadeEmpresaApplication : IBaseApplication<AnuidadeEmpresa>
    {
        void InserirPorTitulo(Titulo titulo, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado);
        void ObterPorID(int id);
        void BaixarManual(BaixaAnuidadeParcelaEmpresaViewModel viewModel, UsuarioLogado usuarioLogado);
        void Cancelar(int anuidadeEmpresaID, UsuarioLogado usuarioLogado);
        AnuidadeEmpresaViewModel Prescrever(int anuidadeEmpresaID, UsuarioLogado usuarioLogado);
        void AtualizarAnuidadeParcelaBaixadaAutomatica(AnuidadeEmpresaParcela anuidadeEmpresaParcela, UsuarioLogado usuarioLogado);
        void AtualizarParaNovoBoleto(AnuidadeEmpresaParcela anuidadeEmpresaParcela, UsuarioLogado usuarioLogado);
        void AtualizarInserirParcelasAposParcelamentoDeAnuidade(Titulo titulo, UsuarioLogado usuarioLogado);
        IEnumerable<AnuidadeEmpresaViewModel> ObterAnuidadesAtivaPorEmpresaID(int empresaSistemaID);
        IEnumerable<VisualizarAnuidadeEmpresaViewModel> ObterAnuidadesAtivaPorEmpresaIDParaVisualizacao(int empresaSistemaID);
        IEnumerable<AnuidadeEmpresaParcela> ObterParcelasSemDataDePagamentoQueJaForamBaixadas();
        IEnumerable<AnuidadeEmpresaParcela> ObterParcelasCujoBoletoTenhaSidoSubstituidoOuCancelado();
        void AtualizarAnuidadeParcelaBaixadaAutomatica(Action<int, bool, string> processamentoAnuidadeParcelaEmpresa, UsuarioLogado usuarioLogado);
        void AtualizarAnuidadeParcelaBaixadaAutomatica(int empresaSistemaID, UsuarioLogado usuarioLogado);
        AnuidadeEmpresaParcela ObterParcelaPorID(int anuidadeEmpresaParcelaID);
        List<AnuidadeEmpresa> ObterAnuidadesComTituloRenegociacaoParaCancelamento(DateTime dataLimite);
    }
}