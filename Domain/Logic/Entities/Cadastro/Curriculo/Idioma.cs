using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.ConstantTypes;
using System;

namespace Domain.Logic.Entities.Cadastro.Curriculo
{
    public class Idioma
    {
        public int IdiomaID { get; set; }
        public string Nome { get; set; }
        public ESituacaoIdioma SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
    }
}