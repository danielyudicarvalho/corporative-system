using Core.Logic.ConstantTypes.Art;

namespace Core.Logic.Art
{
    using ConstantTypes;

    public partial class UnidadeAdministrativa
    {
        public UnidadeAdministrativa()
        {
        }

        public int UnidadeAdministrativaID { get; set; }
        public ETipoAdministracao TipoAdministracaoValorID { get; set; }
        public string Descricao { get; set; }
    }
}
