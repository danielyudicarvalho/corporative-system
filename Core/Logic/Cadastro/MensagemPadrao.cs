namespace Core.Logic.Cadastro
{
    using System;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Cadastro;

    public class MensagemPadrao
    {
        public int MensagemPadraoID { get; set; }
        public string Mensagem { get; set; }
        public int QuantidadeDeArgumentos { get; set; }
        public ETipoMensagemPadrao TipoMensagemPadraoValorID { get; set; }
        public bool EhHtml { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string Titulo { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public string MensagemFormatada { get; set; }
    }
}
