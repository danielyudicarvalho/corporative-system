using Domain.Logic.ConstantTypes.Art;

namespace Domain.Logic.Entities.Art
{
    public class UnidadeAdministrativa
    {
        public int UnidadeAdministrativaID { get; set; }
        public ETipoAdministracao TipoAdministracaoValorID { get; set; }
        public string Descricao { get; set; }
    }
}
