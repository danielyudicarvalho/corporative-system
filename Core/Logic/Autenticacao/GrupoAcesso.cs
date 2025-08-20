using Core.Logic.Cadastro;
using Core.Logic.ConstantTypes;
using System;
using System.Collections.Generic;

namespace Core.Logic.Autenticacao
{
    public class GrupoAcesso
    {
        public GrupoAcesso()
        {
            GrupoAcessoPerfils = new List<GrupoAcessoPerfil>();
        }

        public int GrupoAcessoID { get; set; }
        public int? PessoaJuridicaID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public ESituacao SituacaoID { get; set; }
        public string Nome { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual PessoaJuridica PessoaJuridica { get; set; }        
        public virtual ICollection<GrupoAcessoPerfil> GrupoAcessoPerfils { get; set; }
    }
}
