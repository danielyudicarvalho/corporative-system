namespace Domain.Logic.ConstantTypes.Diaria
{
    public enum EAcaoDiariaSolicitacao
    {
        Passo_1________Dados_Beneficiário = 857,
        Passo_2________Tipo_da_Participação = 859,
        Passo_3________Roteiro = 860,
        Passo_4________Complemento = 861,
        Passo_5________Alçada_de_Aprovação = 863,
        Passo_6________Demonstrativo_da_Despesa = 862,
        Atualizar_Situação = 882
    }

    public enum EPassoDiariaSolicitacao
    {
        Passo_1________Dados_Beneficiário = EAcaoDiariaSolicitacao.Passo_1________Dados_Beneficiário,
        Passo_2________Tipo_da_Participação = EAcaoDiariaSolicitacao.Passo_2________Tipo_da_Participação,
        Passo_3________Roteiro = EAcaoDiariaSolicitacao.Passo_3________Roteiro,
        Passo_4________Complemento = EAcaoDiariaSolicitacao.Passo_4________Complemento,
        Passo_5________Alçada_de_Aprovação = EAcaoDiariaSolicitacao.Passo_5________Alçada_de_Aprovação,
        Passo_6________Demonstrativo_da_Despesa = EAcaoDiariaSolicitacao.Passo_6________Demonstrativo_da_Despesa
    }
}