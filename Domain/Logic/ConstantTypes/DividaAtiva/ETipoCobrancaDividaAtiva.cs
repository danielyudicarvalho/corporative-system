namespace Domain.Logic.ConstantTypes.DividaAtiva
{
    public enum ETipoCobrancaDividaAtiva
    {
        CDA = 670,
        CDA_Residual = 671,
        CADIN = 672,
        Carta_de_Cobrança = 673,
        Notificação_de_Inscrição = 1061,
        Protesto = 674,
        Execução_Fiscal = 675,
        Termo_de_Inscrição = 1068
    }

    public enum ETipoCobrancaDividaAtivaRecuperacaoCredito
    {
        CDA = ETipoCobrancaDividaAtiva.CDA,
        CADIN = ETipoCobrancaDividaAtiva.CADIN,
        Carta_de_Cobrança = ETipoCobrancaDividaAtiva.Carta_de_Cobrança,
        Protesto = ETipoCobrancaDividaAtiva.Protesto
    }
}