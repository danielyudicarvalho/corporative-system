namespace Test.Logic.Builders.Autenticacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;

    internal class PerfilBuilder
    {
        private int _perfilID;
        private string _nome;
        private ESituacaoPerfil _situacaoID;
        private int _peso;
        private EGrupoPerfil _grupoPerfilID;
        private bool validaHorarioAcesso;
        private bool validaAfastamento;

        internal static PerfilBuilder CriarUmNovoPerfil()
        {
            return new PerfilBuilder();
        }

        internal PerfilBuilder ComPerfilID(int perfilID)
        {
            _perfilID = perfilID;
            return this;
        }

        internal PerfilBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal PerfilBuilder ComSituacao(ESituacaoPerfil situacaoID)
        {
            _situacaoID = situacaoID;
            return this;
        }

        internal PerfilBuilder ComPeso(int peso)
        {
            _peso = peso;
            return this;
        }

        internal PerfilBuilder ValidandoAfastamentoDoColaborador()
        {
            validaAfastamento = true;
            return this;
        }

        internal PerfilBuilder ValidandoHorarioDoAcesso()
        {
            validaHorarioAcesso = true;
            return this;
        }

        internal PerfilBuilder ComGrupoPerfil(EGrupoPerfil grupoPerfilID)
        {
            _grupoPerfilID = grupoPerfilID;
            return this;
        }

        internal Perfil Criar()
        {
            return new Perfil
            {
                Nome = _nome,
                GrupoPerfilID = _grupoPerfilID,
                PerfilID = _perfilID,
                Peso = _peso,
                SituacaoID = _situacaoID,
                ValidaAfastamento = validaAfastamento,
                ValidaHorarioAcesso = validaHorarioAcesso
                
            };
        }
    }
}