namespace Domain.Logic.ConstantTypes.Processo.AutoInfracao
{
    public enum ESituacaoPenalidade
    {
        Arquivamento = 585,
        Cancelamento = 586,
        Grau_máximo = 587,
        Manter_em_grau_mínimo = 588,
        Nulidade = 734
    }

    public enum ESituacaoPenalidadeDividaAtiva
    {
        Grau_máximo = ESituacaoPenalidade.Grau_máximo,
        Grau_mínimo = ESituacaoPenalidade.Manter_em_grau_mínimo
    }

    public enum ESituacaoPenalidadeInformarJulgamentoOuDecisao
    {
        Arquivamento = ESituacaoPenalidade.Arquivamento,
        Grau_máximo = ESituacaoPenalidade.Grau_máximo,
        Manter_em_grau_mínimo = ESituacaoPenalidade.Manter_em_grau_mínimo,
        Nulidade = ESituacaoPenalidade.Nulidade
    }

    public enum ESituacaoPenalidadeRecuperacaoCreditoProcessoAI
    {
        Grau_máximo = ESituacaoPenalidade.Grau_máximo,
        Manter_em_grau_mínimo = ESituacaoPenalidade.Manter_em_grau_mínimo
    }
}