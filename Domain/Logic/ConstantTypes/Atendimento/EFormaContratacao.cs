namespace Domain.Logic.ConstantTypes.Atendimento
{
    public enum EFormaContratacao
    {
        CLT = 232,
        ESTATUTÁRIO = 233,
        CONTRATO_DE_PRESTAÇÃO_DE_SERVIÇO = 234,
        SÓCIO = 352
    }

    public enum EFormaContratacaoEmpresaEspecial
    {
        CONTRATO_DE_PRESTAÇÃO_DE_SERVIÇO = EFormaContratacao.CONTRATO_DE_PRESTAÇÃO_DE_SERVIÇO
    }
}
