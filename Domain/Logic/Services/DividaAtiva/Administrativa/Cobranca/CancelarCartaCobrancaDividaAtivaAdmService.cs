namespace Domain.Logic.Services.DividaAtiva.Administrativa
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using System.Transactions;

    public partial class DividaAtivaAdmService
    {
        public DividaAtiva CancelarCartaCobranca(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            using (var transacao = new TransactionScope())
            {
                dividaAtiva.CancelarCartaCobranca(usuarioLogado.UsuarioID);
                if (!dividaAtiva.EhValido) return dividaAtiva;

                if (dividaAtiva.DividaAtivaCobrancaValida.CartaCobranca.ProcessoAdmDocumentoID.HasValue)
                {
                    dividaAtiva = ExcluirDocumentoCartaCobranca(dividaAtiva, usuarioLogado);
                    if (!dividaAtiva.EhValido) return dividaAtiva;
                }

                dividaAtiva.RemoverUltimaCobrancaValida();
                dividaAtiva.EhValido = Repository.Atualizar(dividaAtiva);
                if (dividaAtiva.EhValido) transacao.Complete();
            }

            dividaAtiva.AdicionarMensagem(dividaAtiva.EhValido ? "Carta de Cobrança cancelada com sucesso!" : "Não foi possível cancelar a carta de cobrança!", dividaAtiva.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return dividaAtiva;
        }

        private DividaAtiva ExcluirDocumentoCartaCobranca(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            dividaAtiva.ProcessoAdministrativo = _documentoProcessoAdministrativoService.ExcluirDocumento(dividaAtiva.DividaAtivaCobrancaValida.CartaCobranca.ProcessoAdmDocumento, usuarioLogado);
            if (dividaAtiva.ProcessoAdministrativo.EhValido) return dividaAtiva;

            dividaAtiva.EhValido = false;
            dividaAtiva.AdicionarMensagens(dividaAtiva.ProcessoAdministrativo.ObterMensagens());
            return dividaAtiva;
        }
    }
}