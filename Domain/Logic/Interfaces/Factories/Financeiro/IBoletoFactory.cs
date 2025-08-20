using Domain.Logic.Entities.Financeiro.Boleto;

namespace Domain.Logic.Interfaces.Factories.Financeiro
{
    public interface IBoletoFactory
    {
        Boleto BoletoComPagadorComEnderecoDeCorrespondencia { get; }
        Boleto BoletoComPagadorSemEnderecoDeCorrespondencia { get; }
        Boleto BoletoComValorDiferenteDoValorDasGuias { get; }
        Boleto BoletoComValorIgualAoValorDasGuias { get; }
        Boleto BoletoComValorInferiorA10Reais { get; }
        Boleto BoletoComNossoNumero { get; }
    }
}