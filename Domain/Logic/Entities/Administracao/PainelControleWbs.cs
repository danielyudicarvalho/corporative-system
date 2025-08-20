namespace Domain.Logic.Entities.Administracao
{
    using ConstantTypes;

    public class PainelControleWbs
    {
        public int PainelControleWbsID { get; set; }
        public string DescricaoServico { get; set; }
        public string Url { get; set; }
        public bool ECrea { get; set; }
        public ESituacao SituacaoValorID { get; set; }
    }
}