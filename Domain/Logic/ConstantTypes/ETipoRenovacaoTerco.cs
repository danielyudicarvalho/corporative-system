namespace Domain.Logic.ConstantTypes
{
    public enum ETipoRenovacaoTerco
    {
        OPÇÃO_DO_TÍTULO = 472,
        OPÇÃO_DA_ENTIDADE_DE_CLASSE = 473
    }

    public enum ETipoCalendarioEleitoral
    {
        //OPÇÃO_DO_TÍTULO = ETipoRenovacaoTerco.OPÇÃO_DO_TÍTULO,
        //OPÇÃO_DA_ENTIDADE_DE_CLASSE = ETipoRenovacaoTerco.OPÇÃO_DA_ENTIDADE_DE_CLASSE,
        OPÇÃO_DO_LOCAL_DE_VOTAÇÃO = 810
    }

    public enum ETipoCalendario
    {
        Atualização_Cadastral = 976,
        Permanente = 1000,
        Provisório = 1001,
        Recuperação_de_Crédito = 1076
    }
}
