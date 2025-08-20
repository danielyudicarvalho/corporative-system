namespace Domain.Logic.Services.Diaria.Solicitacao
{
    using ConstantTypes;
    using ConstantTypes.Cadastro.Arquivo;
    using ConstantTypes.Diaria;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.Diaria.Solicitacao;
    using Entities.Processo.Administrativo.Documento;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;
    public partial class DiariaSolicitacaoService
    {
        public DiariaSolicitacao InformarPagamento(DiariaSolicitacao informarPagamento, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorID(informarPagamento.DiariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            using (var transacao = new TransactionScope())
            {
                solicitacao = SalvarAnexoPagamento(solicitacao, informarPagamento.Anexo, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!solicitacao.EhValido) return solicitacao;

                solicitacao.InformarPagamento(informarPagamento.DataPagamento ?? MinValue, informarPagamento.Anexo, usuarioLogado.UsuarioID);
                if (!solicitacao.EhValido) return solicitacao;

                solicitacao = AdicionarAnexoPagamentoNoProcessoAdministrativo(solicitacao, usuarioLogado);
                if (!solicitacao.EhValido) return solicitacao;

                if (_repository.Atualizar(solicitacao)) 
                {
                    solicitacao.AdicionarMensagemDeSucesso($"Pagamento da solicitação de diária {solicitacao.Protocolo.ProtocoloFormatado} informado com sucesso!");
                    transacao.Complete();
                }
                else
                    solicitacao.AdicionarQuebraDeRegra($"Não foi possível informar o pagamento da solicitação de diária {solicitacao.Protocolo.ProtocoloFormatado}!");
            }

            return solicitacao;
        }

        private DiariaSolicitacao SalvarAnexoPagamento(DiariaSolicitacao solicitacao, Anexo anexo, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            if (anexo == null) return solicitacao;

            anexo.NomeTabela = typeof(DiariaSolicitacao).FullName;
            anexo.ChavePrimariaTabela = solicitacao.DiariaSolicitacaoID;
            _anexoService.Inserir(anexo, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (anexo.EhValido) return solicitacao;

            solicitacao.AdicionarQuebrasDeRegra(anexo.ObterMensagens());
            return solicitacao;
        }
        private DiariaSolicitacao AdicionarAnexoPagamentoNoProcessoAdministrativo(DiariaSolicitacao solicitacao, UsuarioLogado usuarioLogado)
        {
            var documento = _documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(solicitacao.ProcessoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Processo_Administrativo);
            if (!documento.EhValido)
            {
                solicitacao.AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return solicitacao;
            }

            if (solicitacao.DiariaCotacaoValida != null && new[] { ESituacaoDiariaCotacao.COTAÇÃO_ENCERRADA, ESituacaoDiariaCotacao.PASSAGEM_EMITIDA }.Contains(solicitacao.DiariaCotacaoValida.SituacaoValorID))
            {
                foreach (var anexo in solicitacao.DiariaCotacaoValida.Anexos)
                {
                    var processoAdmDocumento = new ProcessoAdmDocumento(solicitacao.ProcessoAdministrativoID ?? 0, $"Cotação {solicitacao.DiariaCotacaoValida.Anexos.ToList().IndexOf(anexo) + 1}", documento.DocumentoID, anexo.SumarioAnexoID);
                    var processoAdministrativo = _documentoProcessoAdministrativoService.AnexarDocumentoExistente(processoAdmDocumento, usuarioLogado);
                    if (processoAdministrativo.EhValido) continue;

                    solicitacao.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
                    return solicitacao;
                }

                foreach (var passagem in solicitacao.DiariaCotacaoValida.PassagensAtivas.Where(p => p.SumarioAnexoID.HasValue))
                {
                    var processoAdmDocumento = new ProcessoAdmDocumento(solicitacao.ProcessoAdministrativoID ?? 0, $"Passagem {passagem.Roteiro}", documento.DocumentoID, passagem.SumarioAnexoID ?? 0);
                    var processoAdministrativo = _documentoProcessoAdministrativoService.AnexarDocumentoExistente(processoAdmDocumento, usuarioLogado);
                    if (processoAdministrativo.EhValido) continue;

                    solicitacao.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
                    return solicitacao;
                }
            }

            var anexoPagamento = solicitacao.AnexosAtivos.Last(a => a.TipoAnexoValorID == ETipoAnexoSolicitacaoDiaria.Pagamento);
            var processoAdmDocumentoPagamento = new ProcessoAdmDocumento(solicitacao.ProcessoAdministrativoID ?? 0, "Anexo de Pagamento", documento.DocumentoID, anexoPagamento.SumarioAnexoID);
            var processoAdministrativoPagamento = _documentoProcessoAdministrativoService.AnexarDocumentoExistente(processoAdmDocumentoPagamento, usuarioLogado);
            if (processoAdministrativoPagamento.EhValido)
            {
                anexoPagamento.ProcessoAdmDocumento = processoAdministrativoPagamento.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).FirstOrDefault(d => d.SumarioAnexoID == anexoPagamento.SumarioAnexoID);
                anexoPagamento.ProcessoAdmDocumentoID = anexoPagamento.ProcessoAdmDocumento?.ProcessoAdmDocumentoID;
                return solicitacao;
            }

            solicitacao.AdicionarQuebrasDeRegra(processoAdministrativoPagamento.ObterMensagens());
            return solicitacao;
        }
    }
}