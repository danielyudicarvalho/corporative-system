namespace Application.ViewModel.Cadastro.Cartorio
{
    using System;
    using Domain.Logic.ConstantTypes;
    public class VisualizarCartorioViewModel
    {
        public int CartorioID { get; set; }
        public string Nome { get; set; }
        public ESituacaoCartorio SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }

    }
}
