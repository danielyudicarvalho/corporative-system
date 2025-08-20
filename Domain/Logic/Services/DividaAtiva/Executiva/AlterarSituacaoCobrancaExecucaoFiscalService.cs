namespace Domain.Logic.Services.DividaAtiva.Executiva
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.DividaAtiva.Executiva;
    public partial class DividaAtivaCobrancaExecucaoFiscalService 
    {
        public DividaAtivaCobrancaExecucaoFiscal AlterarSituacao(int dividaAtivaCobrancaExecucaoFiscalID,string justificativa, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterPorID(dividaAtivaCobrancaExecucaoFiscalID);

            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.AlterarSituacao(justificativa,usuarioLogado.UsuarioID);

            if (!dividaAtiva.EhValido) return dividaAtiva;

            if(_repository.Atualizar(dividaAtiva))
                dividaAtiva.AdicionarMensagem("Situação atualizada com sucesso!",ETipoMensagem.SUCESSO);
            else
                dividaAtiva.AdicionarQuebraDeRegra("Não foi possível atualizar a situação!");

            return dividaAtiva;
        }

    }
}