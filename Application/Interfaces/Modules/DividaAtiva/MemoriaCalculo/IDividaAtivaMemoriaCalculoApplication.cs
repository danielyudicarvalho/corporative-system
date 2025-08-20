namespace Application.Interfaces.Modules.DividaAtiva.MemoriaCalculo
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;

    public interface IDividaAtivaMemoriaCalculoApplication : IBaseApplication<DividaAtivaMemoriaCalculo>
    {
        EmissorDeRelatorio EmitirRelatorio(int dividaAtivaMemoriaCalculoID);
        EmissorDeRelatorio EmitirRelatorioCobranca(int dividaAtivaCobrancaID);
        EmissorDeRelatorio EmitirRelatorioPagamento(int dividaAtivaCobrancaPagamentoID);
    }
}