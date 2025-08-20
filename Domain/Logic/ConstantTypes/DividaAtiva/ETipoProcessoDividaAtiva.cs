namespace Domain.Logic.ConstantTypes.DividaAtiva
{
    public enum ETipoProcessoDividaAtiva
    {
        Anuidade = 657,
        Auto_de_infração = 658,
        Termo_de_Confissão = 804
    }

    public enum ETipoProcessoDividaAtivaFisica
    {
        Anuidade = 657,
        Auto_de_infração = 658
    }

    public enum ETipoProcessoDividaAtivaRecuperacaoCredito
    {
        Anuidade = ETipoProcessoDividaAtiva.Anuidade,
        Auto_de_infração = ETipoProcessoDividaAtiva.Auto_de_infração,
    }

    public enum ETipoProcessoDividaAtivaPesquisa
    {
        Anuidade = ETipoProcessoDividaAtiva.Anuidade,
        Auto_de_infração = ETipoProcessoDividaAtiva.Auto_de_infração,
        Termo_de_Confissão = ETipoProcessoDividaAtiva.Termo_de_Confissão,
        Ambos = 0
    }
}