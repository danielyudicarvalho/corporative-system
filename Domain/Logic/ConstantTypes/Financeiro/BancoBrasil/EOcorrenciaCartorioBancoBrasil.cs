namespace Domain.Logic.ConstantTypes.Financeiro.BancoBrasil
{
    public enum EOcorrenciaCartorioBancoBrasil
    {
        TITULO_PROTOCOLADO________ANTIGO_____________TEC_____________ = 0,
        TITULO_PAGO_EM_CARTORIO = 1,
        TITULO_PROTESTADO________ANTIGO_____________DDP_____________ = 2,
        TITULO_RETIRADO_CARTORIO________ANT__________DDS = 3,
        TITULO_SUSTADO_JUDICIALMENTE = 4,
        TITULO_RECUSADO_SEM_CUSTAS = 5,
        TITULO_RECUSADO_COM_CUSTAS = 6,
        TITULO_PAGO_LIQUIDACAO_CONDICIONAL = 7,
        TITULO_ACEITO = 8,
        CUSTAS_DE_EDITAL = 9,
        LQ__________CARTORIO_AG__________SEMI___AUTOM__________ = 20,
        CHQ_DEVOLV_TIT__________ENC__________PROT__________ = 21,
        TITULO_SUSTADO_DEFINITIVO = 22,
        RETIRADA_APÓS_SUSTAÇÃO_JUDICIAL = 23,
        PAGTO_CONDICIONAL_VIA_SELTEC = 59,
        TITULO_PAGO_EM_CARTORIO___SELTEC = 60
    }
}