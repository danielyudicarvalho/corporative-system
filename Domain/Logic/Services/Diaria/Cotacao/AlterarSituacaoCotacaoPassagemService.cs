namespace Domain.Logic.Services.Diaria.Cotacao
{
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.Diaria.Cotacao;
    using Entities.Diaria.Solicitacao;
    using System;
    using System.Linq;
    using System.Transactions;

    public partial class DiariaCotacaoPassagemService
    {
        public DiariaSolicitacao AlterarSituacao(Guid id, DiariaCotacao cotacao, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorGuid(id);
            if (!solicitacao.EhValido) return solicitacao;

            using (var transacao = new TransactionScope())
            {
                ValidarEAnexarEticket(solicitacao, cotacao, nomeBanco, usuarioLogado);
                if (!solicitacao.EhValido) return solicitacao;

                solicitacao.AlterarSituacaoCotacaoDePassagem(cotacao, usuarioLogado.UsuarioID);
                if (!solicitacao.EhValido) return solicitacao;

                if (_repository.Atualizar(solicitacao))
                {
                    solicitacao.AdicionarMensagemDeSucesso("Cotação de passagens realizada com sucesso!");
                    transacao.Complete();
                }
                else
                    solicitacao.AdicionarQuebraDeRegra("Não foi possível salvar a cotação de passagens!");
            }

            return solicitacao;
        }

        private void ValidarEAnexarEticket(DiariaSolicitacao diariaSolicitacao, DiariaCotacao cotacao, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            if (cotacao.SituacaoValorID != ESituacaoDiariaCotacao.PASSAGEM_EMITIDA) return;

            if (!cotacao.Passagens.Any() || cotacao.Passagens.Any(x => x.AnexoPassagem == null))
            {
                diariaSolicitacao.AdicionarQuebraDeRegra("Informe o(s) anexo(s) da(s) passagens!");
                return;
            }

            cotacao.Passagens.Select(x => x.AnexoPassagem).ToList().ForEach(x => x.PreencherCamposNomeChavePrimariaTabela(typeof(DiariaCotacao).FullName, diariaSolicitacao.DiariaCotacaoValidaID ?? 0));
            _anexoService.Inserir(cotacao.Passagens.Select(x => x.AnexoPassagem).ToList(), nomeBanco, usuarioLogado);

            if (cotacao.Passagens.Select(x => x.AnexoPassagem).ToList().All(x => x.EhValido))
            {
                cotacao.Passagens.ToList().ForEach(t => t.SumarioAnexoID = t.AnexoPassagem?.SumarioAnexo?.SumarioAnexoID);
                return;
            }

            diariaSolicitacao.AdicionarQuebrasDeRegra(cotacao.Passagens.Select(x => x.AnexoPassagem).First(x => !x.EhValido).ObterMensagens());
        }
    }
}