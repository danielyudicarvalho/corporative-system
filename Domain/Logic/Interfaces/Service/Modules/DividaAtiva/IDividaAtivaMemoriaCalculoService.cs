namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Entities.DividaAtiva.Executiva;
    using Entities.DividaAtiva.MemoriaCalculo;
    using System;
    using System.Collections.Generic;

    public interface IDividaAtivaMemoriaCalculoService : IBaseService<DividaAtivaMemoriaCalculo>
    {
        DividaAtivaMemoriaCalculo GerarMemoriaCalculoProcessoAI(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado);
        DividaAtivaMemoriaCalculo GerarMemoriaCalculoProcessoAnuidade(DividaAtiva dividaAtiva, DividaAtivaAnuidade anuidade, UsuarioLogado usuarioLogado);
        DividaAtivaMemoriaCalculo GerarMemoriaCalculoTermoRescindido(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado);
        DividaAtivaMemoriaCalculo GerarMemoriaCalculoParaPagamento(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado);
        DividaAtivaMemoriaCalculo GerarMemoriaCalculoPara2Via(decimal valor, DateTime dataInicial, DateTime dataFinal, int criterioCobrancaID, UsuarioLogado usuarioLogado);
        DividaAtivaMemoriaCalculo GerarMemoriaCalculoParaRecuperacaoDeCredito(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado);
        DividaAtivaCobrancaExecucaoFiscal GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(DividaAtivaCobrancaExecucaoFiscal dividaAtivaCobrancaExecucaoFiscal, List<DividaAtiva> dividasAtivas, UsuarioLogado usuarioLogado);
        DividaAtivaCobrancaExecFiscMemoriaPag GerarMemoriaCalculoParaPagamentoExecucaoFiscal(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal, DividaAtivaCobrancaExecFiscMemoriaPag dividaAtivaCobrancaExecFiscMemoriaPag, UsuarioLogado usuarioLogado);
    }
}