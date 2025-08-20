namespace Domain.Logic.ConstantTypes.Administracao
{
    public enum ETipoVersao
    {
        VERSÃO_DO_SISTEMA = 126,
        CNAE = 127,
        CNAE_Subclasse = 351,
        APLICATIVO_FICHA_DE_VISITA = 542,
        ASSINADOR_DIGITAL = 574
    }

    public enum ETipoVersaoConsultaAnotacao
    {
        VERSÃO_DO_SISTEMA = ETipoVersao.VERSÃO_DO_SISTEMA,
        APLICATIVO_FICHA_DE_VISITA = ETipoVersao.APLICATIVO_FICHA_DE_VISITA,
        ASSINADOR_DIGITAL = ETipoVersao.ASSINADOR_DIGITAL
    }
}
