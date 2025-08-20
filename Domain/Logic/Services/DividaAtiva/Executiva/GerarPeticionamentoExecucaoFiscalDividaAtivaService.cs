namespace Domain.Logic.Services.DividaAtiva.Executiva
{
    using Commons.Util;
    using ConstantTypes.Cadastro.Arquivo;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.DividaAtiva.Executiva;
    using Entities.Processo.Administrativo.Documento;
    using System.Transactions;
    public partial class DividaAtivaCobrancaExecucaoFiscalService
    {
        public DividaAtivaCobrancaExecucaoFiscal GerarPeticionamento(int dividaAtivaCobrancaExecucaoFiscalID, Anexo anexoPeticao, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var dividaAtivaCobrancaExecucaoFiscal = ObterPorID(dividaAtivaCobrancaExecucaoFiscalID);
            if (!dividaAtivaCobrancaExecucaoFiscal.EhValido) return dividaAtivaCobrancaExecucaoFiscal;

            var documento = ObterAtivoAutomaticoPorServicoIDTipoDocumentoParaInformarAnexo(dividaAtivaCobrancaExecucaoFiscal);
            if (!dividaAtivaCobrancaExecucaoFiscal.EhValido) return dividaAtivaCobrancaExecucaoFiscal;

            using (var transacao = new TransactionScope())
            {
                dividaAtivaCobrancaExecucaoFiscal = AnexarDocumento(dividaAtivaCobrancaExecucaoFiscal, documento, anexoPeticao, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!dividaAtivaCobrancaExecucaoFiscal.EhValido) return dividaAtivaCobrancaExecucaoFiscal;

                dividaAtivaCobrancaExecucaoFiscal.InformarAnexoPeticao(dividaAtivaCobrancaExecucaoFiscal.ProcessoAdministrativo.ObterUltimoDocumentoAtivo(), usuarioLogado.UsuarioID);
                if (!dividaAtivaCobrancaExecucaoFiscal.EhValido) return dividaAtivaCobrancaExecucaoFiscal;

                dividaAtivaCobrancaExecucaoFiscal.EhValido = _repository.Atualizar(dividaAtivaCobrancaExecucaoFiscal);
                if (dividaAtivaCobrancaExecucaoFiscal.EhValido) transacao.Complete();
            }

            dividaAtivaCobrancaExecucaoFiscal.AdicionarMensagem(dividaAtivaCobrancaExecucaoFiscal.EhValido ? "Peticionamento gerado com sucesso!" : "Não foi possível gerar o peticionamento!", dividaAtivaCobrancaExecucaoFiscal.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return dividaAtivaCobrancaExecucaoFiscal;
        }

        private DividaAtivaCobrancaExecucaoFiscal AnexarDocumento(DividaAtivaCobrancaExecucaoFiscal dividaAtivaCobrancaExecucaoFiscal, Documento documento, Anexo anexo, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var processoAdmDocumento = new ProcessoAdmDocumento
            (
                 dividaAtivaCobrancaExecucaoFiscal.ProcessoAdministrativoID ?? 0,
                 "Petição",
                 documento.DocumentoID,
                 anexo
            );

            dividaAtivaCobrancaExecucaoFiscal.ProcessoAdministrativo = documentoProcessoAdministrativoService.AnexarDocumento(processoAdmDocumento, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (dividaAtivaCobrancaExecucaoFiscal.ProcessoAdministrativo.EhValido) return dividaAtivaCobrancaExecucaoFiscal;

            dividaAtivaCobrancaExecucaoFiscal.AdicionarMensagens(dividaAtivaCobrancaExecucaoFiscal.ProcessoAdministrativo.ObterMensagens());
            dividaAtivaCobrancaExecucaoFiscal.EhValido = false;
            return dividaAtivaCobrancaExecucaoFiscal;
        }
        private Documento ObterAtivoAutomaticoPorServicoIDTipoDocumentoParaInformarAnexo(DividaAtivaCobrancaExecucaoFiscal dividaAtivaCobrancaExecucaoFiscal)
        {
            var documento = documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(dividaAtivaCobrancaExecucaoFiscal.ProcessoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Processo_Administrativo);
            if (documento.EhValido) return documento;

            dividaAtivaCobrancaExecucaoFiscal.AdicionarMensagens(documento.ObterMensagens());
            dividaAtivaCobrancaExecucaoFiscal.EhValido = false;
            return documento;
        }
    }
}