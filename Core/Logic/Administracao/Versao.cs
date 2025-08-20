using System;
using Core.Logic.Autenticacao;
using Core.Logic.ConstantTypes;
using Core.Logic.ConstantTypes.Administracao;

namespace Core.Logic.Administracao
{
    public class Versao
    {
        public int VersaoID { get; set; }

        public ETipoVersao TipoVersaoValorID { get; set; }

        public string NomeVersao { get; set; }
        public string Descricao { get; set; }
        public ESituacao SituacaoValorID { get; set; }

        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtulizacao { get; set; }
    }
}
