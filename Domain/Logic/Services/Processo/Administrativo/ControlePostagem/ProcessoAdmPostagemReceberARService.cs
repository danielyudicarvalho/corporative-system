namespace Domain.Logic.Services.Processo.Administrativo.ControlePostagem
{
    using Commons.Util;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Cadastro.Arquivo;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.Cadastro.Postagem;
    using Entities.Processo.Administrativo.Documento;
    using Entities.Processo.Administrativo.Postagem;
    using System.Linq;
    using System.Transactions;
    public partial class ProcessoAdmPostagemService
    {
        public ProcessoAdmPostagem ReceberARFisico(int processoAdmPostagemID, ReceberAR receberAR, UsuarioLogado usuarioLogado)
        {
            return ReceberAR(processoAdmPostagemID, receberAR, null, true, usuarioLogado);
        }

        public ProcessoAdmPostagem ReceberAR(int processoAdmPostagemID, ReceberAR receberAR, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            return ReceberAR(processoAdmPostagemID, receberAR, nomeBanco, false, usuarioLogado);
        }

        public ProcessoAdmPostagem ObterParaReceberAR(int processoAdmPostagemID, UsuarioLogado usuarioLogado)
        {
            var processoAdmPostagem = ObterPostagem(processoAdmPostagemID);
            if (!processoAdmPostagem.EhValido) return processoAdmPostagem;

            processoAdmPostagem.VerificaSePodeReceberAR(usuarioLogado);
            return processoAdmPostagem;
        }

        public ProcessoAdmPostagem ObterParaInformarDevolucaoARRecebido(int processoAdmPostagemID, UsuarioLogado usuarioLogado)
        {
            var processoAdmPostagem = ObterPostagem(processoAdmPostagemID);
            if (!processoAdmPostagem.EhValido) return processoAdmPostagem;

            processoAdmPostagem.VerificaSePodeInformarDevolucaoARRecebido(usuarioLogado);
            return processoAdmPostagem;
        }

        public ProcessoAdmPostagem InformarDevolucaoARRecebido(int processoAdmPostagemID, ReceberAR devolucaoRecebimentoAR, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var processoAdmPostagem = ObterPostagem(processoAdmPostagemID);
            if (!processoAdmPostagem.EhValido) return processoAdmPostagem;

            var motivoDevolucao = _motivoDevolucaoArRepository.ObterPorID((int)EMotivoDevolucaoAR.Devolvido_após_recebimento_do_AR);
            processoAdmPostagem.InformarDevolucaoARRecebido(devolucaoRecebimentoAR, motivoDevolucao, usuarioLogado);
            if (!processoAdmPostagem.EhValido) return processoAdmPostagem;

            using (var ts = new TransactionScope())
            {
                processoAdmPostagem = AnexarDocumentoReceberAR(processoAdmPostagem, devolucaoRecebimentoAR.Anexo, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!processoAdmPostagem.EhValido) return processoAdmPostagem;

                processoAdmPostagem.UltimoControlePostagem.AtribuirProcessoAdmDocumentoDevolucaoARRecebido(processoAdmPostagem.ProcessoAdministrativo.ObterUltimoDocumentoAtivo());
                processoAdmPostagem.EhValido = _repository.Atualizar(processoAdmPostagem);
                if (processoAdmPostagem.EhValido) ts.Complete();
            }

            processoAdmPostagem.AdicionarMensagem(processoAdmPostagem.EhValido ? "Devolução do AR recebido realizada com sucesso!" : "Não foi possível informar a devolução do AR recebido!", processoAdmPostagem.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return processoAdmPostagem;
        }

        private ProcessoAdmPostagem ReceberAR(int processoAdmPostagemID, ReceberAR receberAR, string nomeDoBancoArquivoAtivo, bool eHFisico, UsuarioLogado usuarioLogado)
        {
            var postagem = ObterParaReceberAR(processoAdmPostagemID, usuarioLogado);
            if (!postagem.EhValido) return postagem;

            if (!eHFisico)
            {
                postagem = VerificaSeInformouAnexoQuandoForExigido(receberAR, postagem);
                if (!postagem.EhValido) return postagem;
            }

            if (!receberAR.RecebeuAR)
            {
                postagem = ConfigurarEValidarMotivosDevolucao(receberAR, postagem);
                if (!postagem.EhValido) return postagem;
            }

            postagem.ReceberAROuSuaDevolucao(receberAR, usuarioLogado);
            if (!postagem.EhValido) return postagem;

            if (receberAR.Anexo != null && receberAR.Anexo.Arquivo.Length > 0)
            {
                using (var ts = new TransactionScope())
                {
                    postagem = AnexarDocumentoReceberAR(postagem, receberAR.Anexo, nomeDoBancoArquivoAtivo, usuarioLogado);
                    if (!postagem.EhValido) return postagem;

                    postagem.UltimoControlePostagem.AtribuirProcessoAdmDocumento(postagem.ProcessoAdministrativo.ObterUltimoDocumentoAtivo());
                    postagem.EhValido = _repository.Atualizar(postagem);
                    if (postagem.EhValido) ts.Complete();
                }
            }
            else
                postagem.EhValido = _repository.Atualizar(postagem);

            postagem.AdicionarMensagem(postagem.EhValido ? $"O AR: {postagem.UltimoControlePostagem.NumeroAR} recebido com sucesso!" : $"Não foi possível receber o AR: {postagem.UltimoControlePostagem.NumeroAR}!", postagem.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return postagem;
        }
        private ProcessoAdmPostagem AnexarDocumentoReceberAR(ProcessoAdmPostagem postagem, Anexo anexo, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var documento = _documentoService.ObterAtivoAutomaticoPorTipoDocumento(ETipoDocumentoAutomatico.Processo_Administrativo);
            if (!documento.EhValido)
            {
                postagem.AdicionarMensagens(documento.ObterMensagens());
                postagem.EhValido = false;
                return postagem;
            }

            var processoAdmDocumento = new ProcessoAdmDocumento
            (
                 postagem.ProcessoAdministrativoID,
                 postagem.UltimoControlePostagem?.ObterTituloParaAnexarDocumento(),
                 documento.DocumentoID,
                 anexo
            );

            postagem.ProcessoAdministrativo = _documentoProcessoAdministrativoService.AnexarDocumento(processoAdmDocumento, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (postagem.ProcessoAdministrativo.EhValido) return postagem;

            postagem.AdicionarMensagens(postagem.ProcessoAdministrativo.ObterMensagens());
            postagem.EhValido = false;
            return postagem;
        }
        private ProcessoAdmPostagem ConfigurarEValidarMotivosDevolucao(ReceberAR receberAR, ProcessoAdmPostagem postagem)
        {
            foreach (var motivoID in receberAR.MotivosDevolucao)
            {
                var motivo = _motivoDevolucaoArRepository.ObterPorID(motivoID);

                postagem.AdicionarMotivoDeDevolucaoNoControleDePostagem(motivo);

                if (!postagem.EhValido)
                    break;
            }

            return postagem;
        }
        private ProcessoAdmPostagem VerificaSeInformouAnexoQuandoForExigido(ReceberAR receberAR, ProcessoAdmPostagem postagem)
        {
            var possuiAnexo = receberAR.Anexo != null && receberAR.Anexo.Arquivo.Length > 0;

            if (receberAR.RecebeuAR && possuiAnexo) return postagem;

            if (possuiAnexo && receberAR.MotivosDevolucao.Any() && receberAR.MotivoNaoPermiteAnexo())
                postagem.AdicionarQuebraDeRegra($"Não é permitido informar anexo do AR quando o motivo da devolução for ({ EMotivoDevolucaoAR.AR_não_devolvido_pelos_correios.Descricao()})!");

            if (!possuiAnexo && receberAR.RecebeuAR || !possuiAnexo && receberAR.MotivosDevolucao.Any() && receberAR.MotivoExigeAnexo())
                postagem.AdicionarQuebraDeRegra("Informe o anexo do AR recebido dos correios!");

            return postagem;
        }
    }
}