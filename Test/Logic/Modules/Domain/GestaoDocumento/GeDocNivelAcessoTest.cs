namespace Test.Logic.Modules.Domain.GestaoDocumento
{
    using Builders.Autenticacao;
    using Builders.GestaoDocumento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.GestaoDocumento;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public class GeDocNivelAcessoTest : BaseDomainTest
    {
        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Grupo_De_Perfil_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var nivelAcesso = NivelAcessoValido();
            nivelAcesso.GrupoPerfilValorID = 0;

            nivelAcesso.EstadoValido();

            Assert.False(nivelAcesso.EhValido, nivelAcesso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Situação_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var nivelAcesso = NivelAcessoValido();
            nivelAcesso.SituacaoValorID = 0;

            nivelAcesso.EstadoValido();

            Assert.False(nivelAcesso.EhValido, nivelAcesso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Usuário_De_Cadastro_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var nivelAcesso = NivelAcessoValido();
            nivelAcesso.UsuarioCadastroID = 0;

            nivelAcesso.EstadoValido();

            Assert.False(nivelAcesso.EhValido, nivelAcesso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Data_De_Cadastro_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var nivelAcesso = NivelAcessoValido();
            nivelAcesso.DataCadastro = MinValue;

            nivelAcesso.EstadoValido();

            Assert.False(nivelAcesso.EhValido, nivelAcesso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Perfil_Seja_Informado_E_Não_Exista_No_Banco_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var nivelAcesso = NivelAcessoValido();
            nivelAcesso.PerfilID = 10;
            nivelAcesso.Perfil = null;

            nivelAcesso.EstadoValido();

            Assert.False(nivelAcesso.EhValido, nivelAcesso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Perfil_Seja_Informado_E_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var nivelAcesso = NivelAcessoValido();
            var perfil = PerfilBuilder
                .CriarUmNovoPerfil()
                .ComGrupoPerfil(nivelAcesso.GrupoPerfilValorID)
                .ComSituacao(ESituacaoPerfil.CANCELADO)
                .ComPerfilID(10)
                .Criar();
            nivelAcesso.PerfilID = perfil.PerfilID;
            nivelAcesso.Perfil = perfil;

            nivelAcesso.EstadoValido();

            Assert.False(nivelAcesso.EhValido, nivelAcesso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Perfil_Seja_Informado_E_Não_Pertença_Ao_Grupo_De_Acesso_Deve_Retornar_Quebra_De_Regra()
        {
            var nivelAcesso = NivelAcessoValido();
            var perfil = PerfilBuilder
                .CriarUmNovoPerfil()
                .ComGrupoPerfil(nivelAcesso.GrupoPerfilValorID + 1)
                .ComSituacao(ESituacaoPerfil.ATIVO)
                .ComPerfilID(10)
                .Criar();
            nivelAcesso.PerfilID = perfil.PerfilID;
            nivelAcesso.Perfil = perfil;

            nivelAcesso.EstadoValido();

            Assert.False(nivelAcesso.EhValido, nivelAcesso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Marcar_Nível_Acesso_Para_Ser_Cancelado_Em_Que_O_Nível_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var nivelAcesso = NivelAcessoValido();
            nivelAcesso.SituacaoValorID = ESituacaoGeDocNivelAcesso.CANCELADO;

            nivelAcesso.MarcarParaSerCancelado(_usuarioLogado.UsuarioID);

            Assert.False(nivelAcesso.EhValido, nivelAcesso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Marcar_Nível_Acesso_Para_Ser_Cancelado_Realizado_O_Campo_Cancelado_Do_Nível_De_Acesso_Deve_Ser_True()
        {
            var nivelAcesso = NivelAcessoValido();

            nivelAcesso.MarcarParaSerCancelado(_usuarioLogado.UsuarioID);

            Assert.True(nivelAcesso.EhValido, nivelAcesso.ObterMensagensPorExtenso());
            Assert.True(nivelAcesso.Cancelado);
        }

        [Test]
        public void Dado_Marcar_Nível_Acesso_Para_Ser_Cancelado_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var nivelAcesso = NivelAcessoValido();

            nivelAcesso.MarcarParaSerCancelado(_usuarioLogado.UsuarioID);

            Assert.True(nivelAcesso.EhValido, nivelAcesso.ObterMensagensPorExtenso());
            Assert.True(nivelAcesso.DataAtualizacao.HasValue);
            Assert.True(nivelAcesso.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, nivelAcesso.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, nivelAcesso.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Cancelar_Nível_De_Acesso_Em_Que_O_Nível_Não_Esteja_Pendente_Ou_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var nivelAcesso = NivelAcessoValido();
            nivelAcesso.SituacaoValorID = ESituacaoGeDocNivelAcesso.CANCELADO;

            nivelAcesso.Cancelar(_usuarioLogado.UsuarioID);

            Assert.False(nivelAcesso.EhValido, nivelAcesso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Nível_De_Acesso_Realizado_Situação_Do_Nível_Deve_Ser_Cancelado()
        {
            var nivelAcesso = NivelAcessoValido();

            nivelAcesso.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(nivelAcesso.EhValido, nivelAcesso.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoGeDocNivelAcesso.CANCELADO, nivelAcesso.SituacaoValorID);
        }

        [Test]
        public void Dado_Ativar_Nível_De_Acesso_Em_Que_O_Nível_Não_Esteja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var nivelAcesso = NivelAcessoValido();
            nivelAcesso.SituacaoValorID = ESituacaoGeDocNivelAcesso.CANCELADO;

            nivelAcesso.Ativar(_usuarioLogado.UsuarioID);

            Assert.False(nivelAcesso.EhValido, nivelAcesso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Ativar_Nível_De_Acesso_Realizado_Situação_Do_Nível_Deve_Ser_Ativo()
        {
            var nivelAcesso = NivelAcessoValido();
            nivelAcesso.SituacaoValorID = ESituacaoGeDocNivelAcesso.PENDENTE;

            nivelAcesso.Ativar(_usuarioLogado.UsuarioID);

            Assert.True(nivelAcesso.EhValido, nivelAcesso.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoGeDocNivelAcesso.ATIVO, nivelAcesso.SituacaoValorID);
        }

        private GeDocNivelAcesso NivelAcessoValido()
        {
            return GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(EGrupoPerfil.DTI)
                .ComSituacao(ESituacaoGeDocNivelAcesso.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
        }
    }
}