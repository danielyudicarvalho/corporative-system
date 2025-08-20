namespace Domain.Logic.ConstantTypes.Cadastro
{
    public enum ETipoRestricao
    {
        Decisão_Judicial________Impede_cobrança_ART = 348,
        Decisão_Judicial________Impede_cobrança_Anuidade = 349,
        Decisão_Judicial________Permite_emissão_RA = 350,
        Decisão_Judicial________Impede_Fiscalização = 544, //451
        Decisão_de_Câmara________Impede_Fiscalização = 545,
        Impede_comprovar_o_pagamento_de_salário_minimo_profissional = 717,
        Decisão_Judicial________Impede_validar_anuidade_do_quadro_técnico_para_emissão_de_certidão = 779,
        Decisão_Judicial________Restringe_anotação_de_pós___graduação = 677,
        Profissional_ou_Empresa_Registrada_em_Outro_Conselho________Impede_Fiscalização = 978,
        Listagem_Convênios________Impede_Fiscalização = 979,
        Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa = 1055,
        Interrompe_prazo_processual = 1057
    }
}