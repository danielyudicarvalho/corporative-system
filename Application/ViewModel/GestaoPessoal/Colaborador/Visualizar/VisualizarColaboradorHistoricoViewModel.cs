namespace Application.ViewModel.GestaoPessoal.Colaborador.Visualizar
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.GestaoPessoal;
    public class VisualizarColaboradorHistoricoViewModel
    {
        public int ColaboradorHistoricoID { get; set; }
        public int ColaboradorID { get; set; }
        public EAcaoColaborador AcaoValorID { get; set; }
        public int? PessoaFisicaID { get; set; }
        public int? Matricula { get; set; }
        public ETipoConselho? TipoConselhoValorID { get; set; }
        public string NumeroConselho { get; set; }
        public bool? Efetivo { get; set; }
        public DateTime? DataValidade { get; set; }
        public ESituacaoColaborador? SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }

    }
}
