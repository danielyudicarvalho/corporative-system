namespace Domain.Logic.Services.DividaAtiva.Administrativa.Cobranca
{
    using Commons.Util;
    using ConstantTypes.DividaAtiva;
    using ConstantTypes.Processo;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Service.Modules.DividaAtiva;
    using Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System;
    using System.Transactions;
    public class ProtestoDividaAtivaAdmService : BaseDividaAtivaService, IProtestoDividaAtivaAdmService
    {
        private readonly IArquivarDesarquivarProcessoAdministrativoService arquivarDesarquivarProcessoAdmService;

        public ProtestoDividaAtivaAdmService(IDividaAtivaRepository repository, IDividaAtivaMemoriaCalculoService dividaAtivaMemoriaCalculoService, IArquivarDesarquivarProcessoAdministrativoService arquivarDesarquivarProcessoAdmService) : base(repository, dividaAtivaMemoriaCalculoService)
        {
            this.arquivarDesarquivarProcessoAdmService = arquivarDesarquivarProcessoAdmService;
        }

        public DividaAtiva EnviarParaProtesto(int dividaAtivaID, DateTime dataEnvioProtesto, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.EnviarParaProtesto(dataEnvioProtesto, usuarioLogado.UsuarioID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.EhValido = Repository.Atualizar(dividaAtiva);
            dividaAtiva.AdicionarMensagem(dividaAtiva.EhValido ? "Data de envio para protesto informada com sucesso!" : "Não foi possível informar a data de envio para protesto!", dividaAtiva.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return dividaAtiva;
        }

        public DividaAtiva InformarCartorioEDataProtesto(int dividaAtivaID, DateTime dataProtesto, int cartorioID, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.InformarCartorioEDataProtesto(dataProtesto, cartorioID, usuarioLogado.UsuarioID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            if (Repository.Atualizar(dividaAtiva))
                dividaAtiva.AdicionarMensagem("Data do protesto informada com sucesso!", ETipoMensagem.SUCESSO);
            else
                dividaAtiva.AdicionarQuebraDeRegra("Não foi possível informar a data de envio para protesto!");

            return dividaAtiva;
        }

        public DividaAtiva InformarDataPagamentoCartorio(int dividaAtivaID, DateTime dataPagamentoCartorio, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.InformarDataPagamentoCartorio(dataPagamentoCartorio, usuarioLogado.UsuarioID);
            

            using (var transacao = new TransactionScope())
            {
                ArquivarProcessoAdm(dividaAtiva,usuarioLogado);

                if (!dividaAtiva.EhValido) return dividaAtiva;

                if (Repository.Atualizar(dividaAtiva))
                {
                    dividaAtiva.AdicionarMensagemDeSucesso("Data de pagamento em cartório informada com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    dividaAtiva.AdicionarQuebraDeRegra("Não foi possível informar a data de pagamento em cartório!");
                    transacao.Dispose();
                }
            }

            return dividaAtiva;
        }

        public DividaAtiva CancelarProtesto(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.CancelarProtesto(usuarioLogado.UsuarioID);

            if (!dividaAtiva.EhValido) return dividaAtiva;

            if (Repository.Atualizar(dividaAtiva))
                dividaAtiva.AdicionarMensagem("Protesto cancelado com sucesso!", ETipoMensagem.SUCESSO);
            else
                dividaAtiva.AdicionarQuebraDeRegra("Não foi possível cancelar o protesto!");

            return dividaAtiva;
        }

        private void ArquivarProcessoAdm(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {

            var processoAdm = arquivarDesarquivarProcessoAdmService.Arquivar(
                 dividaAtiva.ProcessoAdministrativoID,
                    EProcessoMotivo.Pagamento.ToInt32(),
                    EAcaoDividaAtiva.Pagamento_Informado_Em_Cartório.Descricao()
               , usuarioLogado);

            if(processoAdm.EhValido) return;

            dividaAtiva.AdicionarQuebrasDeRegra(processoAdm.ObterMensagens());
        }
    }
}