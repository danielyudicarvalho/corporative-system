namespace Core.Logic.DepartamentoAssessoriaTecnica
{
    using Administracao;
    using ConstantTypes;

    public class AprovacaoAdReferendum
    {
        public int AprovacaoAdReferendumID { get; set; }
        public ESituacaoAprovacaoAdReferendum SituacaoValorID { get; set; }
        public string Motivo { get; set; }
        public int? PessoaAreaIDNovoRelator { get; set; }

        public virtual PessoaArea NovoRelator { get; set; }
    }
}