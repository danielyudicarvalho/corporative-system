namespace Domain.Logic.Services.Processo.AutoInfracao
{
    using Commons.Util;
    using Commons.Util.PDF;
    using ConstantTypes;
    using ConstantTypes.Cadastro.Arquivo;
    using ConstantTypes.Processo.AutoInfracao;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Cadastro.Arquivo;
    using Entities.Cadastro.Postagem;
    using Entities.Postagem;
    using Entities.Processo.Administrativo;
    using Entities.Processo.Administrativo.Documento;
    using Entities.Processo.AutoInfracao;
    using Entities.Processo.AutoInfracao.Julgamento;
    using System.Transactions;
    using static System.DateTime;

    public partial class ProcessoAutoInfracaoService
    {
        public ProcessoAutoInfracao ObterParaInformarJulgamento(int processoAutoInfracaoID)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.VerificaSePodeInformarJulgamento();
            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao InformarJulgamento(ProcessoAIJulgamento processoAIJulgamento, ControlePostagem controlePostagem, DocumentoPdf documentoRecurso, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterParaInformarJulgamento(processoAIJulgamento.ProcessoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            if (processoAIJulgamento.Anexo == null)
            {
                processoAutoInfracao.AdicionarQuebraDeRegra("Obrigatório informar o Anexo da Decisão!");
                return processoAutoInfracao;
            }

            var documento = _documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(processoAutoInfracao.ProcessoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Processo_de_Auto_de_Infração);
            if (!documento.EhValido)
            {
                processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível obter o documento automático para inserir o julgamento, entre em contato com DTI!");
                return processoAutoInfracao;
            }

            if (processoAIJulgamento.GeradoOficioManual)
                ValidarControleDePostagem(processoAutoInfracao, controlePostagem);

            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            using (var transacao = new TransactionScope())
            {
                processoAutoInfracao = AnexarRecursoJulgamentoProcessoAdministrativo(processoAutoInfracao, documentoRecurso, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!processoAutoInfracao.EhValido)
                {
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    return processoAutoInfracao;
                }

                var processoAdministrativo = AnexarDecisaoDoJulgamentoNoProcessoAdm(processoAutoInfracao, processoAIJulgamento, documento, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!processoAdministrativo.EhValido) return processoAutoInfracao;

                processoAIJulgamento.ProcessoMotivo = processoAIJulgamento.ProcessoMotivoID.HasValue ? _processoMotivoRepository.ObterPorID(processoAIJulgamento.ProcessoMotivoID.Value) : null;
                processoAIJulgamento.ProcessoAIInstanciaJulgadora = _processoInstanciaRepository.ObterPorID(processoAIJulgamento.ProcessoAIInstanciaJulgadoraID);
                processoAIJulgamento.ProcessoAdmDocumentoID = processoAdministrativo.ObterUltimoDocumentoAtivo().ProcessoAdmDocumentoID;
                processoAutoInfracao.AdicionarValidandoParaInformarJulgamento(processoAIJulgamento, usuarioLogado.UsuarioID);
                if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

                if (processoAIJulgamento.Postagem != null)
                {
                    processoAutoInfracao.EhValido = _repository.Atualizar(processoAutoInfracao);
                    if (processoAutoInfracao.EhValido) InformarReceberAR(processoAIJulgamento, controlePostagem, usuarioLogado);
                }

                if (processoAutoInfracao.EhValido)
                {
                    processoAutoInfracao.AtribuirSituacao(ESituacaoProcessoAutoInfracao.JULGADO, usuarioLogado.UsuarioID);
                    processoAutoInfracao.EhValido = _repository.Atualizar(processoAutoInfracao);

                    if (processoAutoInfracao.EhValido)
                    {
                        processoAutoInfracao.AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(EAcaoProcessoAutoInfracao.Julgado, usuarioLogado.UsuarioID);
                        if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

                        processoAutoInfracao.EhValido = _repository.Atualizar(processoAutoInfracao);
                    }
                }

                if (processoAutoInfracao.EhValido) transacao.Complete();
            }

            if (processoAutoInfracao.EhValido)
                processoAutoInfracao.AdicionarMensagemDeSucesso("Julgamento informado com sucesso!");
            else
                processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível informar o julgamento!");

            return processoAutoInfracao;
        }

        private void InformarReceberAR(ProcessoAIJulgamento processoAiJulgamento, ControlePostagem controlePostagem, UsuarioLogado usuarioLogado)
        {
            if (!string.IsNullOrEmpty(controlePostagem.NumeroAR))
            {
                //_processoAdmPostagem.VerificaSePodeInformarNumeroDoAR(processoAiJulgamento.Postagem, controlePostagem.NumeroAR, usuarioLogado);
                if (!processoAiJulgamento.Postagem.EhValido)
                {
                    processoAiJulgamento.ProcessoAutoInfracao.AdicionarQuebrasDeRegra(processoAiJulgamento.Postagem.ObterMensagens());
                    return;
                }

                var controle = new ControlePostagem(controlePostagem.NumeroAR, false, new Endereco(processoAiJulgamento.ProcessoAutoInfracao.Endereco), processoAiJulgamento.ProcessoAdmPostagemID ?? 0, usuarioLogado.UsuarioID);

                processoAiJulgamento.Postagem.InformarNumeroAR(controle, controlePostagem.DataPostagem ?? MinValue, usuarioLogado);
                if (processoAiJulgamento.Postagem.EhValido) processoAiJulgamento.Postagem.InformarPostagem(controlePostagem.DataPostagem ?? MinValue, usuarioLogado.UsuarioID);

                if (!processoAiJulgamento.Postagem.EhValido)
                {
                    processoAiJulgamento.ProcessoAutoInfracao.AdicionarQuebrasDeRegra(processoAiJulgamento.Postagem.ObterMensagens());
                    return;
                }
            }

            if (!controlePostagem.DataRecebimento.HasValue) return;

            processoAiJulgamento.Postagem.ReceberAROuSuaDevolucao(new ReceberAR { DataRecebimento = controlePostagem.DataRecebimento, RecebeuAR = true }, usuarioLogado);
            if (processoAiJulgamento.Postagem.EhValido) return;

            processoAiJulgamento.ProcessoAutoInfracao.AdicionarQuebrasDeRegra(processoAiJulgamento.Postagem.ObterMensagens());
        }
        private void ValidarControleDePostagem(ProcessoAutoInfracao processoAutoInfracao, ControlePostagem controlePostagem)
        {
            if (string.IsNullOrEmpty(controlePostagem.NumeroAR) && controlePostagem.DataPostagem.HasValue)
                processoAutoInfracao.AdicionarQuebraDeRegra("Para informar data do envio é necessário informar o Número do AR!");

            if (string.IsNullOrEmpty(controlePostagem.NumeroAR) && controlePostagem.DataRecebimento.HasValue)
                processoAutoInfracao.AdicionarQuebraDeRegra("Para informar data do recebimento é necessário informar o Número do AR!");

            if (!string.IsNullOrEmpty(controlePostagem.NumeroAR) && !controlePostagem.DataPostagem.HasValue)
                processoAutoInfracao.AdicionarQuebraDeRegra("Para informar o Número do AR é necessário informar a data de envio!");
        }
        private ProcessoAdministrativo AnexarDecisaoDoJulgamentoNoProcessoAdm(ProcessoAutoInfracao processoAutoInfracao, ProcessoAIJulgamento processoAIJulgamento, Documento documento, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var processoAdmDocumento = new ProcessoAdmDocumento(processoAutoInfracao.ProcessoAdministrativoID, processoAIJulgamento.Anexo.NomeArquivo, documento.DocumentoID, processoAIJulgamento.Anexo);

            var processoAdministrativo = _documentoProcessoAdmService.AnexarDocumento(processoAdmDocumento, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (processoAdministrativo.EhValido) return processoAdministrativo;

            processoAutoInfracao.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
            return processoAdministrativo;
        }
    }
}