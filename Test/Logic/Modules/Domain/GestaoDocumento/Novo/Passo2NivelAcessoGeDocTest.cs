namespace Test.Logic.Modules.Domain.GestaoDocumento
{
    using Builders.Autenticacao;
    using Builders.GestaoDocumento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.GestaoDocumento;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GeDocTest
    {
        [Test]
        public void Dado_Adicionar_Nível_De_Acesso_Em_Que_O_Documento_Não_Esteja_Pendente_Ou_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlteracao();
            documento.SituacaoValorID = ESituacaoGeDoc.EM_ANÁLISE;

            documento.AdicionarNivelAcesso(EGrupoPerfil.DTI, new List<Perfil>(), _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Nível_De_Acesso_Sem_Perfil_Em_Que_O_Mesmo_Já_Tenha_Sido_Cadastrado_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlteracao();
            var nivelAcesso = NivelAcessoValidoSemPerfil();
            var nivelAcessoAtivo = GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(nivelAcesso.GrupoPerfilValorID)
                .ComSituacao(ESituacaoGeDocNivelAcesso.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Niveis.Add(nivelAcessoAtivo);

            documento.AdicionarNivelAcesso(nivelAcesso.GrupoPerfilValorID, new List<Perfil>(), _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Nível_De_Acesso_Com_Perfil_Em_Que_O_Mesmo_Já_Tenha_Sido_Cadastrado_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlteracao();
            var nivelAcesso = NivelAcessoValidoComPerfil();
            var nivelAcessoAtivo = GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(nivelAcesso.GrupoPerfilValorID)
                .ComPerfil(nivelAcesso.Perfil)
                .ComSituacao(ESituacaoGeDocNivelAcesso.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Niveis.Add(nivelAcessoAtivo);

            documento.AdicionarNivelAcesso(nivelAcesso.GrupoPerfilValorID, new List<Perfil> { nivelAcesso.Perfil }, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Nível_De_Acesso_Realizado_O_Documento_Deve_Possuir_Nível_De_Acesso_Pendente()
        {
            var documento = DocumentoValidoParaAlteracao();

            documento.AdicionarNivelAcesso(EGrupoPerfil.DTI, new List<Perfil>(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Niveis.Any(n => n.SituacaoValorID == ESituacaoGeDocNivelAcesso.PENDENTE));
        }

        [Test]
        public void Dado_Adicionar_Nível_De_Acesso_Com_Perfil_Em_Que_O_Perfil_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlteracao();

            documento.AdicionarNivelAcesso(EGrupoPerfil.DTI, new List<Perfil> { null }, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Nível_De_Acesso_Com_Perfil_Em_Que_O_Perfil_Não_Pertença_Ao_Grupo_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlteracao();
            var perfil = PerfilBuilder
                .CriarUmNovoPerfil()
                .ComNome("Perfil")
                .ComPerfilID((int)EPerfil.ADMINISTRADOR)
                .ComGrupoPerfil(EGrupoPerfil.DTI)
                .ComSituacao(ESituacaoPerfil.ATIVO)
                .Criar();

            documento.AdicionarNivelAcesso(EGrupoPerfil.ADM, new List<Perfil> { perfil }, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Nível_De_Acesso_Com_Perfil_Em_Que_O_Perfil_Não_Esteja_Pendente_Ou_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlteracao();
            var perfil = PerfilBuilder
                .CriarUmNovoPerfil()
                .ComNome("Perfil")
                .ComPerfilID((int)EPerfil.ADMINISTRADOR)
                .ComGrupoPerfil(EGrupoPerfil.DTI)
                .ComSituacao(ESituacaoPerfil.CANCELADO)
                .Criar();

            documento.AdicionarNivelAcesso(perfil.GrupoPerfilID, new List<Perfil> { perfil }, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Nível_De_Acesso_Com_Perfil_Realizado_O_Documento_Deve_Possuir_Nível_De_Acesso_Pendente()
        {
            var documento = DocumentoValidoParaAlteracao();
            var perfil = PerfilBuilder
                .CriarUmNovoPerfil()
                .ComNome("Perfil")
                .ComPerfilID((int)EPerfil.ADMINISTRADOR)
                .ComGrupoPerfil(EGrupoPerfil.DTI)
                .ComSituacao(ESituacaoPerfil.ATIVO)
                .Criar();

            documento.AdicionarNivelAcesso(perfil.GrupoPerfilID, new List<Perfil> { perfil }, _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Niveis.Any(n => n.SituacaoValorID == ESituacaoGeDocNivelAcesso.PENDENTE));
        }

        [Test]
        public void Dado_Adicionar_Nível_De_Acesso_Com_Perfil_Em_Que_O_Documento_Possua_Nível_De_Acesso_Para_O_Mesmo_Grupo_Sem_Perfil_Realizado_O_Documento_Deve_Possuir_Nível_De_Acesso_Pendente_E_Nível_De_Acesso_Marcado_Para_Ser_Cancelado()
        {
            var documento = DocumentoValidoParaAlteracao();
            var perfil = PerfilBuilder
                .CriarUmNovoPerfil()
                .ComNome("Perfil")
                .ComPerfilID((int)EPerfil.ADMINISTRADOR)
                .ComGrupoPerfil(EGrupoPerfil.DTI)
                .ComSituacao(ESituacaoPerfil.ATIVO)
                .Criar();
            var nivelAcesso = GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(perfil.GrupoPerfilID)
                .ComSituacao(ESituacaoGeDocNivelAcesso.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Niveis.Add(nivelAcesso);

            documento.AdicionarNivelAcesso(perfil.GrupoPerfilID, new List<Perfil> { perfil }, _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Niveis.Any(n => n.SituacaoValorID == ESituacaoGeDocNivelAcesso.PENDENTE));
            Assert.True(documento.Niveis.Any(n => n.Cancelado && n.GrupoPerfilValorID == perfil.GrupoPerfilID));
        }

        [Test]
        public void Dado_Marcar_Nível_De_Acesso_Para_Ser_Cancelado_Em_Que_O_Documento_Não_Esteja_Pendente_Ou_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlteracaoComNivelAcessoCadastrado();
            documento.SituacaoValorID = ESituacaoGeDoc.EM_ANÁLISE;

            documento.MarcarNivelAcessoParaSerCancelado(documento.Niveis.Last().GrupoPerfilValorID, documento.Niveis.Last().PerfilID, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Marcar_Nível_De_Acesso_Para_Ser_Cancelado_Em_Que_O_Documento_Não_Possua_O_Nível_De_Acesso_Valido_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlteracaoComNivelAcessoCadastrado();
            documento.Niveis.ToList().ForEach(nivelAcesso => nivelAcesso.SituacaoValorID = ESituacaoGeDocNivelAcesso.CANCELADO);

            documento.MarcarNivelAcessoParaSerCancelado(documento.Niveis.Last().GrupoPerfilValorID, documento.Niveis.Last().PerfilID, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Marcar_Nível_De_Acesso_Para_Ser_Cancelado_Realizado_O_Documento_Deve_Possuir_Nível_De_Acesso_Marcado_Para_Ser_Cancelado()
        {
            var documento = DocumentoValidoParaAlteracaoComNivelAcessoCadastrado();

            documento.MarcarNivelAcessoParaSerCancelado(documento.NiveisValidos.Last().GrupoPerfilValorID, documento.Niveis.Last().PerfilID, _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Niveis.Any(n => n.Cancelado));
        }

        [Test]
        public void Dado_Informar_Nível_Acesso_Em_Que_O_Documento_Não_Esteja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlteracaoComNivelAcessoCadastrado();
            documento.SituacaoValorID = ESituacaoGeDoc.EM_ANÁLISE;

            documento.InformarNivelAcesso(DocumentoNivelAcesso(), _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Nível_Acesso_Em_Que_Nenhum_Nível_De_Acesso_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlteracaoComNivelAcessoCadastrado();
            documento.Niveis.Clear();

            documento.InformarNivelAcesso(DocumentoNivelAcesso(), _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Nível_Acesso_Realizado_Em_Que_O_Documento_Possua_Nível_De_Acesso_Pendente_Então_O_Nível_De_Acesso_Deve_Ser_Ativado()
        {
            var documento = DocumentoValidoParaAlteracaoComNivelAcessoCadastrado();

            documento.InformarNivelAcesso(DocumentoNivelAcesso(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Niveis.All(n => n.SituacaoValorID == ESituacaoGeDocNivelAcesso.ATIVO));
        }

        [Test]
        public void Dado_Informar_Nível_Acesso_Realizado_Em_Que_O_Documento_Possua_Nível_De_Acesso_Pendente_Marcado_Para_Ser_Cancelado_Então_O_Nível_De_Acesso_Deve_Ser_Cancelado()
        {
            var documento = DocumentoValidoParaAlteracaoComNivelAcessoCadastrado();
            documento.Niveis.Last().Cancelado = true;
            documento.Niveis.Last().SituacaoValorID = ESituacaoGeDocNivelAcesso.PENDENTE;

            documento.InformarNivelAcesso(DocumentoNivelAcesso(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Niveis.Any(n => n.SituacaoValorID == ESituacaoGeDocNivelAcesso.CANCELADO));
        }

        [Test]
        public void Dado_Informar_Nível_Acesso_Realizado_Em_Que_O_Documento_Possua_Nível_De_Acesso_Ativo_Marcado_Para_Ser_Cancelado_Então_O_Nível_De_Acesso_Deve_Ser_Cancelado()
        {
            var documento = DocumentoValidoParaAlteracaoComNivelAcessoCadastrado();
            documento.Niveis.Last().Cancelado = true;
            documento.Niveis.Last().SituacaoValorID = ESituacaoGeDocNivelAcesso.ATIVO;

            documento.InformarNivelAcesso(DocumentoNivelAcesso(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Niveis.Any(n => n.SituacaoValorID == ESituacaoGeDocNivelAcesso.CANCELADO));
        }

        [Test]
        public void Dado_Informar_Nível_Acesso_Realizado_A_Última_Ação_Do_Documento_Deve_Ser_Passo2_Nível_De_Acesso()
        {
            var documento = DocumentoValidoParaAlteracaoComNivelAcessoCadastrado();

            documento.InformarNivelAcesso(DocumentoNivelAcesso(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoGeDoc.Passo_2________Nível_Acesso, documento.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Informar_Nível_Acesso_Realizado_O_Campo_Permite_Consulta_Externa_Do_Documento_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var documento = DocumentoValidoParaAlteracaoComNivelAcessoCadastrado();
            var geDocTela = DocumentoNivelAcesso();

            documento.InformarNivelAcesso(geDocTela, _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(geDocTela.PermiteConsultaExterna, documento.PermiteConsultaExterna);
        }

        [Test]
        public void Dado_Informar_Nível_Acesso_Realizado_O_Campo_Exibir_No_Acesso_Rápido_Do_Documento_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var documento = DocumentoValidoParaAlteracaoComNivelAcessoCadastrado();
            var geDocTela = DocumentoNivelAcesso();

            documento.InformarNivelAcesso(geDocTela, _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(geDocTela.ExibirNoAcessoRapido, documento.ExibirNoAcessoRapido);
        }

        [Test]
        public void Dado_Informar_Nível_Acesso_Realizado_O_Documento_Deve_Possuir_Histórico_Valido()
        {
            var documento = DocumentoValidoParaAlteracaoComNivelAcessoCadastrado();

            documento.InformarNivelAcesso(DocumentoNivelAcesso(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Historicos.Any(h => h.AcaoValorID == EAcaoGeDoc.Passo_2________Nível_Acesso && h.PermiteConsultaExterna == documento.PermiteConsultaExterna && h.ExibirNoAcessoRapido == documento.ExibirNoAcessoRapido));
        }

        private GeDoc DocumentoNivelAcesso()
        {
            return GeDocBuilder
                .CriarUmNovoGeDoc()
                .PermitindoConsultaExterna()
                .ExibidoNoAcessoRapido()
                .Criar();
        }
        private GeDocNivelAcesso NivelAcessoValidoSemPerfil()
        {
            return GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(EGrupoPerfil.DTI)
                .ComSituacao(ESituacaoGeDocNivelAcesso.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
        }
        private GeDocNivelAcesso NivelAcessoValidoComPerfil()
        {
            var perfil = PerfilBuilder
                .CriarUmNovoPerfil()
                .ComNome("Perfil")
                .ComPerfilID((int)EPerfil.ADMINISTRADOR)
                .ComGrupoPerfil(EGrupoPerfil.DTI)
                .ComSituacao(ESituacaoPerfil.ATIVO)
                .Criar();
            return GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(perfil.GrupoPerfilID)
                .ComPerfil(perfil)
                .ComSituacao(ESituacaoGeDocNivelAcesso.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
        }
        private GeDoc DocumentoValidoParaAlteracaoComNivelAcessoCadastrado()
        {
            var documento = DocumentoValidoParaAlteracao();
            var perfil = PerfilBuilder
                .CriarUmNovoPerfil()
                .ComNome("Perfil")
                .ComPerfilID((int)EPerfil.ADMINISTRADOR)
                .ComGrupoPerfil(EGrupoPerfil.DTI)
                .ComSituacao(ESituacaoPerfil.ATIVO)
                .Criar();
            var nivelAcesso = GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(perfil.GrupoPerfilID)
                .ComPerfil(perfil)
                .ComSituacao(ESituacaoGeDocNivelAcesso.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var perfil2 = PerfilBuilder
                .CriarUmNovoPerfil()
                .ComNome("Perfil")
                .ComPerfilID((int)EPerfil.SUPORTE)
                .ComGrupoPerfil(perfil.GrupoPerfilID)
                .ComSituacao(ESituacaoPerfil.ATIVO)
                .Criar();
            var nivelAcesso2 = GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGrupoPerfil(perfil.GrupoPerfilID)
                .ComPerfil(perfil2)
                .ComSituacao(ESituacaoGeDocNivelAcesso.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Niveis.Add(nivelAcesso);
            documento.Niveis.Add(nivelAcesso2);
            return documento;
        }
    }
}