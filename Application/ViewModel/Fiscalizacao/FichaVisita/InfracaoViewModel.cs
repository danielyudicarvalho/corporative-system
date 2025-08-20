namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    using System;
    using Domain.Logic.ConstantTypes;

    public class InfracaoViewModel
    {
        public int InfracaoID { get; set; }
        public string Nome { get; set; }
        public ESituacao SituacaoValorID { get; set; } // fazer enum
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
    }
}