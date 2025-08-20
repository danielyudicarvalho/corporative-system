namespace Application.ViewModel.Cadastro.Pessoa.Simplificada
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;

    public class ResultadoConsultaPessoaSimplificadaViewModel
    {
        public int PessoaID { get; set; }
        public string CpfCnpj { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public ESituacaoPessoa SituacaoValorID { get; set; }
        public ETipoPessoa TipoPessoaValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool PodeSerEditadoPessoaSimplificada { get; set; } = true;
        public bool PossuiUsuario { get; set; }
    }
}