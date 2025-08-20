namespace Domain.Logic.Services.Diaria.Cotacao
{
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.Diaria.Cotacao;
    using Entities.Diaria.Solicitacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;

    public partial class DiariaCotacaoPassagemService
    {
        public DiariaSolicitacao InserirCotacao(Guid id, string descricao, List<Anexo> anexos, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorGuid(id);

            solicitacao.VerificaSePodeInformarCotacaoDePassagens();
            if (!solicitacao.EhValido) return solicitacao;

            using (var transacao = new TransactionScope())
            {
                ValidarEAnexar(solicitacao, anexos, nomeBanco, usuarioLogado);
                if (!solicitacao.EhValido) return solicitacao;

                solicitacao.InformarCotacaoDePassagem(descricao, anexos.Select(x => x.SumarioAnexo).ToList(), usuarioLogado.UsuarioID);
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

        private void ValidarEAnexar(DiariaSolicitacao diariaSolicitacao, List<Anexo> anexos, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            if (anexos == null || !anexos.Any())
            {
                diariaSolicitacao.AdicionarQuebraDeRegra("Informe o(s) anexo(s) da cotação de passagens!");
                return;
            }

            anexos.ForEach(x => x.PreencherCamposNomeChavePrimariaTabela(typeof(DiariaCotacao).FullName, diariaSolicitacao.DiariaCotacaoValidaID ?? 0));
            _anexoService.Inserir(anexos, nomeBanco, usuarioLogado);

            if (anexos.All(x => x.EhValido)) return;

            diariaSolicitacao.AdicionarQuebrasDeRegra(anexos.First(x => !x.EhValido).ObterMensagens());
        }
    }
}