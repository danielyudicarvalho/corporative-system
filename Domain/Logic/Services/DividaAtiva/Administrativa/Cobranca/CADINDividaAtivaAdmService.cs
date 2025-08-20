namespace Domain.Logic.Services.DividaAtiva.Administrativa.Cobranca
{
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Service.Modules.DividaAtiva;
    using Interfaces.Service.Modules.DividaAtiva.Administrativo;

    public class CADINDividaAtivaAdmService : BaseDividaAtivaService, ICADINDividaAtivaAdmService
    {
        public CADINDividaAtivaAdmService(IDividaAtivaRepository repository, IDividaAtivaMemoriaCalculoService dividaAtivaMemoriaCalculoService) : base(repository, dividaAtivaMemoriaCalculoService)
        {
        }

        public DividaAtiva Enviar(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            var cadin = new DividaAtivaCobranca(new DividaAtivaCADIN(), dividaAtiva.ObterProximaOrdemParaGerarCobranca(), usuarioLogado.UsuarioID);
            GerarEAdicionaMemoriaDeCalculoNaCobranca(usuarioLogado, dividaAtiva, cadin);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.EnviarParaCADIN(cadin, usuarioLogado.UsuarioID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            if (Repository.Atualizar(dividaAtiva))
                dividaAtiva.AdicionarMensagemDeSucesso("Processo enviado ao CADIN com sucesso!");
            else
                dividaAtiva.AdicionarQuebraDeRegra("Não foi possível enviar o processo para o CADIN!");

            return dividaAtiva;
        }

        public DividaAtiva InformarDataCADIN(int dividaAtivaID, DividaAtivaCADINHistorico informarDataCADINTela, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.InformarDataCADIN(informarDataCADINTela, usuarioLogado.UsuarioID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            if (Repository.Atualizar(dividaAtiva))
                dividaAtiva.AdicionarMensagemDeSucesso("Informações do CADIN atualizadas com sucesso!");
            else
                dividaAtiva.AdicionarQuebraDeRegra("Não foi possível atualizar as informações do CADIN!");

            return dividaAtiva;
        }
    }
}