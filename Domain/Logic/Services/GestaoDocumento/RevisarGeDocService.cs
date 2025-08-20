namespace Domain.Logic.Services.GestaoDocumento
{
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.GestaoDocumento;
    using System;
    using System.Transactions;

    public partial class GeDocService
    {
        public GeDoc ObterParaRevisar(Guid codigo)
        {
            var documento = ObterPorCodigo(codigo);
            if (!documento.EhValido) return documento;

            documento.VerificaSeEstaComSituacao(ESituacaoGeDoc.EM_ANÁLISE);
            if (!documento.EhValido) return documento;

            documento.AnexoOriginal = _anexoService.ObterPorArquivoID(documento.DocumentoOriginal.ArquivoID);
            documento.AnexoVisualizacao = _anexoService.ObterPorArquivoID(documento.DocumentoVisualizacao.ArquivoID);
            return documento;
        }

        public GeDoc Revisar(GeDoc revisaoDocumento, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var documento = ObterPorCodigo(revisaoDocumento.Id);
            if (!documento.EhValido) return documento;

            using (var transacao = new TransactionScope())
            {
                revisaoDocumento = ConfigurarAlteracaoDocumentoTela(revisaoDocumento, documento, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!revisaoDocumento.EhValido) return revisaoDocumento;

                documento.CopiarDadosRevisarDocumentoTela(revisaoDocumento, usuarioLogado.UsuarioID);
                if (!documento.EhValido) return documento;

                if (_repository.Atualizar(documento))
                {
                    documento.AdicionarMensagemDeSucesso("Revisão do documento realizada com sucesso!");
                    transacao.Complete();
                }
                else
                    documento.AdicionarQuebraDeRegra("Não foi possível revisar o documento!");
            }

            return documento;
        }
    }
}