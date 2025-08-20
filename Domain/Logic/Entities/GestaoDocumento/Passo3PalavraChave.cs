namespace Domain.Logic.Entities.GestaoDocumento
{
    using ConstantTypes;
    using System.Linq;

    public partial class GeDoc
    {
        public void AdicionarPalavraChave(GeDocPalavraChave palavraChave, int usuarioID)
        {
            VerificaSeEstaComSituacao(new[] { ESituacaoGeDoc.PENDENTE, ESituacaoGeDoc.EM_ANÁLISE, ESituacaoGeDoc.ATIVO });
            if (!EhValido) return;

            var palavra = new GeDocPalavra(palavraChave, usuarioID);
            palavra.EstadoValido();
            if (palavra.EhValido)
            {
                VerificaSePossuiPalavraChaveAtiva(palavraChave);
                if (!EhValido) return;

                Palavras.Add(palavra);
                return;
            }

            AdicionarQuebrasDeRegra(palavra.ObterMensagens());
        }

        public void MarcarPalavraChaveParaSerCancelada(int geDocPalavraChaveID, int usuarioID)
        {
            VerificaSeEstaComSituacao(new[] { ESituacaoGeDoc.PENDENTE, ESituacaoGeDoc.EM_ANÁLISE, ESituacaoGeDoc.ATIVO });
            if (!EhValido) return;

            var palavra = PalavrasValidas.FirstOrDefault(n => n.GeDocPalavraChaveID == geDocPalavraChaveID);
            if (palavra == null)
            {
                AdicionarQuebraDeRegra("Não existe palavra ativa!");
                return;
            }

            palavra.MarcarParaSerCancelada(usuarioID);
            if (palavra.EhValido) return;

            AdicionarQuebrasDeRegra(palavra.ObterMensagens());
        }

        public void InformarPalavraChave(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoGeDoc.PENDENTE);
            if (!EhValido) return;

            InformarPalavraChaveOuAlterarPalavraChave(EAcaoGeDoc.Passo_3________Palavra_Chave, usuarioID);
        }

        public void AlterarPalavraChave(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoGeDoc.ATIVO);
            if (!EhValido) return;

            InformarPalavraChaveOuAlterarPalavraChave(EAcaoGeDoc.Alteração_Palavra_Chave, usuarioID);
        }

        private void VerificaSePossuiPalavraChaveAtiva(GeDocPalavraChave palavraChave)
        {
            if (PalavrasValidas.All(p => p.GeDocPalavraChaveID != palavraChave.GeDocPalavraChaveID)) return;

            AdicionarQuebraDeRegra($"A palavra chave {palavraChave} já foi adicionada!");
        }
        private void CancelarPalavrasMarcadasParaSerCanceladas(int usuarioID)
        {
            foreach (var palavra in Palavras.Where(a => a.Cancelada && new[] { ESituacaoGeDocPalavra.PENDENTE, ESituacaoGeDocPalavra.ATIVA }.Contains(a.SituacaoValorID)))
            {
                palavra.Cancelar(usuarioID);
                if (palavra.EhValido) continue;

                AdicionarQuebrasDeRegra(palavra.ObterMensagens());
            }
        }
        private void AtivarPalavrasPendentesNaoCanceladas(int usuarioID)
        {
            foreach (var palavra in Palavras.Where(r => r.SituacaoValorID == ESituacaoGeDocPalavra.PENDENTE && !r.Cancelada))
            {
                palavra.Ativar(usuarioID);
                if (palavra.EhValido) continue;

                AdicionarQuebrasDeRegra(palavra.ObterMensagens());
            }
        }
        private void EstadoValidoPalavras()
        {
            foreach (var palavra in PalavrasAtivas)
            {
                palavra.EstadoValido();
                if (palavra.EhValido) continue;

                AdicionarQuebrasDeRegra(palavra.ObterMensagens());
            }
        }
        private void InformarPalavraChaveOuAlterarPalavraChave(EAcaoGeDoc acaoValorID, int usuarioID)
        {
            CancelarPalavrasMarcadasParaSerCanceladas(usuarioID);
            if (!EhValido) return;

            AtivarPalavrasPendentesNaoCanceladas(usuarioID);
            if (!EhValido) return;

            EstadoValidoPalavras();
            if (!EhValido) return;

            if (acaoValorID == EAcaoGeDoc.Passo_3________Palavra_Chave)
                AtualizarSituacaoGerandoHistorico(ESituacaoGeDoc.EM_ANÁLISE, EAcaoGeDoc.Passo_3________Palavra_Chave, null, usuarioID);
            else
                AdicionarHistorico(acaoValorID, null, usuarioID);

            if (!EhValido) return;

            InformarUltimaAcaoEUsuarioDataAtualizacao(acaoValorID, usuarioID);
        }
    }
}