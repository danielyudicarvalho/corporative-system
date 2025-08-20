namespace Domain.Logic.Services.DividaAtiva.Administrativa.Cobranca
{
    using Commons.Util;
    using ConstantTypes.Cadastro.Arquivo;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.DividaAtiva;
    using Entities.Processo.Administrativo.Documento;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Service.Modules.Cadastro.Arquivo;
    using Interfaces.Service.Modules.DividaAtiva;
    using Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System.Transactions;
    using static System.DateTime;

    public class CartaCobrancaDividaAtivaService : BaseDividaAtivaService, ICartaCobrancaDividaAtivaService
    {
        private readonly IDocumentoProcessoAdministrativoService _documentoProcessoAdmService;
        private readonly IDocumentoService _documentoService;

        public CartaCobrancaDividaAtivaService(IDividaAtivaRepository repository, IDividaAtivaMemoriaCalculoService dividaAtivaMemoriaCalculoService, IDocumentoProcessoAdministrativoService documentoProcessoAdmService, IDocumentoService documentoService) : base(repository, dividaAtivaMemoriaCalculoService)
        {
            _documentoProcessoAdmService = documentoProcessoAdmService;
            _documentoService = documentoService;
        }

        public DividaAtiva ObterParaGerarCartaCobranca(int dividaAtivaID)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.VerificaSePodeGerarCartaDeCobranca();
            return dividaAtiva;
        }

        public DividaAtiva Gerar(int dividaAtivaID, DividaAtivaCartaCobranca cartaCobranca, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            cartaCobranca.DataEmissao = Now;
            var cobranca = new DividaAtivaCobranca(cartaCobranca, dividaAtiva.ObterProximaOrdemParaGerarCobranca(), usuarioLogado.UsuarioID);

            GerarEAdicionaMemoriaDeCalculoNaCobranca(usuarioLogado, dividaAtiva, cobranca);
            if (!cobranca.EhValido) return dividaAtiva;

            dividaAtiva.GerarCartaDeCobranca(cobranca, usuarioLogado.UsuarioID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            if (Repository.Atualizar(dividaAtiva))
                dividaAtiva.AdicionarMensagem("Carta de Cobrança gerada com sucesso!", ETipoMensagem.SUCESSO);
            else
                dividaAtiva.AdicionarQuebraDeRegra("Não foi possível gerar a Carta de Cobrança!");

            return dividaAtiva;
        }

        public DividaAtiva InformarAnexoECriarVinculoDePostagem(int dividaAtivaID, Anexo anexo, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var divida = ObterPorID(dividaAtivaID);
            if (!divida.EhValido) return divida;

            var documento = _documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(divida.ProcessoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Processo_Administrativo);
            if (!documento.EhValido)
            {
                divida.AdicionarMensagens(documento.ObterMensagens());
                divida.EhValido = false;
                return divida;
            }

            using (var ts = new TransactionScope())
            {
                var processoAdministrativo = _documentoProcessoAdmService.AnexarDocumento(new ProcessoAdmDocumento(divida.ProcessoAdministrativoID, "Carta de Cobrança", documento.DocumentoID, anexo), nomeBanco, usuarioLogado);
                if (!processoAdministrativo.EhValido)
                {
                    divida.AdicionarMensagens(processoAdministrativo.ObterMensagens());
                    divida.EhValido = false;
                    ts.Dispose();
                    return divida;
                }

                divida.InformarProcessoAdmDocumentoECriarVinculoDePostagemNaCartaDeCobranca(processoAdministrativo.ObterUltimoDocumentoAtivo().ProcessoAdmDocumentoID, usuarioLogado.UsuarioID);
                if (divida.EhValido && Repository.Atualizar(divida))
                {
                    divida.AdicionarMensagem("PDF da Carta de Cobrança gerada com sucesso!", ETipoMensagem.SUCESSO);
                    ts.Complete();
                }
                else
                {
                    divida.AdicionarQuebraDeRegra("Não foi possível gerar o PDF da Carta de Cobrança!");
                    ts.Dispose();
                }
            }

            return divida;
        }
    }
}