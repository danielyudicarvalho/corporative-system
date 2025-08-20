namespace Domain.Logic.ConstantTypes.Autenticacao
{
    public enum EUsuario
    {
        SISTEMA = 1
    }

    public enum EOperacao
    {
        ALTERAR = 25,
        ATIVAR = 26,
        BAIXAR = 27,
        CANCELAR = 28,
        EXCLUIR = 29,
        FINALIZAR = 30,
        INATIVAR = 31,
        INCLUIR = 32,
        LIBERAR = 33,
        MANUTENÇÃO = 34,
        MENU = 35,
        VISUALIZAR = 36,
        WIZARD = 37,
        SUBSTITUIR = 518
    }

    public enum EOperacaoTransmissaoBoletoBanco
    {
        Incluir = EOperacao.INCLUIR,
        Alterar = EOperacao.ALTERAR,
        Cancelar = EOperacao.CANCELAR
    }

    public enum EGrupoPerfil
    {
        DTI = 38,
        ADM = 39,
        EXTERNO = 212,
        DTC = 353,
        DAR = 354,
        PJU = 411,
        OUV = 412,
        DFI = 413,
        ARI = 414,
        DAD = 415,
        CNT = 1103,
        ACO = 1104,
        DSI = 1107,
        APG = 1108,
        AUD = 1109
    }

    public enum EGrupoAcesso
    {
        CREA = 1,
        EXTERNO = 2
    }
}
