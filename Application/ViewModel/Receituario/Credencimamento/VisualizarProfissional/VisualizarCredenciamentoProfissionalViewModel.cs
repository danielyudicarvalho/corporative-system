namespace Application.ViewModel.Receituario.Credencimamento.VisualizarProfissional
{
    using Domain.Logic.ConstantTypes;
    using System;
    public class VisualizarCredenciamentoProfissionalViewModel
    {
        public int ReceitaAgroCredenciamentoProfissionalID { get; set; }
        public int ReceitaAgroCredenciamentoID { get; set; }
        public string CnpjInteressado { get; set; }
        public string NomeInteressado { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioCadastroNome { get; set; }
        public ESituacaoReceitaAgroCredenciamentoProfissional SituacaoValorID { get; set; }
        public DateTime? DataAtivacaoRejeicao { get; set; }
        public string UsuarioCancelamentoNome { get; set; }
        public DateTime? DataCancelamento { get; set; }
    }
}