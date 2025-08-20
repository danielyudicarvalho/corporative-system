namespace Domain.Logic.Entities.Poco.GestaoPessoal
{
    public class RamalGestaoPessoal
    {
        public long RamalGestaoPessoalID { get; set; }
        public int? AreaPaiID { get; set; }
        public string AreaPai { get; set; }
        public int AreaID { get; set; }
        public string Area { get; set; }
        public string NomeColaborador { get; set; }
        public int Ramal { get; set; }
        public string Email { get; set; }
    }
}