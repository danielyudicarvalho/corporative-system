namespace Domain.Logic.Entities.Autenticacao
{
    using Cadastro.PJ;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class GrupoAcesso
    {
        public GrupoAcesso()  {  }

        public GrupoAcesso(int pessoaJuridicaID, string nome, int usuarioID)
        {
            PessoaJuridicaID = pessoaJuridicaID;
            Nome = nome;
            UsuarioCadastroID = usuarioID;
            SituacaoID = ESituacao.ATIVO;
            DataCadastro = DateTime.Now;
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

        public virtual ICollection<GrupoAcessoPerfil> GrupoAcessoPerfils { get; set; } = new List<GrupoAcessoPerfil>();

        public string NomeOuNomeFantasia => PessoaJuridica?.Nome ?? Nome;
    }
}