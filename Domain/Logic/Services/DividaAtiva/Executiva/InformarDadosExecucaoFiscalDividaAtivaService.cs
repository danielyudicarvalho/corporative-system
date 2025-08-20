namespace Domain.Logic.Services.DividaAtiva.Executiva
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    public partial class DividaAtivaCobrancaExecucaoFiscalService
    {
        public DividaAtivaCobrancaExecucaoFiscal InformarDadosExecucaoFiscal(DividaAtivaCobrancaExecucaoFiscal dividaAtivaCobrancaExecucaoFiscal, UsuarioLogado usuarioLogado)
        {
            var dividaBD = ObterPorID(dividaAtivaCobrancaExecucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID);
            if (!dividaBD.EhValido) return dividaBD;

            dividaAtivaCobrancaExecucaoFiscal = ValidarNumeroProcessoJudicialJaFoiCadastrado(dividaAtivaCobrancaExecucaoFiscal);
            if (!dividaAtivaCobrancaExecucaoFiscal.EhValido) return dividaAtivaCobrancaExecucaoFiscal;

            dividaBD.InformarDadosExecucaoFiscal(dividaAtivaCobrancaExecucaoFiscal, usuarioLogado.UsuarioID);
            if (!dividaBD.EhValido) return dividaBD;

            if (_repository.Atualizar(dividaBD))
                dividaBD.AdicionarMensagem("Dados da Execução informados com sucesso!", ETipoMensagem.SUCESSO);
            else
                dividaBD.AdicionarQuebraDeRegra("Não foi possível informar dados da Execução Fiscal!");

            return dividaBD;
        }
    }
}