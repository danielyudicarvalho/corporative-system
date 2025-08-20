namespace Domain.Logic.ConstantTypes
{
    using System.ComponentModel;
    public enum ETipoProtocolo
    {
        [Description("A")]
        Baixa_Anuidade = 813,

        [Description("F")]
        Pessoa_Física = 814,

        [Description("J")]
        Pessoa_Jurídica = 815,

        [Description("M")]
        Manifesto = 816,

        [Description("C")]
        Comunicado = 817,

        [Description("D")]
        Denûncia = 818,

        [Description("I")]
        Auto_de_Infração = 819,

        [Description("R")]
        Defesa_Recurso = 820,

        [Description("P")]
        Processo_Administrativo = 821,

        [Description("O")]
        Ofício = 822,

        [Description("T")]
        Termo_de_Confissão = 823,

        [Description("C")]
        CDA = 824,

        [Description("V")]
        Solicitação_Diária = 858,

        [Description("G")]
        Genérico = 1065
    }
}