namespace Domain.Logic.ConstantTypes
{
    public enum EMotivoSituacaoProfissionalSistema
    {
        INTERRUPÇÃO_DE_REGISTRO = 329,
        INDEFERIMENTO = 336,
        FALECIMENTO = 355,
        INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO = 370,
        INTERRUPÇÃO_DE_VISTO = 392,
        CONSELHO_TÉCNICO = 602,
        AGUARDANDO_PRIMEIRA_ANUIDADE = 1016
    }

    public enum EMotivoSituacaoProfissionalSistemaInativacaoManutencao
    {
        INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO = EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO,
        INTERRUPÇÃO_DE_VISTO = EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_VISTO
    }
}
