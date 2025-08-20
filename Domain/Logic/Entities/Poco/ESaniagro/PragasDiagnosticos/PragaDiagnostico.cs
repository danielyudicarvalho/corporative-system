using System;

namespace Domain.Logic.Entities.Poco.ESaniagro.PragasDiagnosticos
{
    [Serializable]
    public class PragaDiagnostico
    {
        public int PragaID { get; set; }
        
        public int TipoPragaID { get; set; }
        
        public string TipoPragaNome { get; set; }
        
        public string NomeCientifico { get; set; }
        
        public string NomePopular1 { get; set; }
        
        public string NomePopular2 { get; set; }
        
        public string NomePopular3 { get; set; }
    }
}