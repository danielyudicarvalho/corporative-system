namespace Application.ViewModel.Administracao.Area
{
    using Domain.Logic.ConstantTypes;

    public class AreaRamalViewModel
    {
        public int AreaRamalID { get; set; }
        public int AreaID { get; set; }
        public string Ramal { get; set; }
        public ESituacaoAreaRamal SituacaoValorID { get; set; }
    }
}