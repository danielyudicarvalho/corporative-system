namespace Domain.Logic.Services.DividaAtiva.Administrativa.Fisica
{
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    public partial class DividaAtivaAdmFisicaService
    {
        public DividaAtiva InformarCadin(int dividaAtivaID, bool foiEnviadoAoCadin, DividaAtivaCADIN cadin, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterParaInformarDadosDosPassosMaioresQue2(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            if (foiEnviadoAoCadin)
                dividaAtiva.InformarCADIN(cadin, usuarioLogado.UsuarioID);
            else
                dividaAtiva.ExcluirCADIN(usuarioLogado.UsuarioID);

            if (!dividaAtiva.EhValido) return dividaAtiva;

            if (_repository.Atualizar(dividaAtiva))
                dividaAtiva.AdicionarMensagemDeSucesso("Informações do CADIN salvas com sucesso!");
            else
                dividaAtiva.AdicionarQuebraDeRegra("Não foi possível salvar as informações do CADIN!");

            return dividaAtiva;
        }
    }
}