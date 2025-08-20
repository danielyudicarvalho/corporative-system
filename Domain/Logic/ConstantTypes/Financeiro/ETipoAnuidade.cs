namespace Domain.Logic.ConstantTypes.Financeiro
{
    using Atendimento;

    public enum ETipoAnuidade
    {
        Integral = 533,
        Proporcional_de_Interrupção = 534,
        Primeira_Anuidade = 535,
        Proporcional_de_Reabilitação = 536,
        Complementar = 537
    }

    public enum EServicoAnuidadePessoaFisica
    {
        Registro = EServicoPF.Registro,
        Registro_Definitivo__________Diplomados_no_exterior = EServicoPF.Registro_Definitivo__________Diplomados_no_exterior,
        Interrupção_de_Registro = EServicoPF.Interrupção_de_Registro,
        Inclusão_de_Novo_Título = EServicoPF.Inclusão_de_Novo_Título,
        Reabilitação_do_Registro_Definitivo_____validade_________ = EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________,
        Conversão_de_Registro_Provisório_para_Registro_Definitivo = EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo,
        Prorrogação_da_Validade_de_Registro_Provisório = EServicoPF.Prorrogação_da_Validade_de_Registro_Provisório
    }

    public enum EServicoAnuidadePessoaJuridica
    {
        Registro_de_Pessoa_Jurídica = EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
        Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial = EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
        Registro_de_Pessoa_Jurídica_Consórcio = EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio,
        Cancelamento_de_Registro_de_Pessoa_Jurídica = EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica,
        Reabilitação_de_Registro_de_Pessoa_Jurídica = EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica,
        Renovação_de_Registro_Empresa_Especial = EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial,
    }
}
