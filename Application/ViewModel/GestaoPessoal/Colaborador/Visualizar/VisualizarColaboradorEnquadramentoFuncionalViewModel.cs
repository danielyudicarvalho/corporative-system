namespace Application.ViewModel.GestaoPessoal.Colaborador.Visualizar
{
    using System;
    using Domain.Logic.ConstantTypes;
    public class VisualizarColaboradorEnquadramentoFuncionalViewModel
    {
        public int ColaboradorEnquadramentoFuncionalID { get; set; }
        public int ColaboradorID { get; set; }
        public int CargoID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public ESituacaoColaboradorEnquadramentoFuncional SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public  string Cargo { get; set; }
        public  string UsuarioCadastro { get; set; }
        public  string UsuarioAtualizacao { get; set; }
    }
}
