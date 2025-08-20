using System.ComponentModel;

namespace Core.Logic.ConstantTypes
{
    public enum ETipoProtocolo
    {
        [Description("A")]
        Baixa_Anuidade = 1,

        [Description("F")]
        Pessoa_Física =2,

        [Description("J")]
        Pessoa_Jurídica = 3,

        [Description("M")]
        Manifesto = 4,

        [Description("C")]
        Comunicado = 5,

        [Description("D")]
        Denuncia = 6,

        [Description("I")]
        Auto_de_Infração = 7
        
    }
}

//string description = Enumerations.GetEnumDescription((MyEnum)value);

//Para solicitações Pessoa Física incluir a letra F
//Para solicitações Pessoa Jurídica incluir a letra J
//Para Manifestos incluir a letra M
//Para solicitações de baixa de anuidade incluir a letra A
//Para Comunicados incluir a letra C