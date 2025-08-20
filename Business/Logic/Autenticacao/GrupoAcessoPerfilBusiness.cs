namespace Business.Logic.Autenticacao
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    using Repository.Logic.Modules.Autenticacao;
    using Repository.Logic.Modules.IAutenticacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class GrupoAcessoPerfilBusiness : BaseBusiness<GrupoAcessoPerfil>
    {
        private readonly IGrupoAcessoPerfilRepository repository;

        public GrupoAcessoPerfilBusiness()
        {
            repository = new GrupoAcessoPerfilRepository();
        }

        public List<GrupoAcessoPerfil> Obter(int grupoAcessoPerfilID)
        {
            var grupoAcessoPerfil = repository.Obter(x => x.GrupoAcessoPerfilID == grupoAcessoPerfilID && x.SituacaoValorID == ESituacao.ATIVO);
            if (grupoAcessoPerfil == null) return null;

            var peso = grupoAcessoPerfil.Perfil.Peso;
            var grupoAcessos = new List<int> { grupoAcessoPerfil.GrupoAcessoID };
            if (grupoAcessoPerfil.PerfilID == (int)EPerfil.ADMINISTRADOR) grupoAcessos.Add((int)EGrupoAcesso.EXTERNO);

            return repository.ObterSomente(x => x.Perfil.Peso >= peso && grupoAcessos.Contains(x.GrupoAcessoID) && x.SituacaoValorID == ESituacao.ATIVO).ToList();
        }

        public GrupoAcessoPerfil ObterGrupoAcessoPerfilDoProfissionalDoSistema()
        {
            return repository.Obter(x => x.GrupoAcessoID == (int)EGrupoAcesso.EXTERNO && x.Perfil.Nome.Equals("Profissional do sistema"));
        }

        public GrupoAcessoPerfil ObterGrupoAcessoPerfilLeigo()
        {
            return repository.Obter(x => x.GrupoAcessoID == (int)EGrupoAcesso.EXTERNO && x.Perfil.Nome.Equals("Leigo"));
        }       

        public GrupoAcessoPerfil ObterGrupoAcessoPerfil(int grupoAcessoPerfilID)
        {
            return repository.Obter(x => x.GrupoAcessoPerfilID == grupoAcessoPerfilID);
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}