namespace Domain.Logic.Services.DividaAtiva.Executiva
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using System;
    public partial class DividaAtivaCobrancaExecucaoFiscalService
    {
        public DividaAtivaCobrancaExecucaoFiscal InformarQuitacaoAcao(DividaAtivaCobrancaExecucaoFiscal dividaAtivaCobrancaExecucaoFiscal, UsuarioLogado usuarioLogado)
        {
            var dividaBD = ObterPorID(dividaAtivaCobrancaExecucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID);

            if (!dividaBD.EhValido) return dividaBD;

            dividaBD.InformarQuitacaoAcao(dividaAtivaCobrancaExecucaoFiscal.DataPagamento ?? DateTime.MinValue,dividaAtivaCobrancaExecucaoFiscal.ValorPago ?? 0, usuarioLogado.UsuarioID);

            if (!dividaBD.EhValido) return dividaBD;

            if (_repository.Atualizar(dividaBD))
                dividaBD.AdicionarMensagem("Quitação da Ação informada com sucesso!", ETipoMensagem.SUCESSO);
            else
                dividaBD.AdicionarQuebraDeRegra("Não foi possível informar a Quitação da Ação de Execução Fiscal!");

            return dividaBD;
        }
    }
}