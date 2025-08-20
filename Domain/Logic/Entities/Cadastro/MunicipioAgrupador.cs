namespace Domain.Logic.Entities.Cadastro
{
    using ConstantTypes;

    public class MunicipioAgrupador
    {
        public int MunicipioAgrupadorID { get; set; }
        public int MunicipioAgrupadoID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public string CodDistritoConfea { get; set; }
        public Municipio Municipio { get; set; }
    }
}
