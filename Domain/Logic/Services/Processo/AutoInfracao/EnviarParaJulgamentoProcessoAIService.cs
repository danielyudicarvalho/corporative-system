namespace Domain.Logic.Services.Processo.AutoInfracao
{
    using Commons.Util;
    using Commons.Util.PDF;
    using ConstantTypes;
    using ConstantTypes.Cadastro.Arquivo;
    using ConstantTypes.Processo;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.Fiscalizacao.DefesaRecurso;
    using Entities.Poco.Processo.Administrativo;
    using Entities.Processo.Administrativo.Documento;
    using Entities.Processo.AutoInfracao;
    using Entities.Processo.AutoInfracao.Julgamento;
    using System.Linq;
    using System.Transactions;

    public partial class ProcessoAutoInfracaoService
    {
        public ProcessoAutoInfracao ObterParaEnviarParaJulgamento(int processoAutoInfracaoID)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.VerificaSePodeEnviarParaJulgamento();
            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao EnviarParaJulgamento(ProcessoAIJulgamento processoAIJulgamento, DocumentoPdf documentoRecurso, string justificativa, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterParaEnviarParaJulgamento(processoAIJulgamento.ProcessoAutoInfracaoID);
            return !processoAutoInfracao.EhValido ? processoAutoInfracao : EnviarParaJulgamento(processoAutoInfracao, processoAIJulgamento, documentoRecurso, justificativa, nomeDoBancoArquivoAtivo, usuarioLogado);
        }

        private ProcessoAutoInfracao EnviarParaJulgamento(ProcessoAutoInfracao processoAutoInfracao, ProcessoAIJulgamento processoAIJulgamento, DocumentoPdf documentoRecurso, string justificativa, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            processoAIJulgamento.ProcessoAutoInfracao = processoAutoInfracao;
            processoAIJulgamento.ProcessoAIInstanciaJulgadora = _processoInstanciaRepository.ObterPorID(processoAIJulgamento.ProcessoAIInstanciaJulgadoraID);
            processoAIJulgamento.ValidarParaEnviarParaJulgamento();
            if (!processoAIJulgamento.EhValido)
            {
                processoAutoInfracao.EhValido = false;
                processoAutoInfracao.AdicionarMensagens(processoAIJulgamento.ObterMensagens());
                return processoAutoInfracao;
            }

            using (var transacao = new TransactionScope())
            {
                processoAutoInfracao = AnexarRecursoJulgamentoProcessoAdministrativo(processoAutoInfracao, documentoRecurso, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!processoAutoInfracao.EhValido)
                {
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    return processoAutoInfracao;
                }

                processoAutoInfracao = AtualizarAndamentoProcessoAdministrativo(processoAutoInfracao, justificativa, usuarioLogado);
                if (!processoAutoInfracao.EhValido)
                {
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    return processoAutoInfracao;
                }

                processoAutoInfracao = TramitarProcessoAdministrativo(processoAutoInfracao, processoAIJulgamento.ProcessoAIInstanciaJulgadora, usuarioLogado);
                if (!processoAutoInfracao.EhValido)
                {
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    return processoAutoInfracao;
                }

                processoAutoInfracao.EnviarParaJulgamento(processoAIJulgamento, usuarioLogado);
                if (!processoAutoInfracao.EhValido)
                {
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    return processoAutoInfracao;
                }

                processoAutoInfracao.EhValido = _repository.Atualizar(processoAutoInfracao);
                if (processoAutoInfracao.EhValido)
                    transacao.Complete();
            }

            if (processoAutoInfracao.EhValido)
                processoAutoInfracao.AdicionarMensagemDeSucesso("Processo enviado para julgamento com sucesso!");
            else
            {
                processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível enviar o processo para julgamento!");
            }

            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao AnexarRecursoJulgamentoProcessoAdministrativo(ProcessoAutoInfracao processoAutoInfracao, DocumentoPdf documentoRecurso, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var ultimoJulgamento = processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).LastOrDefault();
            if (ultimoJulgamento == null || !processoAutoInfracao.ObterRecursoAtivosPorInstanciaJulgadora(ultimoJulgamento.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora?.TipoInstanciaJulgadoraValorID ?? 0).Any()) return processoAutoInfracao;

            var recurso = processoAutoInfracao.RecursosComSituacao(ESituacaoProcessoAIRecurso.ATIVO).Last(r => r.ProcessoAIInstanciaJulgadoraID == ultimoJulgamento.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadoraID);
            processoAutoInfracao = AnexarRecursoJulgamento(processoAutoInfracao, recurso, documentoRecurso, nomeDoBancoArquivoAtivo, usuarioLogado);
            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao AtualizarAndamentoProcessoAdministrativo(ProcessoAutoInfracao processoAutoInfracao, string justificativa, UsuarioLogado usuarioLogado)
        {
            if (string.IsNullOrWhiteSpace(justificativa)) return processoAutoInfracao;

            processoAutoInfracao.ProcessoAdministrativo = _andamentoProcessoAdmService.Atualizar(processoAutoInfracao.ProcessoAdministrativoID, justificativa, usuarioLogado);
            if (processoAutoInfracao.ProcessoAdministrativo.EhValido) return processoAutoInfracao;

            processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao TramitarProcessoAdministrativo(ProcessoAutoInfracao processoAutoInfracao, ProcessoAIInstanciaJulgadora processoAIInstanciaJulgadora, UsuarioLogado usuarioLogado)
        {
            if (processoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Plenário_do_CONFEA) return processoAutoInfracao;

            var processoTramite = new ProcessoAdmTramitar { AreaDestinoID = processoAIInstanciaJulgadora.AreaID ?? 0, ProcessoAdministrativoID = processoAutoInfracao.ProcessoAdministrativoID, UsuarioID = usuarioLogado.UsuarioID };
            processoAutoInfracao.ProcessoAdministrativo = _tramitarProcessoAdmService.Tramitar(processoTramite, usuarioLogado);
            if (processoAutoInfracao.ProcessoAdministrativo.EhValido) return processoAutoInfracao;

            processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao AnexarRecursoJulgamento(ProcessoAutoInfracao processoAutoInfracao, ProcessoAIRecurso processoAIRecurso, DocumentoPdf documentoRecurso, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var documento = _documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(processoAutoInfracao.ProcessoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Processo_de_Auto_de_Infração);
            if (!documento.EhValido)
            {
                processoAutoInfracao.AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return processoAutoInfracao;
            }

            if (documentoRecurso == null)
            {
                processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível gerar o relatório do recurso do julgamento!");
                return processoAutoInfracao;
            }

            var processoAdmDocumentoRecurso = new ProcessoAdmDocumento(processoAutoInfracao.ProcessoAdministrativoID, $"Recurso {processoAIRecurso.DefesaRecurso.Protocolo.ProtocoloFormatado}", documento.DocumentoID, new Anexo { Arquivo = documentoRecurso.Arquivo, NomeArquivo = $"Recurso {processoAIRecurso.DefesaRecurso.Protocolo.ProtocoloFormatado}.pdf" });
            processoAutoInfracao.ProcessoAdministrativo = _documentoProcessoAdmService.AnexarDocumento(processoAdmDocumentoRecurso, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (!processoAutoInfracao.ProcessoAdministrativo.EhValido)
            {
                processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
                return processoAutoInfracao;
            }

            processoAIRecurso.AdicionarDocumento(processoAutoInfracao.ProcessoAdministrativo.ObterUltimoDocumentoAtivo(), usuarioLogado.UsuarioID);

            foreach (var anexo in _anexoService.ObterAtivosPorChaveENomeTabela(processoAIRecurso.DefesaRecursoID, typeof(DefesaRecurso).FullName))
            {
                var processoAdmDocumentoAnexoRecurso = new ProcessoAdmDocumento(processoAutoInfracao.ProcessoAdministrativoID, $"{anexo.NomeAnexoSemExtensao} - Recurso {processoAIRecurso.DefesaRecurso.Protocolo.ProtocoloFormatado}", documento.DocumentoID, anexo);
                processoAutoInfracao.ProcessoAdministrativo = _documentoProcessoAdmService.AnexarDocumento(processoAdmDocumentoAnexoRecurso, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!processoAutoInfracao.ProcessoAdministrativo.EhValido)
                {
                    processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
                    return processoAutoInfracao;
                }

                processoAIRecurso.AdicionarDocumento(processoAutoInfracao.ProcessoAdministrativo.ObterUltimoDocumentoAtivo(), usuarioLogado.UsuarioID);
            }

            return processoAutoInfracao;
        }
    }
}