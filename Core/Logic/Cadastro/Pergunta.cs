using System;
using System.Collections.Generic;
using Core.Logic.Autenticacao;
using Core.Logic.ConstantTypes;

namespace Core.Logic.Cadastro
{
    public class Pergunta
    {
        public Pergunta()
        {
            Respostas = new List<Resposta>();
        }

        public int PerguntaID { get; set; }
        public string Descricao { get; set; }
        public bool EhObrigatoria { get; set; }
        public bool EhMultiplaEscolha { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual  Usuario UsuarioCadastro { get; set; }
        public virtual  Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<Resposta> Respostas { get; set; }
        public virtual ICollection<Avaliacao.AvaliacaoPergunta> Avaliacaos { get; set; } 


    }
}
