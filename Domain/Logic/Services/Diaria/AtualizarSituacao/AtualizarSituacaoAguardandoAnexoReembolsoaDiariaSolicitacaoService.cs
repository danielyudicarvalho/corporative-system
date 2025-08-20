namespace Domain.Logic.Services.Diaria.Solicitacao
{
    using ConstantTypes;
    using ConstantTypes.Cadastro.Arquivo;
    using Entities.Autenticacao;
    using Entities.Diaria.Reembolso;
    using Entities.Diaria.Solicitacao;
    using Entities.Poco.Diaria.Solicitacao;
    using Entities.Processo.Administrativo.Documento;
    using System.Linq;
    using System.Transactions;

    public partial class AtualizarSituacaoDiariaSolicitacaoService
    {
        private void AnexarDocumentosDoReembolsoNoProcessoAdministrativo(AtualizarDiariaSolicitacaoPoco atualizacao, DiariaSolicitacao diaria, UsuarioLogado usuarioLogado)
        {
            var reembolsos = diaria.Reembolsos.Where(r => r.SituacaoValorID == ESituacaoDiariaReembolso.FINALIZADO && diaria.ProcessoAdministrativo.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).All(d => d.SumarioAnexoID != r.SumarioAnexoID)).ToList();
            using (var transacao = new TransactionScope())
            {
                while (reembolsos.Any())
                {
                    var reembolso = reembolsos.First();
                    reembolsos.Remove(reembolso);

                    reembolso = AdicionarDocumentoReembolso(reembolso, usuarioLogado);
                    if (!reembolso.EhValido)
                    {
                        atualizacao.AdicionarMensagem(diaria.ObterMensagensPorExtenso(), diaria.EhValido);
                        return;
                    }

                    reembolso = AdicionarAnexosReembolso(reembolso, usuarioLogado);
                    if (reembolso.EhValido) continue;

                    atualizacao.AdicionarMensagem(diaria.ObterMensagensPorExtenso(), diaria.EhValido);
                    return;
                }

                if (_repository.Atualizar(diaria))
                {
                    diaria.AdicionarMensagemDeSucesso($"Anexos dos reembolsos da solicitação nº {diaria.Protocolo.ProtocoloFormatado} anexados com sucesso!");
                    transacao.Complete();
                }
                else
                    diaria.AdicionarQuebraDeRegra($"Não foi possível anexar os documentos dos reembolsos da solicitação nº {diaria.Protocolo.ProtocoloFormatado} no processo administrativo!");
            }

            atualizacao.AdicionarMensagem(diaria.ObterMensagensPorExtenso(), diaria.EhValido);
        }
        private DiariaReembolso AdicionarDocumentoReembolso(DiariaReembolso reembolso, UsuarioLogado usuarioLogado)
        {
            var documento = new ProcessoAdmDocumento(reembolso.Solicitacao.ProcessoAdministrativoID ?? 0, $"Solicitação de Reembolso {reembolso.Protocolo?.ProtocoloFormatado}", reembolso.Justificativa);
            documento = _documentoProcessoAdmService.NovoDocumento(documento, usuarioLogado);
            if (!documento.EhValido)
            {
                reembolso.AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return reembolso;
            }

            documento.DataCadastro = reembolso.DataCadastro;
            documento = _documentoProcessoAdmService.Finalizar(documento, usuarioLogado);
            if (documento.EhValido) return reembolso;

            reembolso.AdicionarQuebrasDeRegra(documento.ObterMensagens());
            return reembolso;
        }
        private DiariaReembolso AdicionarAnexosReembolso(DiariaReembolso reembolso, UsuarioLogado usuarioLogado)
        {
            var documento = _documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(reembolso.Solicitacao.ProcessoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Processo_Administrativo);
            if (!documento.EhValido)
            {
                reembolso.AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return reembolso;
            }

            var processoAdmDocumento = new ProcessoAdmDocumento(reembolso.Solicitacao.ProcessoAdministrativoID ?? 0, $"Anexo Reembolso {reembolso.Protocolo?.ProtocoloFormatado}", documento.DocumentoID, reembolso.SumarioAnexoID ?? 0);
            var processoAdministrativo = _documentoProcessoAdmService.AnexarDocumentoExistente(processoAdmDocumento, usuarioLogado);
            if (processoAdministrativo.EhValido) return reembolso;

            reembolso.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
            return reembolso;
        }
    }
}