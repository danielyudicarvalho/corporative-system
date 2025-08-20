using System;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.ConstantTypes;

namespace Domain.Logic.Entities.Cadastro
{
    public class Resposta
    {
        public int RespostaID { get; set; }
        public int PerguntaID { get; set; }
        public string Descricao { get; set; }
        public bool EhDiscursiva { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Pergunta Pergunta { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        

    }
}
