namespace Domain.Logic.Services.Diaria.Reembolso
{
    using ConstantTypes.Cadastro.Arquivo;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.Diaria.Reembolso;
    using Entities.Processo.Administrativo.Documento;
    using System.Transactions;

    public partial class DiariaReembolsoService
    {
        public DiariaReembolso InformarPagamento(DiariaReembolso informarPagamento, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var reembolso = ObterReembolsoPorID(informarPagamento.DiariaReembolsoID);
            if (!reembolso.EhValido) return reembolso;

            using (var transacao = new TransactionScope())
            {
                reembolso = AdicionarSolicitacaoReembolsoNoProcessoAdministrativo(reembolso, usuarioLogado);
                if (!reembolso.EhValido) return reembolso;

                reembolso = AdicionarAnexoSolicitacaoReembolsoNoProcessoAdministrativo(reembolso, usuarioLogado);

                if (!reembolso.EhValido) return reembolso;

                reembolso = SalvarAnexoPagamento(reembolso, informarPagamento.AnexoPag, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!reembolso.EhValido) return reembolso;

                reembolso.InformarPagamento(informarPagamento.AnexoPag, usuarioLogado.UsuarioID);
                if (!reembolso.EhValido) return reembolso;

                reembolso = AdicionarAnexoPagamentoNoProcessoAdministrativo(reembolso, usuarioLogado);
                if (!reembolso.EhValido) return reembolso;

                reembolso.EhValido = _reembolsoRepository.Atualizar(reembolso);
                if (reembolso.EhValido) transacao.Complete();
            }

            if (reembolso.EhValido)
                reembolso.AdicionarMensagemDeSucesso($"Pagamento do reembolso {reembolso.Protocolo.ProtocoloFormatado} informado com sucesso!");
            else
                reembolso.AdicionarQuebraDeRegra($"Não foi possível informar o pagamento do reembolso {reembolso.Protocolo.ProtocoloFormatado}!");

            return reembolso;
        }

        private DiariaReembolso SalvarAnexoPagamento(DiariaReembolso reembolso, Anexo anexo, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            if (anexo == null) return reembolso;

            anexo.NomeTabela = typeof(DiariaReembolso).FullName;
            anexo.ChavePrimariaTabela = reembolso.DiariaReembolsoID;
            _anexoService.Inserir(anexo, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (anexo.EhValido) return reembolso;

            reembolso.AdicionarQuebrasDeRegra(anexo.ObterMensagens());
            return reembolso;
        }
        private DiariaReembolso AdicionarAnexoPagamentoNoProcessoAdministrativo(DiariaReembolso reembolso, UsuarioLogado usuarioLogado)
        {
            var documento = _documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(reembolso.Solicitacao.ProcessoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Processo_Administrativo);
            if (!documento.EhValido)
            {
                reembolso.AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return reembolso;
            }

            var processoAdmDocumentoPagamento = new ProcessoAdmDocumento(reembolso.Solicitacao.ProcessoAdministrativoID ?? 0, $"Anexo de Pagamento do Reembolso {reembolso.Protocolo?.ProtocoloFormatado}", documento.DocumentoID, reembolso.AnexoPag.SumarioAnexo?.SumarioAnexoID ?? 0);
            var processoAdministrativoPagamento = _documentoProcessoAdmService.AnexarDocumentoExistente(processoAdmDocumentoPagamento, usuarioLogado);
            if (processoAdministrativoPagamento.EhValido) return reembolso;

            reembolso.AdicionarQuebrasDeRegra(processoAdministrativoPagamento.ObterMensagens());
            return reembolso;
        }


        private DiariaReembolso AdicionarSolicitacaoReembolsoNoProcessoAdministrativo(DiariaReembolso reembolso, UsuarioLogado usuarioLogado)
        {            
            var processoAdministrativoPagamento = _documentoProcessoAdmService.NovoDocumento(new ProcessoAdmDocumento(reembolso.Solicitacao.ProcessoAdministrativoID ??0, $"Solicitação do Reembolso {reembolso.Protocolo?.ProtocoloFormatado}",reembolso.Justificativa), usuarioLogado);
            
            if (processoAdministrativoPagamento.EhValido)            
                processoAdministrativoPagamento = _documentoProcessoAdmService.Finalizar(processoAdministrativoPagamento, usuarioLogado);

            if(!processoAdministrativoPagamento.EhValido)
                reembolso.AdicionarQuebrasDeRegra(processoAdministrativoPagamento.ObterMensagens());
            
            return reembolso;
        }


        private DiariaReembolso AdicionarAnexoSolicitacaoReembolsoNoProcessoAdministrativo(DiariaReembolso reembolso, UsuarioLogado usuarioLogado)
        {
            if (!reembolso.SumarioAnexoID.HasValue) return reembolso;

            var documento = _documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(reembolso.Solicitacao.ProcessoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Processo_Administrativo);
            if (!documento.EhValido)
            {
                reembolso.AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return reembolso;
            }

            var processoAdmDocumentoPagamento = new ProcessoAdmDocumento(reembolso.Solicitacao.ProcessoAdministrativoID ?? 0, $"Anexo Solicitação do Reembolso {reembolso.Protocolo?.ProtocoloFormatado}", documento.DocumentoID, reembolso.SumarioAnexoID ?? 0);
            var processoAdministrativoPagamento = _documentoProcessoAdmService.AnexarDocumentoExistente(processoAdmDocumentoPagamento, usuarioLogado);
            if (processoAdministrativoPagamento.EhValido) return reembolso;

            reembolso.AdicionarQuebrasDeRegra(processoAdministrativoPagamento.ObterMensagens());
            return reembolso;
        }
    }
}