namespace Domain.Logic.Services.Processo.Administrativo.ControlePostagem
{
    using Commons.Util;
    using ConstantTypes.Cadastro.Arquivo;
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo.Documento;
    using Entities.Processo.Administrativo.Postagem;
    using System.Transactions;

    public partial class ProcessoAdmPostagemService
    {
        public ProcessoAdmPostagem ObterParaInformarPublicacaoDiarioOficial(int processoAdmPostagemID, UsuarioLogado usuarioLogado)
        {
            var processoAdmPostagem = ObterPostagem(processoAdmPostagemID);
            if (!processoAdmPostagem.EhValido) return processoAdmPostagem;

            processoAdmPostagem.VerificaSePodeInformarPublicacaoDiarioOficial(usuarioLogado);
            return processoAdmPostagem;
        }

        public ProcessoAdmPostagem InformarPublicacaoDiarioOficial(ProcessoAdmPostagem processoAdmPostagemTela, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var processoAdmPostagemBD = ObterParaInformarPublicacaoDiarioOficial(processoAdmPostagemTela.ProcessoAdmPostagemID, usuarioLogado);
            if (!processoAdmPostagemBD.EhValido) return processoAdmPostagemBD;

            processoAdmPostagemTela.AtribuirDataLimite(processoAdmPostagemBD.DataLimite);
            processoAdmPostagemTela.EstadoValidoInformarPublicacaoDiarioOficial();
            if (!processoAdmPostagemTela.EhValido) return processoAdmPostagemTela;

            using (var transacao = new TransactionScope())
            {
                processoAdmPostagemBD = AnexarPublicaoDiarioOficial(processoAdmPostagemBD, processoAdmPostagemTela.ProcessoAdmDocumentoDiarioOficial, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!processoAdmPostagemBD.EhValido)
                {
                    processoAdmPostagemBD.LimparMensagem(ETipoMensagem.SUCESSO);
                    return processoAdmPostagemBD;
                }

                processoAdmPostagemBD.ConfigurarCamposParaInformarPublicacaoDiarioOficial(processoAdmPostagemTela, usuarioLogado.UsuarioID);
                processoAdmPostagemBD.EhValido = _repository.Atualizar(processoAdmPostagemBD);

                if (processoAdmPostagemBD.EhValido) transacao.Complete();
            }

            processoAdmPostagemBD.AdicionarMensagem(processoAdmPostagemBD.EhValido ? $"Publicação em diário oficial informada com sucesso para o interessado {processoAdmPostagemBD.Pessoa.Nome}!" : $"Não foi possível informar a publicação em diário oficial para o interessado {processoAdmPostagemBD.Pessoa.Nome}!", processoAdmPostagemBD.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return processoAdmPostagemBD;
        }

        private ProcessoAdmPostagem AnexarPublicaoDiarioOficial(ProcessoAdmPostagem processoAdmPostagem, ProcessoAdmDocumento processoAdmDocumento, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var documento = _documentoService.ObterAtivoAutomaticoPorTipoDocumento(ETipoDocumentoAutomatico.Processo_Administrativo);
            if (!documento.EhValido)
            {
                processoAdmPostagem.EhValido = false;
                processoAdmPostagem.AdicionarMensagens(documento.ObterMensagens());
                return processoAdmPostagem;
            }

            var nomeTituloAnexo = "Diário Oficial";
            processoAdmDocumento.ProcessoAdministrativoID = processoAdmPostagem.ProcessoAdministrativoID;
            processoAdmDocumento.Titulo = nomeTituloAnexo;
            processoAdmDocumento.DocumentoID = documento.DocumentoID;
            processoAdmDocumento.Anexo.NomeArquivo = $"{nomeTituloAnexo}.pdf";
            processoAdmPostagem.ProcessoAdministrativo = _documentoProcessoAdministrativoService.AnexarDocumento(processoAdmDocumento, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (!processoAdmPostagem.ProcessoAdministrativo.EhValido)
            {
                processoAdmPostagem.EhValido = false;
                processoAdmPostagem.AdicionarMensagens(processoAdmPostagem.ProcessoAdministrativo.ObterMensagens());
                return processoAdmPostagem;
            }
            processoAdmPostagem.ProcessoAdmDocumentoDiarioOficial = processoAdmPostagem.ProcessoAdministrativo.ObterUltimoDocumentoAtivo();
            processoAdmPostagem.ProcessoAdmDocumentoDiarioOficialID = processoAdmPostagem.ProcessoAdmDocumentoDiarioOficial.ProcessoAdmDocumentoID;
            return processoAdmPostagem;
        }
    }
}