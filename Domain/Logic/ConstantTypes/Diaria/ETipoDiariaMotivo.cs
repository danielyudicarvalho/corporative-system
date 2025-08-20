namespace Domain.Logic.ConstantTypes.Diaria
{
    public enum ETipoDiariaMotivo
    {
        Rejeitar_solicitação_diária = 880,
        Rejeitar_disponibilidade_orçamentária = 881,
        Bloqueio_solicitação_com_prazo_inferior_a_dez_dias = 888,
        Bloqueio_solicitação_trecho_com_passagem_área_com_prazo_inferior_a_quinze_dias = 889,
        Indeferir_solicitação_de_diária = 890,
        Rejeitar_prestação_de_conta = 897,
        Reanálise_prestação_de_contas = 900,
        Solicitação_de_devolução_de_valores = 905,
        Rejeitar_devolução_de_valores = 906,
        Rejeitar_emissão_de_Passagem = 921,
        Altera_situação___Solicitação_de_Cotação_de_Passagem = 923,
        Rejeitar_solicitação_de_reembolso = 929,
        Indeferir_solicitação_de_reembolso = 930
    }
}