namespace Application.Interfaces.Modules.Anuidade.BaixaAnuidadeOutroCrea
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System;
    using System.Collections.Generic;
    using ViewModel.Anuidade.BaixaAnuidadeOutroCrea;

    public interface ISolicitacaoBaixaAnuidadeApplication : IBaseApplication<SolicitacaoBaixaAnuidade>
    {
        List<SolicitacaoBaixaAnuidadeParcelaViewModel> MontarParcelas(int quantidadeDeParcelas, DateTime dataDoPrimeiroVencimento, UsuarioLogado usuarioLogado);
        void Obter(int solicitacaoBaixaAnuidadeID);
        void PodeRealizarSolicitacao(ProfissionalSistema profissionalSistema, UsuarioLogado usuarioLogado);
        void Inserir(InserirSolicitacaoBaixaAnuidadeViewModel vm, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        int ObterQuantidadeMaximaDeParcelas(ETipoCriterioCobrancaAnuidade tipoCriterioCobrancaAnuidade);
        void PodeInformarPagamentoParcela(UsuarioLogado usuarioLogado);
        void InformarPagamentoParcela(InformarPagamentoParcelaViewModel vm, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        void PodeDeferirOuIndeferirParcelasDaSolicitacao(UsuarioLogado usuarioLogado);
        void DeferirOuIndeferirParcelasDaSolicitacao(AprovarSolicitacaoBaixaAnuidadeViewModel vm, UsuarioLogado usuarioLogado);
    }
}