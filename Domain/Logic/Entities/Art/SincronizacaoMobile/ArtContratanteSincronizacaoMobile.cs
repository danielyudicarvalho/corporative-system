namespace Domain.Logic.Entities.Art.SincronizacaoMobile
{
    public class ArtContratanteSincronizacaoMobile
    {
        public ArtContratanteSincronizacaoMobile() { }

        public ArtContratanteSincronizacaoMobile(ContratanteArt contratante)
        {
            ContratanteArtID = contratante.ContratanteArtID;
            ArtID = contratante.ArtID;
            NomeContratante = contratante.NomeContratante;
            CpfCnpjContratante = contratante.CpfCnpjContratante;
            TipoContratanteValorID = (int)contratante.TipoContratanteValorID;
            Endereco = contratante.EnderecoArt != null ? new ArtEnderecoSincronizacaoMobile(contratante.EnderecoArt) : null;
        }

        public int ContratanteArtID { get; set; }
        public int ArtID { get; set; }
        public string NomeContratante { get; set; }
        public string CpfCnpjContratante { get; set; }
        public int TipoContratanteValorID { get; set; }
        public ArtEnderecoSincronizacaoMobile Endereco { get; set; }
    }
}