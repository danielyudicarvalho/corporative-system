namespace Domain.Logic.Services.DividaAtiva.Administrativa.Cobranca
{
    using System.Transactions;
    using Commons.Util;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using static System.DateTime;
    public class NotificacaoInscricaoDividaAtivaService : BaseDividaAtivaService, INotificacaoInscricaoDividaAtivaService
    {

        private readonly IDocumentoProcessoAdministrativoService documentoProcessoAdmService;
        private readonly IDocumentoService documentoService;

        public NotificacaoInscricaoDividaAtivaService(IDividaAtivaRepository repository, IDividaAtivaMemoriaCalculoService dividaAtivaMemoriaCalculoService, IDocumentoProcessoAdministrativoService documentoProcessoAdmService, IDocumentoService documentoService) : base(repository, dividaAtivaMemoriaCalculoService)
        {
            this.documentoProcessoAdmService = documentoProcessoAdmService;
            this.documentoService = documentoService;
        }

        public DividaAtiva ObterParaGerarNotificacaoInscricao(int dividaAtivaID)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.VerificaSePodeGerarNotificacaoInscricao();
            return dividaAtiva;
        }

        public DividaAtiva GerarNotificacaoInscricao(int dividaAtivaID, DividaAtivaNotificacaoInscricao notificacao, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            
            if (!dividaAtiva.EhValido) return dividaAtiva;

            var cobranca = new DividaAtivaCobranca(notificacao.EnderecoCorrespondenciaID > 0
                ? new DividaAtivaNotificacaoInscricao(notificacao.EnderecoCorrespondenciaID)
                : new DividaAtivaNotificacaoInscricao(notificacao.EnderecoCorrespondencia,usuarioLogado.UsuarioID), dividaAtiva.ObterProximaOrdemParaGerarCobranca(), usuarioLogado.UsuarioID);

            GerarEAdicionaMemoriaDeCalculoNaCobranca(usuarioLogado, dividaAtiva, cobranca);
            
            if (!cobranca.EhValido) return dividaAtiva;

            dividaAtiva.GerarNotificacaoInscricao(cobranca, usuarioLogado.UsuarioID);

            if (!dividaAtiva.EhValido) return dividaAtiva;

            if (Repository.Atualizar(dividaAtiva))
                dividaAtiva.AdicionarMensagemDeSucesso("Notificação de inscrição gerada com sucesso!");
            else
                dividaAtiva.AdicionarQuebraDeRegra("Não foi possível gerar a Notificação de inscrição!");

            return dividaAtiva;
        }

        public DividaAtiva InformarAnexoECriarVinculoDePostagem(int dividaAtivaID, Anexo anexo, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var divida = ObterPorID(dividaAtivaID);
            if (!divida.EhValido) return divida;

            var documento = documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(divida.ProcessoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Processo_Administrativo);
            if (!documento.EhValido)
            {
                divida.AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return divida;
            }

            using (var ts = new TransactionScope())
            {
                var processoAdministrativo = documentoProcessoAdmService.AnexarDocumento(new ProcessoAdmDocumento(divida.ProcessoAdministrativoID, "Notificação de Inscrição", documento.DocumentoID, anexo), nomeBanco, usuarioLogado);
                if (!processoAdministrativo.EhValido)
                {
                    divida.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
                    ts.Dispose();
                    return divida;
                }

                divida.InformarProcessoAdmDocumentoECriarVinculoDePostagemNaNotificacaoInscricao(processoAdministrativo.ObterUltimoDocumentoAtivo().ProcessoAdmDocumentoID, usuarioLogado.UsuarioID);
                if (divida.EhValido && Repository.Atualizar(divida))
                {
                    divida.AdicionarMensagem("PDF da Notificação de inscrição gerada com sucesso!", ETipoMensagem.SUCESSO);
                    ts.Complete();
                }
                else
                {
                    divida.AdicionarQuebraDeRegra("Não foi possível gerar o PDF da Notificação de inscrição!");
                    ts.Dispose();
                }
            }

            return divida;
        }

        public DividaAtiva CancelarNotificacaoInscricao(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.CancelarNotificacaoInscricao(usuarioLogado.UsuarioID);

            if (!dividaAtiva.EhValido) return dividaAtiva;

            if (Repository.Atualizar(dividaAtiva))
                dividaAtiva.AdicionarMensagemDeSucesso("Notificação de inscrição cancelada com sucesso!");
            else
                dividaAtiva.AdicionarQuebraDeRegra("Não foi possível cancelar a Notificação de inscrição!");

            return dividaAtiva;
        }
    }
}
