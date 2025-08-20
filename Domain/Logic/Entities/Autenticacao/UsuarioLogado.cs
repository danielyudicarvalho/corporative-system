namespace Domain.Logic.Entities.Autenticacao
{
    using Commons.Util;
    using Administracao;
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Autenticacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;

    public class UsuarioLogado
    {
        public UsuarioLogado() { }

        public UsuarioLogado(EUsuario usuario)
        {
            UsuarioID = usuario.ToInt16();
            Nome = usuario.Descricao();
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
        public string NomeFantasia { get; set; }
        public int GrupoAcessoPerfilID { get; set; }
        public string GrupoAcessoNome { get; set; }
        public int PerfilID { get; set; }
        public EGrupoPerfil GrupoPerfilID { get; set; }
        public string PerfilNome { get; set; }
        public Guid? AvatarArquivoID { get; set; }
        public Guid? UsuarioAcessoGovBrID { get; set; }

        public List<PessoaArea> PessoaAreas { get; set; } = new List<PessoaArea>();
        public TimeSpan TempoNotificacao { get; set; }
        public List<GrupoAcessoPerfil> GrupoAcessos { get; set; } = new List<GrupoAcessoPerfil>();
        public List<Metodo> Menu { get; set; } = new List<Metodo>();
        public List<Metodo> MenuAcessoRapido { get; set; } = new List<Metodo>();
        public List<Metodo> ModulosAcessoRapido { get; set; } = new List<Metodo>();
        public Notificacao Notificacao { get; set; }
        public UsuarioHistoricoLogin UltimoHistoricoLogin { get; set; }
        public bool EmiteRA { get; set; }
        public bool PossuiUsuarioPortalLegado { get; set; }
        public string RegistroProfissional { get; set; }
        public string VistoProfissional { get; set; }
        public string RegistroEmpresa { get; set; }
        public string VistoEmpresa { get; set; }
        public bool EstaEmDiaComAnuidade { get; private set; }

        public bool EhFuncionarioDoCrea => GrupoAcessoID == (int)EGrupoAcesso.CREA;
        public bool EhProfissionalSistema => PerfilID == (int)EPerfil.PROFISSIONAL_DO_SISTEMA;
        public bool EhEmpresaSistema => PerfilID == (int)EPerfil.EMPRESA_DO_SISTEMA;
        public bool UsuarioLogadoEhProfissionalRegistrado => !string.IsNullOrEmpty(RegistroProfissional);



        public void ConfigurarProfissional(ProfissionalSistema profissional)
        {
            RegistroProfissional = profissional.NumeroRegistro;
            VistoProfissional = profissional.NumeroVisto;
            EmiteRA = profissional.EmiteRA;
            
            if (profissional.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO)
                profissional.EstaEmDiaComAnuidade();
            else
                profissional.ValidarAnuidadeParaReabilitacaoDeRegistro();

            EstaEmDiaComAnuidade = profissional.EhValido;
        }

        public void ConfigurarEmpresa(EmpresaSistema empresa)
        {
            RegistroEmpresa = empresa.NumeroRegistro;
            VistoEmpresa = empresa.NumeroVisto;
            CNPJ = empresa.CpfCnpj;
            NomeFantasia = empresa.Nome;
        }

        public void ConfigurarGrupoAcesso(GrupoAcessoPerfil grupoAcessoPerfil)
        {
            PessoaJuridicaID = grupoAcessoPerfil.GrupoAcesso.PessoaJuridicaID;
            CNPJ = grupoAcessoPerfil.GrupoAcesso.PessoaJuridica?.CpfCnpj;
            PerfilNome = grupoAcessoPerfil.Perfil.Nome;
            GrupoAcessoNome = grupoAcessoPerfil.GrupoAcesso.NomeOuNomeFantasia;
            GrupoAcessoPerfilID = grupoAcessoPerfil.GrupoAcessoPerfilID;
            GrupoAcessoID = grupoAcessoPerfil.GrupoAcessoID;
        }


        public bool TemPermissao(string acao, string controle)
        {
            if (Menu == null || !Menu.Any()) return false;

            return Menu.Any(x => x.Acao == acao && x.Controle == controle && x.SituacaoID == ESituacao.ATIVO);
        }

        public bool PertenceAoGrupoAcessoDaEmpresa(int pessoaJuridicaID)
        {
            return GrupoAcessos != null && GrupoAcessos.Any(x => x.SituacaoValorID == ESituacao.ATIVO && x.GrupoAcesso?.PessoaJuridicaID == pessoaJuridicaID);
        }

        public bool PertenceAhArea(EArea area)
        {
            return PertenceAhArea((int)area);
        }

        public bool PertenceAhArea(int areaID)
        {
            return PessoaAreas != null && PessoaAreas.Any(x => x.AreaID == areaID);
        }

        public string ObterCpfCnpj()
        {
            return EhEmpresaSistema ? CNPJ ?? CPF : CPF;
        }
    }
}