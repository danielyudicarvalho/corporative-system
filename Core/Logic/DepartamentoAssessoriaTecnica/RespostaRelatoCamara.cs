namespace Core.Logic.DepartamentoAssessoriaTecnica
{
    using Administracao;
    using ConstantTypes;

    public class RespostaRelatoCamara
    {
        public int RespostaRelatoCamaraID { get; set; }
        public ESituacaoRelatoCamara SituacaoValorID { get; set; }
        public string Motivo { get; set; }
        public int? PessoaAreaID { get; set; }

        public virtual PessoaArea PessoaArea { get; set; }
    }
}
