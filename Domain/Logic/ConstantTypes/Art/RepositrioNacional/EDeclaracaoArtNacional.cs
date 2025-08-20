namespace Domain.Logic.ConstantTypes.Art.RepositorioNacional
{
    using System.ComponentModel;

    public enum EDeclaracaoArtNacional
    {
        [Description("Declaro atendimento às regras de acessibilidade previstas nas normas técnicas da ABNT, na legislação específica e no Decreto nº 5.296, de 2 de dezembro de 2004.")]
        Acessibilidade = 1,
        [Description("Qualquer conflito ou litígio originado do presente contrato, bem como sua interpretação ou execução, será resolvido por arbitragem, de acordo com a Lei nº 9.307, de 23 de setembro de 1996.")]
        Arbitragem = 2
    }
}