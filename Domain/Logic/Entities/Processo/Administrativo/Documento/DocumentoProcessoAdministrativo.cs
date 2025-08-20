namespace Domain.Logic.Entities.Processo.Administrativo
{
    using Administracao;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Processo.Administrativo;
    using Documento;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class ProcessoAdministrativo
    {
        public bool PossuiDocumentosNaoFinalizadosParaAreaAtua()
        {
            return DocumentosComSituacao(ESituacaoProcessoAdmDocumento.PENDENTE).Any(d => d.AreaCadastroID == AreaAtualID);
        }
        public void AdicionarDocumento(ProcessoAdmDocumento documento, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeAdicionarAlterarDocumento(usuarioLogado);
            if (!EhValido) return;

            documento.AreaCadastroID = AreaAtualID;
            documento.DataCadastro = Now;
            documento.UsuarioCadastroID = usuarioLogado.UsuarioID;
            documento.SituacaoValorID = ESituacaoProcessoAdmDocumento.PENDENTE;
            documento.GerarCodigoVerificador();
            documento.ValidarNovoDocumento();
            if (!documento.EhValido)
            {
                AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return;
            }

            Documentos.Add(documento);
            AtribuirUsuarioEDataAtualizacao(usuarioLogado.UsuarioID);
        }

        public void AlterarDocumento(ProcessoAdmDocumento documento, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeAdicionarAlterarDocumento(usuarioLogado);
            if (!EhValido) return;

            documento.ValidarAlterarDocumento();
            if (!documento.EhValido)
            {
                AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return;
            }

            var documentoAtualizar = Documentos.FirstOrDefault(d => d.ProcessoAdmDocumentoID == documento.ProcessoAdmDocumentoID);
            if (documentoAtualizar == null)
            {
                AdicionarQuebraDeRegra("Documento não encontrado!");
                return;
            }

            documentoAtualizar.Alterar(documento, usuarioLogado.UsuarioID);
            if (!documentoAtualizar.EhValido)
            {
                AdicionarQuebrasDeRegra(documentoAtualizar.ObterMensagens());
                return;
            }

            AtribuirUsuarioEDataAtualizacao(usuarioLogado.UsuarioID);
        }

        public void AdicionarDocumentoAnexo(ProcessoAdmDocumento documento, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeAnexarDocumento(usuarioLogado);

            if (!EhValido) return;

            if (documento.ValidarNovoDocumentoAnexo())
                Documentos.Add(documento);
            else
            {
                AdicionarMensagens(documento.ObterMensagens());
                EhValido = false;
            }
        }

        private void VerificaSePodeAnexarDocumento(UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            VerificaSeUsuarioPertenceAhAreaAtualDoProcesso(usuarioLogado);
            VerificaSeFoiRecebido();

            if (NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Restrito)
                VerificaSeUsuarioEstaNoNivelDeAcesso(usuarioLogado);
        }

        internal void VerificaSePodeSolicitarAssinatura(UsuarioLogado usuarioLogado)
        {

            VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            VerificaSePodeInteragirNoProcesso(usuarioLogado);

            if (PossuiDocumentosValidosParaMergePDF()) return;
            AdicionarQuebraDeRegra($"O porcesso {NumeroProtocoloFormatado} não possui documentos válidos (PDF, imagem ou texto) para solicitar assinatura!");

        }

        internal void ValidarQuantidadeDeDocumentosSolicitacaoAssinaturaEmLote(IList<int> documentos)
        {
            if (documentos == null || !documentos.Any())
            {
                AdicionarQuebraDeRegra("Informe ao menos um documento para assinatura!");
                return;
            }

            if(documentos.Count >  QuantidadeDeDocumentosPorVolume)
                AdicionarQuebraDeRegra($"Não é permitido solicitar assinatura de mais de {QuantidadeDeDocumentosPorVolume} documentos!");
        }


        public void AdicionarAnexoEmDocumentoExistente(ProcessoAdmDocumento documento, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeAnexarDocumento(usuarioLogado);

            if (!EhValido) return;

            var documentoBD = Documentos.LastOrDefault(x => x.ProcessoAdmDocumentoID == documento.ProcessoAdmDocumentoID);

            if (documentoBD == null)
            {
                AdicionarQuebraDeRegra("O documento não foi encontrado para anexar!");
                return;
            }

            documentoBD.AlterarAnexandoDocumento(documento, usuarioLogado.UsuarioID);

            if (documentoBD.EhValido)
                documentoBD.Finalizar(usuarioLogado.UsuarioID);

            AtribuirDocumentoEmVolume(usuarioLogado.UsuarioID);

            if (documentoBD.ValidarNovoDocumentoAnexo()) return;

            AdicionarQuebrasDeRegra(documentoBD.ObterMensagens());
        }

        public void FinalizarDocumento(int processoAdmDocumentoID, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeFinalizarDocumento(processoAdmDocumentoID, usuarioLogado);
            if (!EhValido) return;

            var documento = Documentos.First(d => d.ProcessoAdmDocumentoID == processoAdmDocumentoID);
            documento.Finalizar(usuarioLogado.UsuarioID);
            AtribuirUsuarioEDataAtualizacao(usuarioLogado.UsuarioID);
            AtribuirDocumentoEmVolume(usuarioLogado.UsuarioID);
            if (documento.EhValido) return;

            AdicionarQuebrasDeRegra(documento.ObterMensagens());
        }

        public void ExcluirDocumento(int processoAdmDocumentoID, UsuarioLogado usuarioLogado)
        {
            if (!ValidarExclusaoDeDocumento(processoAdmDocumentoID, usuarioLogado)) return;

            var documento = Documentos.First(x => x.ProcessoAdmDocumentoID == processoAdmDocumentoID);
            documento.Excluir(usuarioLogado);
            AdicionarMensagens(documento.ObterMensagens());

            if (documento.EhValido) return;

            EhValido = false;
        }

        public void SolicitarAssinaturaDocumento(IList<int> usuariosIDs, ProcessoAdmControleAssinatura processoAdmControleAssinatura, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeSolicitarAssinatura(usuarioLogado);
            if (!EhValido) return;

            var documento = Documentos.First(t => t.ProcessoAdmDocumentoID == processoAdmControleAssinatura.ProcessoAdmDocumentoID);

            foreach (var usuario in usuariosIDs)
            {
                documento.AdicionarControleAssinatura(new ProcessoAdmControleAssinatura(usuarioLogado.UsuarioID, usuario, processoAdmControleAssinatura.TipoAssinaturaValorID, AreaAtualID));
                if (documento.EhValido) continue;

                AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return;
            }

            AtribuirUsuarioEDataAtualizacao(usuarioLogado.UsuarioID);
        }

        public void CancelarSolicitacaoAssinaturaDocumento(ProcessoAdmControleAssinatura processoAdmControleAssinatura, UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            VerificaSePodeInteragirNoProcesso(usuarioLogado);
            VerificaSeDocumentoPertenceAoProcesso(processoAdmControleAssinatura.ProcessoAdmDocumentoID);
            if (!EhValido) return;

            var documento = Documentos.First(t => t.ProcessoAdmDocumentoID == processoAdmControleAssinatura.ProcessoAdmDocumentoID);
            documento.CancelarControleAssinatura(processoAdmControleAssinatura.ProcessoAdmControleAssinaturaID, usuarioLogado.UsuarioID);
            if (documento.EhValido) return;

            AdicionarQuebrasDeRegra(documento.ObterMensagens());
        }

        public void AtribuirInformacaoParaAssinatura(ProcessoAdmControleAssinatura processoAdmControleAssinatura, UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            VerificaSePodeInteragirNoProcesso(usuarioLogado);
            VerificaSeDocumentoPertenceAoProcesso(processoAdmControleAssinatura.ProcessoAdmDocumentoID);
            if (!EhValido) return;

            var documento = Documentos.First(t => t.ProcessoAdmDocumentoID == processoAdmControleAssinatura.ProcessoAdmDocumentoID);
            documento.AtribuirInformacaoParaAssinatura(processoAdmControleAssinatura, usuarioLogado.UsuarioID);
            if (documento.EhValido) return;

            AdicionarQuebrasDeRegra(documento.ObterMensagens());
        }

        public void AssinarDocumento(ProcessoAdmControleAssinatura processoAdmControleAssinatura, Usuario usuario, Cargo cargo, UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            VerificaSeDocumentoPertenceAoProcesso(processoAdmControleAssinatura.ProcessoAdmDocumentoID);
            if (NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Restrito) VerificaSeUsuarioEstaNoNivelDeAcesso(usuarioLogado);
            if (!EhValido) return;

            var documento = Documentos.First(t => t.ProcessoAdmDocumentoID == processoAdmControleAssinatura.ProcessoAdmDocumentoID);
            documento.Assinar(processoAdmControleAssinatura.ProcessoAdmControleAssinaturaID, usuario, cargo, usuarioLogado.GrupoAcessoID);
            if (documento.EhValido)
            {
                if (new[] { ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL, ETipoAssinaturaDocumento.CERTIFICADO_GOVBR }.Contains(processoAdmControleAssinatura.TipoAssinaturaValorID))
                {
                    documento.InformarSumarioAnexoDaAssinatura(processoAdmControleAssinatura.ProcessoAdmControleAssinaturaID, processoAdmControleAssinatura.Documento.Anexo.SumarioAnexo?.SumarioAnexoID ?? 0);
                    if (documento.EhValido) documento.DesbloquearAssinatura();
                }
            }

            if (!documento.EhValido)
            {
                AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return;
            }

            AtribuirUsuarioEDataAtualizacao(usuarioLogado.UsuarioID);
        }

        public void BloquearDocumentoParaAssinatura(int processoAdmDocumentoID, int usuarioID)
        {
            VerificaSeDocumentoPertenceAoProcesso(processoAdmDocumentoID);
            if (!EhValido) return;

            var documento = Documentos.First(x => x.ProcessoAdmDocumentoID == processoAdmDocumentoID);
            documento.BloquearParaAssinatura(usuarioID);
            if (documento.EhValido) return;

            AdicionarQuebrasDeRegra(documento.ObterMensagens());
        }

        public void AnexarProcesso(ProcessoAdministrativo processoAnexo, UsuarioLogado usuarioLogado)
        {
            if (!ValidarAnexarProcesso(processoAnexo, usuarioLogado)) return;

            foreach (var documento in processoAnexo.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO))
            {
                var novoDocumento = documento.Clone();
                novoDocumento.UsuarioCadastroID = usuarioLogado.UsuarioID;
                Documentos.Add(novoDocumento);
            }

            AtribuirDocumentoEmVolume(usuarioLogado.UsuarioID);
            if (!EhValido) return;

            processoAnexo.ProcessoAdministrativoAnexadoID = ProcessoAdministrativoID;
            processoAnexo.ProcessoAdministrativoAnexado = this;
            processoAnexo.Descricao = NumeroProtocoloFormatado;
            processoAnexo.AtribuirSituacao(ESituacaoProcessoAdministrativo.ANEXADO, usuarioLogado.UsuarioID);
            processoAnexo.AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(EAcaoProcessoAdministrativo.Anexado, usuarioLogado.UsuarioID);
            if (processoAnexo.EhValido)
            {
                ProcessosAnexos.Add(processoAnexo);
                AtribuirUsuarioEDataAtualizacao(usuarioLogado.UsuarioID);
                return;
            }

            AdicionarQuebrasDeRegra(processoAnexo.ObterMensagens());
        }

        public void RemoverProcessoAnexo(int processoAnexoID, UsuarioLogado usuarioLogado)
        {
            var processoAnexo = ProcessosAnexos.FirstOrDefault(x => x.ProcessoAdministrativoID == processoAnexoID);

            if (!ValidarRemoverProcessoAnexo(processoAnexo, usuarioLogado)) return;

            processoAnexo.Descricao = NumeroProtocoloFormatado;
            processoAnexo.AtribuirSituacao(ESituacaoProcessoAdministrativo.ATIVO, usuarioLogado.UsuarioID);
            processoAnexo.AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(EAcaoProcessoAdministrativo.Anexo_Removido, usuarioLogado.UsuarioID);

            if (!processoAnexo.EhValido)
            {
                AdicionarQuebrasDeRegra(processoAnexo.ObterMensagens());
                return;
            }

            foreach (var documento in DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .Where(x => x.ProcessoAdministrativoOrigemID == processoAnexoID))
            {
                documento.Excluir(usuarioLogado.UsuarioID);
                if (documento.EhValido) continue;

                AdicionarQuebrasDeRegra(documento.ObterMensagens());
                break;
            }

            if (!EhValido) return;

            AtribuirUsuarioEDataAtualizacao(usuarioLogado.UsuarioID);
            processoAnexo.ProcessoAdministrativoAnexado = null;
            processoAnexo.ProcessoAdministrativoAnexadoID = null;
        }

        public ProcessoAdmDocumento ObterUltimoDocumentoAtivo()
        {
            return DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).LastOrDefault();
        }

        public ProcessoAdmDocumento ObterDocumentoAtivoPorSumarioAnexoID(int sumarioAnexoID)
        {
            return DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).LastOrDefault(x => x.SumarioAnexoID == sumarioAnexoID);
        }

        public ProcessoAdmDocumento ObterPorCodigoVerificador(string codigo)
        {
            return Documentos.LastOrDefault(x => x.CodigoVerificador == codigo);
        }

        public void VerificaSePodeAdicionarAlterarDocumento(UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!EhValido) return;

            VerificaSePodeInteragirNoProcesso(usuarioLogado);
        }

        public void VerificaSePodeGerarPdfDoProcesso(UsuarioLogado usuarioLogado)
        {
            //VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            //if (!EhValido) return;

            if (NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Restrito) VerificaSeUsuarioEstaNoNivelDeAcesso(usuarioLogado);
        }

        public void VerificaSePossuiDocumentosParaGerarPdf()
        {
            var documentosAtivos = DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).ToList();
            if (documentosAtivos.Any() && documentosAtivos.Any(d => !d.EhAnexo) || documentosAtivos.Any(d => d.EhAnexo
                                                                                                             //&& d.Anexo != null 
                                                                                                             && d.SumarioAnexo.PodeConverterEmPdf())) return;

            AdicionarQuebraDeRegra($"O processo {NumeroProtocoloFormatado} não possui documentos para a geração do pdf!");
        }

        private void VerificaSeDocumentoPertenceAoProcesso(int processoAdmDocumentoID)
        {
            if (Documentos.All(x => x.ProcessoAdmDocumentoID != processoAdmDocumentoID))
                AdicionarQuebraDeRegra($"Documento não pertence ao processo administrativo {NumeroProtocoloFormatado}!");
        }

        private void VerificaSePodeFinalizarDocumento(int processoAdmDocumentoID, UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!EhValido) return;

            VerificaSePodeInteragirNoProcesso(usuarioLogado);
            if (!EhValido) return;

            if (Documentos.All(d => d.ProcessoAdmDocumentoID != processoAdmDocumentoID))
                AdicionarQuebraDeRegra("Documento não localizado!");
        }

        private bool ValidarExclusaoDeDocumento(int processoAdmDocumentoID, UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            VerificaSeUsuarioPertenceAhAreaAtualDoProcesso(usuarioLogado);
            VerificaSeFoiRecebido();

            if (NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Restrito)
                VerificaSeUsuarioEstaNoNivelDeAcesso(usuarioLogado);

            VerificaSeDocumentoPertenceAoProcesso(processoAdmDocumentoID);
            return EhValido;
        }

        private bool ValidarAnexarProcesso(ProcessoAdministrativo processoAnexo, UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            VerificaSePodeInteragirNoProcesso(usuarioLogado);

            if (processoAnexo == null || processoAnexo.ProcessoAdministrativoID == 0)
            {
                AdicionarQuebraDeRegra("Processo não encontrado!");
                return EhValido;
            }

            processoAnexo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            processoAnexo.VerificaSePodeInteragirNoProcesso(usuarioLogado);
            if (!processoAnexo.EhValido) AdicionarQuebrasDeRegra(processoAnexo.ObterMensagens());

            if (processoAnexo.NumeroProtocolo.Equals(NumeroProtocolo))
                AdicionarQuebraDeRegra("Não é permitido anexar o processo nele mesmo!");

            if (!processoAnexo.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Any())
                AdicionarQuebraDeRegra("O processo a ser anexado deve possuir documento(s) ativo(s)!");

            if (processoAnexo.DataCadastro < DataCadastro)
                AdicionarQuebraDeRegra("O anexo não é permitido, pois o processo que se deseja anexar é mais antigo que o processo atual.");

            return EhValido;
        }


        private bool ValidarRemoverProcessoAnexo(ProcessoAdministrativo processoAnexo, UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            VerificaSePodeInteragirNoProcesso(usuarioLogado);
            if (processoAnexo == null || processoAnexo.ProcessoAdministrativoID == 0)
            {
                AdicionarQuebraDeRegra("Processo não encontrado!");
                return EhValido;
            }
            processoAnexo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ANEXADO);
            processoAnexo.VerificaSePodeInteragirNoProcesso(usuarioLogado);
            if (!processoAnexo.EhValido)
            {
                AdicionarMensagens(processoAnexo.ObterMensagens());
                EhValido = false;
            }

            return EhValido;
        }
    }
}