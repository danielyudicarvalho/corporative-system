namespace Domain.Logic.Services.Processo.Administrativo
{
    using Commons.Util;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;
    using Entities.Processo.Administrativo.Documento;
    using System.Linq;
    using System.Transactions;
    public partial class DocumentoProcessoAdministrativoService
    {
        public ProcessoAdministrativo AnexarDocumento(ProcessoAdmDocumento processoAdmDocumento, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorId(processoAdmDocumento.ProcessoAdministrativoID);
            if (!processo.EhValido) return processo;

            var documento = documentoRepository.ObterPorID(processoAdmDocumento.DocumentoID);
            if (documento == null)
            {
                processo.AdicionarQuebraDeRegra("Documento não encontrado!");
                return processo;
            }

            var novoProcessoAdmDocumento = new ProcessoAdmDocumento(processoAdmDocumento.Titulo, processoAdmDocumento.DataCadastro, documento, processoAdmDocumento.Anexo, processo.AreaAtualID, usuarioLogado.UsuarioID);

            ConfigurarMetadadosEAnexarDocumentoAoProcessoAdm(processo, processoAdmDocumento, novoProcessoAdmDocumento, usuarioLogado);
            
            processo.AtribuirDocumentoEmVolume(usuarioLogado.UsuarioID);
            
            if (!processo.EhValido) return processo;

            using (var transacao = new TransactionScope())
            {
                processo.EhValido = Repository.Atualizar(processo);
                if (processo.EhValido)
                {
                    novoProcessoAdmDocumento.ConfiguraCadastroAnexo();
                    anexoService.Inserir(novoProcessoAdmDocumento.Anexo, nomeBanco, usuarioLogado);
                    processo.EhValido = novoProcessoAdmDocumento.Anexo.EhValido;

                    if (processo.EhValido)
                    {
                        novoProcessoAdmDocumento.AtribuirSumarioAnexoID();
                        processo.EhValido = novoProcessoAdmDocumento.EhValido && Repository.Atualizar(processo);
                    }
                    else
                        processo.AdicionarMensagens(novoProcessoAdmDocumento.Anexo.ObterMensagens());
                }

                if (!processo.EhValido)
                {
                    processo.AdicionarQuebraDeRegra($"Não foi possível anexar o documento {novoProcessoAdmDocumento.Titulo}!");
                    processo.LimparMensagem(ETipoMensagem.SUCESSO);
                    transacao.Dispose();
                }
                else
                {
                    processo.AdicionarMensagemDeSucesso($"Documento {novoProcessoAdmDocumento.Titulo} foi anexado com sucesso!");
                    processo.AdicionarMensagem($"Comprovante nº {novoProcessoAdmDocumento.ProcessoAdmDocumentoID} do documento {novoProcessoAdmDocumento.Titulo}!", ETipoMensagem.INFORMATIVO);
                    transacao.Complete();
                }
            }

            return processo;
        }

        public ProcessoAdministrativo AnexarDocumentoExistente(ProcessoAdmDocumento processoAdmDocumento, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorId(processoAdmDocumento.ProcessoAdministrativoID);
            if (!processo.EhValido) return processo;

            var documento = documentoRepository.ObterPorID(processoAdmDocumento.DocumentoID);
            if (documento == null)
            {
                processo.AdicionarQuebraDeRegra("Documento não encontrado!");
                return processo;
            }

            var sumario = sumarioAnexoRepository.ObterPorID(processoAdmDocumento.SumarioAnexoID);
            if (sumario == null)
            {
                processo.AdicionarQuebraDeRegra($"Não foi possível obter o arquivo {processoAdmDocumento.Titulo}!");
                return processo;
            }

            sumario.VerificaSeEstaComSituacao(ESituacaoSumarioAnexo.ATIVO);
            if (!sumario.EhValido)
            {
                processo.AdicionarQuebrasDeRegra(sumario.ObterMensagens());
                return processo;
            }

            var novoProcessoAdmDocumento = new ProcessoAdmDocumento(processoAdmDocumento.Titulo, processoAdmDocumento.DataCadastro, documento, sumario, processo.AreaAtualID, usuarioLogado.UsuarioID);

            ConfigurarMetadadosEAnexarDocumentoAoProcessoAdm(processo, processoAdmDocumento, novoProcessoAdmDocumento, usuarioLogado);

            processo.AtribuirDocumentoEmVolume(usuarioLogado.UsuarioID);

            if (!processo.EhValido) return processo;

            if (!Repository.Atualizar(processo))
                processo.AdicionarQuebraDeRegra($"Não foi possível anexar o documento {novoProcessoAdmDocumento.Titulo}!");
            else
            {
                processo.AdicionarMensagemDeSucesso($"Documento {novoProcessoAdmDocumento.Titulo} foi anexado com sucesso!");
                processo.AdicionarMensagem($"Comprovante nº {novoProcessoAdmDocumento.ProcessoAdmDocumentoID} do documento {novoProcessoAdmDocumento.Titulo}!", ETipoMensagem.INFORMATIVO);
            }

            return processo;
        }

        public ProcessoAdministrativo AnexarEmDocumentoPendente(ProcessoAdmDocumento processoAdmDocumento, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorId(processoAdmDocumento.ProcessoAdministrativoID);
            if (!processo.EhValido) return processo;

            processoAdmDocumento.Documento = documentoRepository.ObterPorID(processoAdmDocumento.DocumentoID);
            if (processoAdmDocumento.Documento == null)
            {
                processo.AdicionarQuebraDeRegra("Documento não encontrado!");
                return processo;
            }

            using (var transacao = new TransactionScope())
            {
                processoAdmDocumento.ConfiguraCadastroAnexo();
                anexoService.Inserir(processoAdmDocumento.Anexo, nomeBanco, usuarioLogado);
                if (!processoAdmDocumento.Anexo.EhValido)
                {
                    processo.AdicionarQuebrasDeRegra(processoAdmDocumento.Anexo.ObterMensagens());
                    return processo;
                }

                processo.AdicionarAnexoEmDocumentoExistente(processoAdmDocumento,usuarioLogado);

                if (!processo.EhValido) return processo;

                if (Repository.Atualizar(processo))
                {
                    processo.AdicionarMensagemDeSucesso($"Documento { processoAdmDocumento.Titulo} foi anexado com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    processo.AdicionarQuebraDeRegra($"Não foi possível anexar o documento { processoAdmDocumento.Titulo}!");
                    transacao.Dispose();
                }
            }

            return processo;
        }

        private void ConfigurarMetadadosEAnexarDocumentoAoProcessoAdm(ProcessoAdministrativo processo, ProcessoAdmDocumento processoAdmDocumentoTela, ProcessoAdmDocumento novoProcessoAdmDocumento, UsuarioLogado usuarioLogado)
        {

            foreach (var metadado in processoAdmDocumentoTela.Metadados.Where(m => m.TemValorPreenchido()))
            {
                metadado.Metadado = novoProcessoAdmDocumento.Documento.Metadados.FirstOrDefault(x => x.MetadadoID == metadado.MetadadoID);
                novoProcessoAdmDocumento.AdicionarMetadado(metadado);
            }

            if (!novoProcessoAdmDocumento.EhValido)
            {
                processo.AdicionarQuebrasDeRegra(novoProcessoAdmDocumento.ObterMensagens());
                return;
            }

            processo.AdicionarDocumentoAnexo(novoProcessoAdmDocumento, usuarioLogado);
        }
    }
}