namespace Domain.Logic.Services.Processo.AutoInfracao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro.Arquivo;
    using ConstantTypes.Processo;
    using ConstantTypes.Processo.Administrativo;
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;
    using Entities.Processo.Administrativo.Documento;
    using Entities.Processo.AutoInfracao;
    using Entities.Processo.AutoInfracao.Julgamento;
    using System.Collections.Generic;
    using System.Transactions;

    public partial class ProcessoAutoInfracaoService
    {
        public ProcessoAutoInfracao InformarDecisaoInstancia(int processoAutoInfracaoID, ProcessoAIJulgamento decisaoInstancia, int usuarioAssinadorID, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            ValidarJulgamentoEUsuarioAssinadorDecisao(processoAutoInfracao, decisaoInstancia, usuarioAssinadorID);
            if (decisaoInstancia.Anexo == null) processoAutoInfracao.AdicionarQuebraDeRegra("Informe o documento com a decisão da Instância!");
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            var documento = _documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(processoAutoInfracao.ProcessoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Processo_de_Auto_de_Infração);
            if (!documento.EhValido)
            {
                processoAutoInfracao.AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return processoAutoInfracao;
            }

            var processoAdmDocumento = new ProcessoAdmDocumento
            (
                processoAutoInfracao.ProcessoAdministrativoID,
                 $"Decisão - {processoAutoInfracao.ProcessoAIJulgamentoValido.NivelInstanciaValorID.Descricao()} - {processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.Descricao}",
                 documento.DocumentoID,
                 decisaoInstancia.Anexo
            );

            using (var transacao = new TransactionScope())
            {
                var processoAdministrativo = _documentoProcessoAdmService.AnexarDocumento(processoAdmDocumento, nomeBanco, usuarioLogado);
                if (!processoAdministrativo.EhValido)
                {
                    processoAutoInfracao.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
                    transacao.Dispose();
                    return processoAutoInfracao;
                }

                decisaoInstancia.ProcessoAdmDocumentoID = processoAdministrativo.ObterUltimoDocumentoAtivo()?.ProcessoAdmDocumentoID;
                decisaoInstancia.ProcessoMotivo = decisaoInstancia.ProcessoMotivoID.HasValue ? _processoMotivoRepository.ObterPorID(decisaoInstancia.ProcessoMotivoID.Value) : null;
                processoAutoInfracao.InformarDecisaoInstancia(decisaoInstancia, usuarioLogado.UsuarioID);
                if (processoAutoInfracao.EhValido) processoAutoInfracao.EhValido = _repository.Atualizar(processoAutoInfracao);

                if (processoAutoInfracao.EhValido && processoAutoInfracao.SituacaoValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA)
                {
                    var controleAssinatura = new ProcessoAdmControleAssinatura
                    {
                        ProcessoAdmDocumentoID = decisaoInstancia.ProcessoAdmDocumentoID ?? 0,
                        TipoAssinaturaValorID = ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL
                    };

                    var processoAdm = _documentoProcessoAdmService.SolicitarAssinaturaDocumento(processoAutoInfracao.ProcessoAdministrativoID, new List<int> { usuarioAssinadorID }, controleAssinatura, usuarioLogado);
                    if (!processoAdm.EhValido) processoAutoInfracao.AdicionarQuebrasDeRegra(processoAdm.ObterMensagens());
                }

                if (processoAutoInfracao.EhValido)
                {
                    processoAutoInfracao.AdicionarMensagemDeSucesso("Decisão da instância cadastrada com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível cadastrar a decisão da instância!");
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    transacao.Dispose();
                }
            }

            return processoAutoInfracao;
        }

        private void ValidarJulgamentoEUsuarioAssinadorDecisao(ProcessoAutoInfracao processoAutoInfracao, ProcessoAIJulgamento decisaoInstancia, int usuarioAssinadorID)
        {
            if (processoAutoInfracao.ProcessoAIJulgamentoValido == null || processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoID != decisaoInstancia.ProcessoAIJulgamentoID)
            {
                processoAutoInfracao.AdicionarQuebraDeRegra("Julgamento não encontrado!");
                return;
            }

            if (processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Plenário_do_CONFEA) return;

            var usuarioAssinador = _usuarioRepository.ObterPorID(usuarioAssinadorID);
            if (usuarioAssinador == null)
            {
                processoAutoInfracao.AdicionarQuebraDeRegra("Usuário assinador não encontrado!");
                return;
            }

            if (usuarioAssinador.PessoaFisica.EhCoordenadorDaCamaraOuAdjuntoOuConselheiro(processoAutoInfracao.ProcessoAdministrativo.AreaAtualID)) return;

            processoAutoInfracao.AdicionarQuebraDeRegra("Somente o coordenador da câmara ou coordenador adjunto ou conselheiro podem assinar a decisão!");
        }
    }
}