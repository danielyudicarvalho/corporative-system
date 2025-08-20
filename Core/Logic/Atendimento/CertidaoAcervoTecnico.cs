namespace Core.Logic.Atendimento
{
    public class CertidaoAcervoTecnico
    {
        public int CertidaoPessoaFisicaID { get; set; }
        public int CertidaoAcervoTecnicoID { get; set; }
        public int ArtID { get; set; }
        public string InformacoesComplementares { get; set; }

        public virtual CertidaoPessoaFisica CertidaoPessoaFisica { get; set; }
        public virtual Art.Art Art { get; set; }
    }
}
