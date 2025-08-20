namespace Core.Logic.ConstantTypes.Fiscalizacao
{
    public enum ETipoResponsavelFiscalizacao
    {
        CAU = 388,
        CRBIO = 419,
        CRM = 420,
        CRMV = 418,
        CRQ = 417,
        Empresa = 389,
        Leigo = 390,
        Profissional = 391
    }

    public enum ETipoResponsavelDefesaFiscalizacao
    {
        CAU = ETipoResponsavelFiscalizacao.CAU,
        CRBIO = ETipoResponsavelFiscalizacao.CRBIO,
        CRMV = ETipoResponsavelFiscalizacao.CRMV,
        CRQ = ETipoResponsavelFiscalizacao.CRQ,
        EMPRESA_DO_SISTEMA = ETipoResponsavelFiscalizacao.Empresa,
        PROFISSIONAL_DO_SISTEMA = ETipoResponsavelFiscalizacao.Profissional
    }
}