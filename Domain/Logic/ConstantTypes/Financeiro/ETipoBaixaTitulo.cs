namespace Domain.Logic.ConstantTypes.Financeiro
{
    public enum ETipoBaixaTitulo
    {
        Baixa_em_caráter_de_urgência = 360,
        Baixa_em_caráter_jurídico = 361,
        Baixa_para_ajuste_de_saldo = 362,
        Desconto = 367,
        Outras_justificativas = 276,
        Solicitação_de_Baixa_de_Anuidade = 409,
        Baixa_de_anuidade_informada_pelo_Confea = 497,
        Residual = 515,
        Baixa_de_anuidade_informada_pelo_Sistema_Legado = 532,
        Baixa________Depósito_em_conta = 1100
    }

    public enum ETipoBaixaTituloManual
    {
        Baixa_em_caráter_de_urgência = ETipoBaixaTitulo.Baixa_em_caráter_de_urgência,
        Baixa_em_caráter_jurídico = ETipoBaixaTitulo.Baixa_em_caráter_jurídico,
        Baixa_para_ajuste_de_saldo = ETipoBaixaTitulo.Baixa_para_ajuste_de_saldo,
        Desconto = ETipoBaixaTitulo.Desconto,
        Outras_justificativas = ETipoBaixaTitulo.Outras_justificativas,
        Baixa________Depósito_em_conta = ETipoBaixaTitulo.Baixa________Depósito_em_conta
    }
}