namespace Domain.Logic.ConstantTypes.Art.RepositorioNacional
{
    using System.ComponentModel;

    public enum EVinculoArtNacional
    {
        [Description("R")]
        Vícnulo_por_Forma_de_Registro = 1,
        [Description("P")]
        Vícnulo_por_Participação_Técnica = 2,
        [Description("C")]
        Vícnulo_por_Contrato = 3
    }
}