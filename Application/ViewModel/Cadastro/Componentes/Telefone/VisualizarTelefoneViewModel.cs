namespace Application.ViewModel.Cadastro.Componentes.Telefone
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;

    public class VisualizarTelefoneViewModel
    {
        public int TelefoneID { get; set; }
        public int? PessoaID { get; set; }
        public ETipoTelefone TipoTelefoneValorID { get; set; }
        public string DDD { get; set; }
        public string Numero { get; set; }
        public EOperadora? OperadoraValorID { get; set; }
        public string Contato { get; set; }
        public ESituacaoTelefone SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
    }
}