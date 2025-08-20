namespace Domain.Logic.ConstantTypes.Fiscalizacao
{
    public enum ETipoResponsavelFiscalizacao
    {
        CAU = 388,
        CRBIO = 419,
        CRM = 420,
        CRMV = 418,
        CRQ = 417,
        EMPRESA = 389,
        LEIGO = 390,
        PROFISSIONAL = 391,
        CFT = 647,
        CRA = 654,
        MTE = 655,
        CFTA = 1054,
        PROFISSIONAL_OUTRO_ESTADO = 1078,
        EMPRESA_OUTRO_ESTADO = 1079,
        CRN = 1111
    }

    public enum ETipoResponsavelDefesaFiscalizacao
    {
        CAU = ETipoResponsavelFiscalizacao.CAU,
        CRBIO = ETipoResponsavelFiscalizacao.CRBIO,
        CRMV = ETipoResponsavelFiscalizacao.CRMV,
        CRQ = ETipoResponsavelFiscalizacao.CRQ,
        EMPRESA_DO_SISTEMA = ETipoResponsavelFiscalizacao.EMPRESA,
        PROFISSIONAL_DO_SISTEMA = ETipoResponsavelFiscalizacao.PROFISSIONAL,
        CFT = ETipoResponsavelFiscalizacao.CFT,
        CRA = ETipoResponsavelFiscalizacao.CRA,
        MTE = ETipoResponsavelFiscalizacao.MTE,
        CFTA = ETipoResponsavelFiscalizacao.CFTA,
        PROFISSIONAL_OUTRO_ESTADO = ETipoResponsavelFiscalizacao.PROFISSIONAL_OUTRO_ESTADO,
        EMPRESA_OUTRO_ESTADO = ETipoResponsavelFiscalizacao.EMPRESA_OUTRO_ESTADO,
        CRN = ETipoResponsavelFiscalizacao.CRN
    }

    public enum ETipoResponsavelFiscalizacaoSistema
    {
        EMPRESA_DO_SISTEMA = ETipoResponsavelFiscalizacao.EMPRESA,
        PROFISSIONAL_DO_SISTEMA = ETipoResponsavelFiscalizacao.PROFISSIONAL,
    }

}