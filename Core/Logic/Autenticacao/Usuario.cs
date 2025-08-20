using Core.Architecture;
using Core.Logic.Administracao;
using Core.Logic.Fiscalizacao.FichaVisita;

namespace Core.Logic.Autenticacao
{
    using Cadastro;
    using ConstantTypes;
    using Fiscalizacao;
    using System;
    using System.Collections.Generic;

    public class Usuario : Auditor
    {
        public Usuario()
        {
            UsuarioGrupoAcessoPerfils = new List<UsuarioGrupoAcessoPerfil>();
        }

        public int UsuarioID { get; set; }
        public int PessoaID { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }
        public DateTime? DataValidadeSenha { get; set; }
        public ESituacao SituacaoSenhaID { get; set; }
        public ESituacao SituacaoUsuarioID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool EmailValido { get; set; }

        public string Img { get; set; }

        public virtual PessoaFisica PessoaFisica { get; set; }

        public virtual ICollection<Servico> ServicosPermitidos { get; set; } 
        public virtual ICollection<UsuarioGrupoAcessoPerfil> UsuarioGrupoAcessoPerfils { get; set; }

        public virtual ICollection<FichaVisita> FichasVisitaCadastradas { get; set; }
    }
}
