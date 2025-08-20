namespace Domain.Logic.Entities.Cadastro.Avaliacao
{
    using System;
    using Architecture;
    using Autenticacao;
    using ConstantTypes;

    public class AvaliacaoRespostaPessoa : Auditor
    {
        public int AvaliacaoRespostaPessoaID { get; set; }
        public int AvaliacaoPessoaID { get; set; }
        public int PerguntaID { get; set; }
        public int RespostaID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual AvaliacaoPessoa AvaliacaoPessoaPar { get; set; }
        public virtual Pergunta Pergunta { get; set; }
        public virtual Resposta Resposta { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
    }
}
