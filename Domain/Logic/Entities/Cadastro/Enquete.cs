using System;
using System.Collections.Generic;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.ConstantTypes;

namespace Domain.Logic.Entities.Cadastro
{
    public class Enquete
    {
        public int EnqueteID { get; set; }
        public int PerguntaID { get; set; }
        public string Descricao { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public string Observacao { get; set; }
        public bool EhCrea { get; set; }
        public bool EhProfissional { get; set; }
        public bool EhEmpresa { get; set; }
        public ESituacaoEnquete SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Pergunta Pergunta { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<EnqueteResposta> RespostasEnquete { get; set; }

    }
}
