namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Executiva
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.DividaAtiva.Executiva;
    using Entities.DividaAtiva.Executiva.Acompanhamento;
    using System.Collections.Generic;
    public interface IDividaAtivaCobrancaExecucaoFiscalService : IBaseService<DividaAtivaCobrancaExecucaoFiscal>
    {
        DividaAtivaCobrancaExecucaoFiscal ObterPorID(int dividaAtivaCobrancaExecucaoFiscalID);
        DividaAtivaCobrancaExecucaoFiscal CadastrarProcessoJudicial(DividaAtivaCobrancaExecucaoFiscal dividaAtivaCobrancaExecucaoFiscal, decimal valor, List<int> ids, UsuarioLogado usuarioLogado);
        DividaAtivaCobrancaExecucaoFiscal InformarDadosExecucaoFiscal(DividaAtivaCobrancaExecucaoFiscal dividaAtivaCobrancaExecucaoFiscal, UsuarioLogado usuarioLogado);
        DividaAtivaCobrancaExecucaoFiscal EnviarProcessoParaExecucaoFiscal(List<int> dividas, UsuarioLogado usuarioLogado);
        DividaAtivaCobrancaExecucaoFiscal GerarPeticionamento(int dividaAtivaCobrancaExecucaoFiscalID, Anexo anexoPeticao, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        DividaAtivaCobrancaExecucaoFiscal NovoAcompanhamento(DividaAtivaExecucaoFiscalAcompanhamento acompanhamento, UsuarioLogado usuarioLogado);
        DividaAtivaCobrancaExecucaoFiscal CancelarAcompanhamento(DividaAtivaExecucaoFiscalAcompanhamento acompanhamento, UsuarioLogado usuarioLogado);
        DividaAtivaCobrancaExecucaoFiscal InformarQuitacaoAcao(DividaAtivaCobrancaExecucaoFiscal dividaAtivaCobrancaExecucaoFiscal, UsuarioLogado usuarioLogado);
        DividaAtivaCobrancaExecucaoFiscal ObterParaGerarMemoriaCalculoPagamento(int dividaAtivaCobrancaExecucaoFiscalID, UsuarioLogado usuarioLogado);
        DividaAtivaCobrancaExecucaoFiscal GerarMemoriaCalculoPagamento(DividaAtivaCobrancaExecFiscMemoriaPag dividaAtivaCobrancaExecFiscMemoriaPag, UsuarioLogado usuarioLogado);
        DividaAtivaCobrancaExecucaoFiscal CancelarPagamento(int dividaAtivaCobrancaExecucaoFiscalID, UsuarioLogado usuarioLogado);
        DividaAtivaCobrancaExecucaoFiscal AlterarSituacao(int dividaAtivaCobrancaExecucaoFiscalID, string justificativa, UsuarioLogado usuarioLogado);
    }
}