namespace Domain.Logic.Services.Diaria.Solicitacao
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Diaria;
    using Entities.Diaria.Solicitacao;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    public partial class DiariaSolicitacaoService
    {
        public DiariaSolicitacao Autorizar(List<DiariaSolicitacao> diarias, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var solicitacaoRetorno = new DiariaSolicitacao();
            var autorizador = _diariaAutorizadorService.VerificaSeUsuarioLogadoPodeAutorizarDiaria(usuarioLogado);
            if (!autorizador.EhValido)
            {
                solicitacaoRetorno.AdicionarQuebrasDeRegra(autorizador.ObterMensagens());
                return solicitacaoRetorno;
            }

            if (diarias.Count == 1)
            {
                var diaria = diarias.First();
                diaria = Autorizar(diaria, autorizador, nomeBanco, usuarioLogado);
                return diaria;
            }

            while (diarias.Any())
            {
                var diaria = diarias.First();
                diarias.Remove(diaria);

                diaria = Autorizar(diaria, autorizador, nomeBanco, usuarioLogado);
                solicitacaoRetorno.AdicionarQuebrasDeRegra(diaria.ObterMensagens());
            }

            return solicitacaoRetorno;
        }

        public DiariaSolicitacao Autorizar(DiariaSolicitacao diaria, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var autorizador = _diariaAutorizadorService.VerificaSeUsuarioLogadoPodeAutorizarDiaria(usuarioLogado);
            if (autorizador.EhValido) return Autorizar(diaria, autorizador, nomeBanco, usuarioLogado);

            diaria.AdicionarQuebrasDeRegra(autorizador.ObterMensagens());
            return diaria;
        }

        public DiariaSolicitacao Indeferir(DiariaSolicitacao indeferimentoSolicitacao, UsuarioLogado usuarioLogado)
        {
            var autorizador = _diariaAutorizadorService.VerificaSeUsuarioLogadoPodeAutorizarDiaria(usuarioLogado);
            if (!autorizador.EhValido)
            {
                indeferimentoSolicitacao.AdicionarQuebrasDeRegra(autorizador.ObterMensagens());
                return indeferimentoSolicitacao;
            }

            var solicitacao = ObterPorID(indeferimentoSolicitacao.DiariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.Indeferir(indeferimentoSolicitacao, usuarioLogado.UsuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            AtualizarBD(solicitacao);
            return solicitacao;
        }

        private DiariaSolicitacao Autorizar(DiariaSolicitacao solicitacaoTela, DiariaAutorizador autorizador, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorID(solicitacaoTela.DiariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            using (var transacao = new TransactionScope())
            {
                solicitacaoTela.Anexo.PreencherCamposNomeChavePrimariaTabela(typeof(DiariaSolicitacao).FullName, solicitacao.DiariaSolicitacaoID);
                _anexoService.Inserir(solicitacaoTela.Anexo, nomeBanco, usuarioLogado);
                if (!solicitacaoTela.Anexo.EhValido)
                {
                    solicitacao.AdicionarQuebrasDeRegra(solicitacaoTela.Anexo.ObterMensagens());
                    return solicitacao;
                }

                solicitacao.Autorizar(autorizador, solicitacaoTela.Anexo.SumarioAnexo?.SumarioAnexoID ?? 0, solicitacaoTela.JustificativaAutorizacao, usuarioLogado.UsuarioID);
                if (!solicitacao.EhValido) return solicitacao;

                AtualizarBD(solicitacao);
                if (solicitacao.EhValido) transacao.Complete();
            }

            return solicitacao;
        }
        private void AtualizarBD(DiariaSolicitacao solicitacaoBD)
        {
            if (_repository.Atualizar(solicitacaoBD))
                solicitacaoBD.AdicionarMensagemDeSucesso($"Solicitação {solicitacaoBD.Protocolo?.ProtocoloFormatado} {solicitacaoBD.SituacaoValorID.Descricao()} com sucesso!");
            else
                solicitacaoBD.AdicionarQuebraDeRegra($"Não foi possível {solicitacaoBD.SituacaoValorID.Descricao()} a Solicitação {solicitacaoBD.Protocolo?.ProtocoloFormatado}!");
        }
    }
}