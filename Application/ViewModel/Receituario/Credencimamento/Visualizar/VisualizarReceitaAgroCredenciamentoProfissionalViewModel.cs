namespace Application.ViewModel.Receituario.Credencimamento.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System;

    public class VisualizarReceitaAgroCredenciamentoProfissionalViewModel
    {
        public int ReceitaAgroCredenciamentoProfissionalID { get; set; }
        public int ReceitaAgroCredenciamentoID { get; set; }
        public string ProfissionalSistemaNome { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioCadastroNome { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime? DataAtivacaoRejeicao { get; set; }
        public string UsuarioCancelamentoNome { get; set; }
        public DateTime? DataCancelamento { get; set; }
        public bool PodeSerDesvinculado { get; set; }
    }
}