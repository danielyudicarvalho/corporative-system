namespace Test.Logic.Builders.Autenticacao
{
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PJ;
    internal class GrupoAcessoBuilder
    {
        private int _grupoAcessoID;
        private int? _pessoaJuridicaID;
        private ESituacao _situacaoID;
        private string _nome;
        private PessoaJuridica _pessoaJuridica;
        private readonly List<GrupoAcessoPerfil> _perfils = new List<GrupoAcessoPerfil>();

        internal static GrupoAcessoBuilder CriarUmNovoGrupoAcesso()
        {
            return new GrupoAcessoBuilder();
        }

        internal GrupoAcessoBuilder ComGrupoAcessoID(int grupoAcessoID)
        {
            _grupoAcessoID = grupoAcessoID;
            return this;
        }

        internal GrupoAcessoBuilder ComPessoaJuridicaID(int pessoaJuridicaID)
        {
            _pessoaJuridicaID = pessoaJuridicaID;
            return this;
        }

        internal GrupoAcessoBuilder ComPessoaJuridica(PessoaJuridica pessoaJuridica)
        {
            _pessoaJuridica = pessoaJuridica;
            _pessoaJuridicaID = pessoaJuridica.PessoaID;
            return this;
        }

        internal GrupoAcessoBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal GrupoAcessoBuilder ComSituacao(ESituacao situacaoID)
        {
            _situacaoID = situacaoID;
            return this;
        }

        internal GrupoAcessoBuilder AdicionarGrupoAcessoPerfil(GrupoAcessoPerfil grupoAcessoPerfil)
        {
            _perfils.Add(grupoAcessoPerfil);
            return this;
        }

        internal GrupoAcesso Criar()
        {
            return new GrupoAcesso
            {
                Nome = _nome,
                GrupoAcessoID = _grupoAcessoID,
                PessoaJuridica = _pessoaJuridica,
                PessoaJuridicaID = _pessoaJuridicaID,
                SituacaoID = _situacaoID,
                GrupoAcessoPerfils = _perfils
            };
        }
    }
}