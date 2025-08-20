namespace Test.Logic.Modules.Domain.Tarefa.Apontamento
{
    using System.Collections.Generic;
    using System.Linq;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Tarefa;
    using NUnit.Framework;
    using Builders.Administracao;
    using Test.Logic.Builders.Tarefa;
    using static System.DateTime;

    [TestFixture]
    public partial class ApontamentoTest
    {
        private readonly UsuarioLogado usuarioLogado = new UsuarioLogado
        {
            UsuarioID = 10,
            PessoaID = 10,
            Nome = "Usuário",
            CPF = "99999999999",
            GrupoAcessoID = (int)EGrupoAcesso.CREA,
            GrupoAcessoPerfilID = (int)EGrupoPerfil.ADM,
            PerfilID = (int)EPerfil.ADMINISTRADOR,
            PessoaAreas = new List<PessoaArea>
            {
                new PessoaArea { PessoaID = 10, AreaID = (int)EArea.ASSESSORIA_DE_RELACIONAMENTO, DataInicio = Today}
            }
        };

        [Test]
        public void Dado_Verifica_Se_Pode_Interagir_Em_Que_A_Situação_Não_Seja_Pendente_Ou_Aguardando_Resposta_Deve_Retornar_Quebra_De_Regra()
        {
            var apontamento = ApontamentoValido();
            apontamento.SituacaoValorApontamentoID = ESituacao.AGUARDANDO_APROVAÇÃO_AD_REFERENDUM;

            apontamento.VerificaSePodeInteragir(usuarioLogado);

            Assert.False(apontamento.EhValido, apontamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Interagir_Em_Que_O_Usuário_Esteja_Preenchido_E_Seja_Diferente_Do_Usuário_Logado_Deve_Retornar_Quebra_De_Regra()
        {
            var apontamento = ApontamentoValido();
            apontamento.UsuarioID = usuarioLogado.UsuarioID + 10;

            apontamento.VerificaSePodeInteragir(usuarioLogado);

            Assert.False(apontamento.EhValido, apontamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Interagir_Em_Que_O_Usuário_Não_Esteja_Preenchido_E_O_Usuário_Logado_Não_Pertença_A_Área_Do_Apontamento_Deve_Retornar_Quebra_De_Regra()
        {
            var apontamento = ApontamentoValido();
            apontamento.Area.PessoasAreas.Clear();

            apontamento.VerificaSePodeInteragir(usuarioLogado);

            Assert.False(apontamento.EhValido, apontamento.ObterMensagensPorExtenso());
        }

        private Apontamento ApontamentoValido()
        {
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(147852)
                .ComSituacao(ESituacaoArea.ATIVA)
                .AdicionarPessoaArea(usuarioLogado.PessoaAreas.First())
                .Criar();
            return ApontamentoBuilder
                .CriarUmNovoApontamento()
                .ComApontamentoID(159852)
                .ComArea(area)
                .ComSituacaoApontamento(ESituacao.PENDENTE)
                .Criar();
        }
    }
}