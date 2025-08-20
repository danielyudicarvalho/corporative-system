namespace Application.ViewModel.Cadastro.Pessoa
{
    using System;

    public class VisualizarSolicitacaoPessoaViewModel
    {
        public int SolicitacaoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string DescricaoServico { get; set; }
        public DateTime DataCadastro { get; set; }
        public string Situacaoes { get; set; }
    }
}