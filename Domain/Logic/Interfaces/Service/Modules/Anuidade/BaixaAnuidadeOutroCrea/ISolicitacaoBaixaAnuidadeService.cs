namespace Domain.Logic.Interfaces.Service.Modules.Anuidade.BaixaAnuidadeOutroCrea
{
    using Architecture;
    using ConstantTypes.Financeiro;
    using Entities.Anuidade.BaixaAnuidadeOutroCrea;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using System;
    using System.Collections.Generic;

    public interface ISolicitacaoBaixaAnuidadeService : IBaseService<SolicitacaoBaixaAnuidade>
    {
        List<SolicitacaoBaixaAnuidadeParcela> MontarParcelas(int quantidadeDeParcelas, DateTime dataDoPrimeiroVencimento, UsuarioLogado usuarioLogado);
        SolicitacaoBaixaAnuidade Obter(int solicitacaoBaixaAnuidadeID);
        SolicitacaoBaixaAnuidade PodeRealizarSolicitacao(ProfissionalSistema profissionalSistema);
        int ObterQuantidadeMaximaDeParcelas(ETipoCriterioCobrancaAnuidade tipoCriterioCobrancaAnuidade);
        SolicitacaoBaixaAnuidade Inserir(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        SolicitacaoBaixaAnuidade PodeInformarPagamentoParcela(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade);
        SolicitacaoBaixaAnuidade InformarPagamentoParcela(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
    }
}