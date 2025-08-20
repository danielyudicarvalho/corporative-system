namespace Domain.Logic.ConstantTypes
{
    public enum ESituacaoHistoricoRelato
    {
        Aguardando_Distribuição = ESituacao.AGUARDANDO_DISTRIBUIÇÃO,
        Distribuído = ESituacao.DISTRIBUÍDO,
        Aguardando_Relato = ESituacao.AGUARDANDO_RELATO,
        Relato_Transferido = ESituacao.RELATO_TRANSFERIDO,
        Relatando = ESituacao.RELATANDO,
        Relatado = ESituacao.RELATADO,
        Aguardando_Resposta_Diligência = ESituacao.AGUARDANDO_RESPOSTA_DILIGÊNCIA,
        Diligência_Respondida = ESituacao.DILIGÊNCIA_RESPONDIDA,
        Aguardando_Aprovação_da_Câmara = ESituacao.AGUARDANDO_APROVAÇÃO_DA_CÂMARA,
        Aprovação_da_Câmara_Realizada = ESituacao.APROVAÇÃO_DA_CÂMARA_REALIZADA,
        Aguardando_Aprovação_Ad_Referendum = ESituacao.AGUARDANDO_APROVAÇÃO_AD_REFERENDUM,
        Aprovação_Ad_Referendum_Realizada = ESituacao.APROVAÇÃO_AD_REFERENDUM_REALIZADA,
        Relato_Finalizado = ESituacao.RELATO_FINALIZADO,
        Pedido_Vistas = ESituacao.PEDIDO_VISTAS,
        Aguardando_Aprovação_do_Plenário = ESituacao.AGUARDANDO_APROVAÇÃO_DO_PLENÁRIO,
        Aprovação_do_Plenário_Realizada = ESituacao.APROVAÇÃO_DO_PLENÁRIO_REALIZADA,
        Aguardando_Aprovação_de_Outras_Câmaras = ESituacao.AGUARDANDO_APROVAÇÃO_DE_OUTRAS_CÂMARAS,
        Aguardando_Validação = ESituacao.AGUARDANDO_VALIDAÇÃO,
        Rejeitado = ESituacao.REJEITADA
    }

    public enum ESituacaoAutorizacaoRelato
    {
        Autorizado = ESituacao.AUTORIZADO,
        Rejeitado = ESituacao.REJEITADA
    }
}