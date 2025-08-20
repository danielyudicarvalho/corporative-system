namespace Domain.Logic.ConstantTypes.Fiscalizacao
{
    public enum EIrregularidade
    {
        ACOBERTAMENTO = 1,
        CRP__CPR = 2,
        DEB_ANUIDADE = 3,
        DENÚNCIA = 4,
        DES__REM = 5,
        DILIGÊNCIA = 6,
        EXORBITANCIA = 7,
        FALTA_DE_ART = 8,
        FALTA_DE_PLACA = 9,
        FALTA_DE_PROJ_COMPL = 10,
        FALTA_DE_RA = 11,
        FALTA_DE_RT = 12,
        FALTA_DE_VISTO = 13,
        ITBI = 14,
        OBRA_PARALISADA = 15,
        PJ__PF_SEM_REG = 16,
    }

    public enum EIrregularidadeProprietario
    {
        FALTA_DE_RT = EIrregularidade.FALTA_DE_RT,
        CRP__CPR = EIrregularidade.CRP__CPR,
        DES__REM = EIrregularidade.DES__REM,
        FALTA_DE_PROJ_COMPL = EIrregularidade.FALTA_DE_PROJ_COMPL,
        OBRA_PARALISADA = EIrregularidade.OBRA_PARALISADA
    }

    public enum EIrregularidadeResponsavel
    {
        ACOBERTAMENTO = EIrregularidade.ACOBERTAMENTO,
        CRP__CPR = EIrregularidade.CRP__CPR,
        DEB_ANUIDADE = EIrregularidade.DEB_ANUIDADE,
        DES__REM = EIrregularidade.DES__REM,
        EXORBITANCIA = EIrregularidade.EXORBITANCIA,
        FALTA_DE_ART = EIrregularidade.FALTA_DE_ART,
        FALTA_DE_PLACA = EIrregularidade.FALTA_DE_PLACA,
        FALTA_DE_PROJ_COMPL = EIrregularidade.FALTA_DE_PROJ_COMPL,
        FALTA_DE_RA = EIrregularidade.FALTA_DE_RA,
        FALTA_DE_VISTO = EIrregularidade.FALTA_DE_VISTO,
        ITBI = EIrregularidade.ITBI,
        OBRA_PARALISADA = EIrregularidade.OBRA_PARALISADA,
        PJ__PF_SEM_REG = EIrregularidade.PJ__PF_SEM_REG
    }

    public enum EIrregularidadeNaoDuplicarComunicado
    {
        DEB_ANUIDADE = EIrregularidade.DEB_ANUIDADE,
        FALTA_DE_ART = EIrregularidade.FALTA_DE_ART,
        FALTA_DE_VISTO = EIrregularidade.FALTA_DE_VISTO,
        PJ_PF_SEM_REG = EIrregularidade.PJ__PF_SEM_REG,
    }
}