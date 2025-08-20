namespace Application.ViewModel.Cadastro.Estrutura.Visualizar
{
    using System;
    using System.Collections.Generic;
    using Administracao.PessoaArea;
    using Domain.Logic.ConstantTypes;
    public class VisualizarEstruturaBasicaPessoaViewModel
    {
        public int EstruturaBasicaPessoaID { get; set; }
        public int EstruturaBasicaID { get; set; }
        public int PessoaAreaID { get; set; }
        public ESituacaoEstruturaBasicaPessoa SituacaoValorID { get; set; }
        public int? EstruturaBasicaPessoaEfetivaID { get; set; }
        public string NomeEfetivo { get; set; }
        public string Nome { get; set; }
        public string NumeroDecisao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public VisualizarPessoaAreaViewModel PessoaArea { get; set; }
        public List<VisualizarEstruturaBasicaPessoaViewModel> SuplentesAtivos { get; set; } = new List<VisualizarEstruturaBasicaPessoaViewModel>();
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public bool PodeInformarSuplente { get; set; }
    }
}
