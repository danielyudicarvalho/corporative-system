namespace Domain.Logic.Services.DividaAtiva.Administrativa.Fisica
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;

    public partial class DividaAtivaAdmFisicaService
    {
        public DividaAtiva SalvarDadosPasso3(int dividaAtivaID, DividaAtivaCartaCobranca cartaCobranca, decimal valor, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterParaInformarDadosDosPassosMaioresQue2(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;
            
            if (cartaCobranca.DataEmissaoOuDataVencimentoOuNumeroAROuDataRecebimentoAREstaoPreenchidos())
            {
                cartaCobranca.EstadoValidoCartaCobrancaFisica(dividaAtiva.DataRecebimento);
                if (!cartaCobranca.EhValido)
                {
                    dividaAtiva.EhValido = false;
                    dividaAtiva.AdicionarMensagens(cartaCobranca.ObterMensagens());
                    return dividaAtiva;
                }
            }

            dividaAtiva.CriarOuAtualizarCartaCobrancaFisico(cartaCobranca,valor, usuarioLogado.UsuarioID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.EhValido = _repository.Atualizar(dividaAtiva);
            dividaAtiva.AdicionarMensagem(dividaAtiva.EhValido ? "Informações da Carta de Cobrança salvas com sucesso!" : "Não foi possível salvar as informações da Carta de Cobrança!", dividaAtiva.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return dividaAtiva;
        }
    }
}