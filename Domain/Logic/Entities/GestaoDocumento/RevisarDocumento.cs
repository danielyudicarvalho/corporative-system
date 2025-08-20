namespace Domain.Logic.Entities.GestaoDocumento
{
    using ConstantTypes;
    using static System.DateTime;

    public partial class GeDoc
    {
        public const int NumeroPrimeiraVersaoDocumento = 1;

        public bool PodeRevisarDocumento()
        {
            return SituacaoValorID == ESituacaoGeDoc.EM_ANÁLISE;
        }

        public void CopiarDadosRevisarDocumentoTela(GeDoc revisaoDocumento, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoGeDoc.EM_ANÁLISE);
            if (!EhValido) return;

            AtualizarSituacaoGerandoHistorico(ESituacaoGeDoc.ATIVO, EAcaoGeDoc.Revisar_Documento, revisaoDocumento, usuarioID);
            if (!EhValido) return;

            DataProximaRevisao = revisaoDocumento.DataProximaRevisao;
            Area = revisaoDocumento.Area;
            AreaID = revisaoDocumento.AreaID;
            Servico = revisaoDocumento.Servico;
            Descricao = revisaoDocumento.Descricao;
            AnexoOriginal = revisaoDocumento.AnexoOriginal;
            DocumentoOriginal = revisaoDocumento.DocumentoOriginal;
            AnexoVisualizacao = revisaoDocumento.AnexoVisualizacao;
            DocumentoVisualizacao = revisaoDocumento.DocumentoVisualizacao;

            CancelarPalavrasMarcadasParaSerCanceladas(usuarioID);
            if (!EhValido) return;

            AtivarPalavrasPendentesNaoCanceladas(usuarioID);
            if (!EhValido) return;

            EstadoValidoPalavras();
            if (!EhValido) return;

            EstadoValidoRevisarDocumento();
            if (!EhValido) return;

            if (!GeDocSubstituidoID.HasValue)
                Versao = NumeroPrimeiraVersaoDocumento;
            else
            {
                Versao = DocumentoSubstituido.Versao + 1;
                DocumentoSubstituido.AtualizarSituacaoGerandoHistorico(ESituacaoGeDoc.SUBSTITUÍDO, EAcaoGeDoc.Revisar_Documento, null, usuarioID);
            }

            InformarUltimaAcaoEUsuarioDataAtualizacao(EAcaoGeDoc.Revisar_Documento, usuarioID);
        }

        private void EstadoValidoRevisarDocumento()
        {
            EstadoValidoAlterarDadosDocumento();
            if (!EhValido) return;

            if (!DataProximaRevisao.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data da próxima revisão!");
            else if (DataProximaRevisao.Value < Today)
                AdicionarQuebraDeRegra("A data da próxima revisão não pode ser retroativa!");
        }
    }
}