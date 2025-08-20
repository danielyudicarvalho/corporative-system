namespace Application.ViewModel.Atendimento.Certidao.PF
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    public class NovaCertidaoCatArtViewModel
    {
        public int ArtID { get; set; }
        public EOrigemArt OrigemArtValorID { get; set; }
        public ETipoArt TipoArtValorID { get; set; }
        public string Numero { get; set; }
        public ESituacaoART SituacaoValorID { get; set; }
        public string Contratante { get; set; }
        public string Endereco { get; set; }
    }
}