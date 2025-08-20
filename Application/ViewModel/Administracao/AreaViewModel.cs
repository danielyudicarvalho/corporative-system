namespace Application.ViewModel.Administracao
{
    using Domain.Logic.ConstantTypes;

    public class AreaViewModel
    {
        public int AreaID { get; set; }
        public string Sigla { get; set; }
        public string Descricao { get; set; }
        public string Email { get; set; }
        public int? AreaPaiID { get; set; }
        public int? MunicipioID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public bool PermiteTarefaExterna { get; set; }
        public string DescricaoComSigla { get; set; }
    }
}