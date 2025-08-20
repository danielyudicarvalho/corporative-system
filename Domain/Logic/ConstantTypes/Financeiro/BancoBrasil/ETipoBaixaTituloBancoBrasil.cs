namespace Domain.Logic.ConstantTypes.Financeiro.BancoBrasil
{
    public enum ETipoBaixaTituloBancoBrasil
    {
        BAIXADO_POR_SOLICITACAO = 1,
        ENTREGA_FRANCO_PAGAMENTO = 2,
        COMANDADA_BANCO = 9,
        COMANDADA_CLIENTE________ARQUIVO = 10,
        COMANDADA_CLIENTE________ON___LINE = 11,
        DECURSO_PRAZO________CLIENTE = 12,
        DECURSO_PRAZO________BANCO = 13,
        PROTESTADO = 15,
        LIQUIDADO_ANTERIORMENTE = 31,
        HABILITADO_EM_PROCESSO = 32,
        TRANSFERIDO_PARA_PERDAS = 35,
        REGISTRADO_INDEVIDAMENTE = 51,
        BAIXA_AUTOMATICA = 90
    }
}