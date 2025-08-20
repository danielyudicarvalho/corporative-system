namespace Domain.Logic.Services.Diaria.Cotacao
{
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.Diaria.Cotacao;
    using Entities.Diaria.Solicitacao;
    using System;

    public partial class DiariaCotacaoPassagemService
    {
        public DiariaSolicitacao ObterParaEscolherPassagem(Guid codigo)
        {
            var solicitacao = ObterPorGuid(codigo);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.VerificaSePodeEscolherPassagem();
            return solicitacao;
        }

        public DiariaSolicitacao EscolherPassagem(Guid codigo, DiariaCotacao cotacao, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorGuid(codigo);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.EscolherPassagem(cotacao, usuarioLogado.UsuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            var retornoParaCotacao = solicitacao.DiariaCotacaoValida.SituacaoValorID == ESituacaoDiariaCotacao.AGUARDANDO_COTAÇÃO;
            if (_repository.Atualizar(solicitacao))
                solicitacao.AdicionarMensagemDeSucesso(!retornoParaCotacao ? "Escolha de passagem realizada com sucesso!" : "O retorno para a cotação foi realizado com sucesso!");
            else
                solicitacao.AdicionarQuebraDeRegra(!retornoParaCotacao ? "Não foi possível realizar a escolha da passagem!" : "Não foi possível retornar para a cotação!");

            return solicitacao;
        }
    }
}