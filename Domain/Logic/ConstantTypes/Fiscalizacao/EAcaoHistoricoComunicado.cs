namespace Domain.Logic.ConstantTypes.Fiscalizacao
{
    public enum EAcaoHistoricoComunicado
    {
        ARQUIVADO_AUTOMATICAMENTE = 312,
        GERADO = ESituacao.GERADO,
        POSTADO_NOS_CORREIOS = 394,
        LIDO_NO_ECREA = ESituacao.LIDO_NO_ECREA,
        ENVIADO_POR_E___MAIL = ESituacao.ENVIADO_POR_E___MAIL,
        LIDO_POR_E___MAIL = ESituacao.LIDO_POR_E___MAIL,
        E___MAIL_ALTERADO = 395,
        ENDEREÇO_ALTERADO = 396,
        AUTO_DE_INFRAÇÃO_GERADO = 397,
        ARQUIVADO = ESituacao.ARQUIVADO,
        DEFESA_APRESENTADA = 398,
        DEFESA_JULGADA = 399,
        ANDAMENTO_DO_COMUNICADO = 404
    }
}