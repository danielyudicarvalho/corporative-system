using Core.Logic.ConstantTypes.Administracao;
using Core.Logic.ConstantTypes.Autenticacao;

namespace Core.Logic.Autenticacao
{
    using Architecture;
    using System;
    using System.Collections.Generic;
    using Administracao;
    using ConstantTypes;

    public class UsuarioLogado
    {
        public UsuarioLogado()
        {
            GrupoAcessos = new List<GrupoAcessoPerfil>();
            PessoaAreas = new List<PessoaArea>();
            //TempoNotificacao = new TimeSpan(DateTime.Now.Hour, DateTime.Now.Minute - 1, DateTime.Now.Second);
        }

        public int UsuarioID { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string CPF { get; set; }
        public int PessoaID { get; set; }
        public string Img { get; set; }
        public string Ip { get; set; }
        public int GrupoAcessoID { get; set; }
        public int? PessoaJuridicaID { get; set; }
        public string CNPJ { get; set; }
        public int GrupoAcessoPerfilID { get; set; }
        public string GrupoAcessoNome { get; set; }
        public int PerfilID { get; set; }
        public string PerfilNome { get; set; }
        public List<PessoaArea> PessoaAreas { get; set; }
        public TimeSpan TempoNotificacao { get; set; }
        public List<GrupoAcessoPerfil> GrupoAcessos { get; set; }
        public List<Metodo> Menu { get; set; }
        public Notificacao Notificacao { get; set; }
        public bool EmiteRA { get; set; }
        public string RegistroProfissional { get; set; }
        public string VistoProfissional { get; set; }
        public string RegistroEmpresa { get; set; }
        public string VistoEmpresa { get; set; }
        public bool EhFuncionarioDoCrea => GrupoAcessoID == (int)EGrupoAcesso.CREA;
        public bool EhProfissionalSistema => PerfilID == (int)EPerfil.PROFISSIONAL_DO_SISTEMA;
        public bool EhEmpresaSistema => PerfilID == (int)EPerfil.EMPRESA_DO_SISTEMA;
    }
}
