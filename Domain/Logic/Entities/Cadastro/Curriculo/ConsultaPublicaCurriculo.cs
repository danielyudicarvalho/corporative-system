namespace Domain.Logic.Entities.Cadastro.Curriculo
{
    public class ConsultaPublicaCurriculo
    {
        public int MunicipioID { get; set; }
        public int TituloProfissionalID { get; set; }
        public string Nome { get; set; }
        public int QuantidadeMaximaApresentar { get; set; }
    }
}