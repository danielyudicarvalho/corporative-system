namespace Domain.Logic.Entities.GestaoDocumento
{
    using Commons.Util;
    using ConstantTypes;
    using System;
    using System.Linq;
    using static System.DateTime;

    public partial class GeDoc
    {
        public bool PodeAtualizarDocumento()
        {
            return SituacaoValorID == ESituacaoGeDoc.ATIVO && !GeDocSubstitutoID.HasValue;
        }

        internal void VerificaSePodeAtualizarDocumento()
        {
            VerificaSeEstaComSituacao(ESituacaoGeDoc.ATIVO);
            if (!EhValido) return;

            if (!GeDocSubstitutoID.HasValue) return;

            AdicionarQuebraDeRegra($"O documento já foi atualizado e o novo documento está {DocumentoSubstituto.SituacaoValorID.Descricao()}!");
        }

        public void AtualizarDocumento(GeDoc documento, int usuarioID)
        {
            VerificaSePodeAtualizarDocumento();
            if (!EhValido) return;

            DocumentoSubstituto = documento;
            DocumentoSubstituto.ConfigurarCamposParaInserirAtualizacaoDocumento(this, usuarioID);
            DocumentoSubstituto.EstadoValidoAtualizarDocumento();
            if (DocumentoSubstituto.EhValido) return;

            AdicionarQuebrasDeRegra(DocumentoSubstituto.ObterMensagens());
        }

        public void EstadoValidoAtualizarDocumento()
        {
            EstadoValidoDadosDocumento();
            if (!EhValido) return;

            if (DocumentoSubstituido == null)
                AdicionarQuebraDeRegra("Obrigatório informar o documento a ser substituído!");
            else
            {
                if (NiveisAtivos.Any() && DocumentoSubstituido.NiveisAtivos.All(n => NiveisAtivos.Any(nivel => nivel.GrupoPerfilValorID == n.GrupoPerfilValorID && nivel.PerfilID == n.PerfilID))) return;

                AdicionarQuebraDeRegra("Obrigatório informar os níveis de acesso do documento substituído!");
            }
        }

        private void ConfigurarCamposParaInserirAtualizacaoDocumento(GeDoc documentoSubstituido, int usuarioID)
        {
            Id = Guid.NewGuid();
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            UltimaAcaoValorID = EAcaoGeDoc.Atualizar_Documento;
            SituacaoValorID = ESituacaoGeDoc.EM_ANÁLISE;

            DocumentoSubstituido = documentoSubstituido;
            GeDocSubstituidoID = documentoSubstituido.GeDocID;

            DocumentoOriginal = documentoSubstituido.DocumentoOriginal;
            SumarioAnexoOriginalID = documentoSubstituido.SumarioAnexoOriginalID;

            DocumentoVisualizacao = documentoSubstituido.DocumentoVisualizacao;
            SumarioAnexoVisualizacaoID = documentoSubstituido.SumarioAnexoVisualizacaoID;

            PermiteConsultaExterna = DocumentoSubstituido.PermiteConsultaExterna;
            ExibirNoAcessoRapido = DocumentoSubstituido.ExibirNoAcessoRapido;
            DocumentoSubstituido.NiveisAtivos.ToList().ForEach(nivelAcesso =>
            {
                var copiaNivelAcesso = nivelAcesso.Clonar();
                copiaNivelAcesso.ConfigurarCamposParaInsercao(usuarioID);
                copiaNivelAcesso.EstadoValido();
                if (copiaNivelAcesso.EhValido)
                {
                    Niveis.Add(copiaNivelAcesso);
                    return;
                }

                AdicionarQuebrasDeRegra(copiaNivelAcesso.ObterMensagens());
            });

            Palavras.ToList().ForEach(palavra =>
            {
                palavra.ConfigurarCamposParaInsercao(usuarioID);
                palavra.EstadoValido();
                if (palavra.EhValido) return;

                AdicionarQuebrasDeRegra(palavra.ObterMensagens());
            });
        }
    }
}