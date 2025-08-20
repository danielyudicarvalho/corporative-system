namespace Domain.Logic.ConstantTypes
{
    public enum EAcaoGeDoc
    {
        Passo_1________Dados_Documento = 933,
        Passo_2________Nível_Acesso = 934,
        Passo_3________Palavra_Chave = 935,
        Revisar_Documento = 936,
        Atualizar_Documento = 937,
        Alteração_Nível_Acesso = 938,
        Alteração_Palavra_Chave = 939
    }

    public enum EPassoGeDoc
    {
        Passo_1________Dados_Documento = EAcaoGeDoc.Passo_1________Dados_Documento,
        Passo_2________Nível_Acesso = EAcaoGeDoc.Passo_2________Nível_Acesso,
        Passo_3________Palavra_Chave = EAcaoGeDoc.Passo_3________Palavra_Chave
    }
}