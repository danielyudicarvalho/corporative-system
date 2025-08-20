namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using Builders.Autenticacao.Usuario;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using System.Collections.Generic;
    using static System.DateTime;

    [TestFixture]
    public class DiariaSolicitacaoSumarioAnexoTest
    {
        private readonly UsuarioLogado _usuarioLogado;

        public DiariaSolicitacaoSumarioAnexoTest()
        {
            _usuarioLogado = new UsuarioLogado
            {
                CPF = "99999999999",
                Email = "teste@teste.com.br",
                Nome = "Teste",
                GrupoAcessoID = (int)EGrupoAcesso.CREA,
                UsuarioID = 10,
                PessoaID = 10,
                PessoaAreas = new List<PessoaArea> { new PessoaArea { PessoaID = 10, AreaID = (int)EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO } }
            };
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Do_Anexo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacaoSumarioAnexo = DiariaSolicitacaoSumarioAnexoValida();
            solicitacaoSumarioAnexo.TipoAnexoValorID = 0;

            solicitacaoSumarioAnexo.EstadoValido();

            Assert.False(solicitacaoSumarioAnexo.EhValido, solicitacaoSumarioAnexo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Usuário_Assinatura_Tenha_Sido_Informado_E_O_Tipo_Da_Assinatura_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacaoSumarioAnexo = DiariaSolicitacaoSumarioAnexoValida();
            solicitacaoSumarioAnexo.UsuarioDeveAssinarID = _usuarioLogado.UsuarioID;
            solicitacaoSumarioAnexo.TipoAssinaturaValorID = null;

            solicitacaoSumarioAnexo.EstadoValido();

            Assert.False(solicitacaoSumarioAnexo.EhValido, solicitacaoSumarioAnexo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Da_Assinatura_E_O_Assinador_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacaoSumarioAnexo = DiariaSolicitacaoSumarioAnexoValida();
            solicitacaoSumarioAnexo.TipoAssinaturaValorID = ETipoAssinaturaDocumento.LOGIN__SENHA;
            solicitacaoSumarioAnexo.UsuarioDeveAssinar = null;

            solicitacaoSumarioAnexo.EstadoValido();

            Assert.False(solicitacaoSumarioAnexo.EhValido, solicitacaoSumarioAnexo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Assinador_Não_Seja_Funcionário_Do_CREA_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacaoSumarioAnexo = DiariaSolicitacaoSumarioAnexoValida();
            solicitacaoSumarioAnexo.TipoAssinaturaValorID = ETipoAssinaturaDocumento.LOGIN__SENHA;
            solicitacaoSumarioAnexo.UsuarioDeveAssinar = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();

            solicitacaoSumarioAnexo.EstadoValido();

            Assert.False(solicitacaoSumarioAnexo.EhValido, solicitacaoSumarioAnexo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Sumário_Anexo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacaoSumarioAnexo = DiariaSolicitacaoSumarioAnexoValida();
            solicitacaoSumarioAnexo.SumarioAnexoID = 0;

            solicitacaoSumarioAnexo.EstadoValido();

            Assert.False(solicitacaoSumarioAnexo.EhValido, solicitacaoSumarioAnexo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_Atenda_A_Todos_Os_Requisitos_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacaoSumarioAnexo = DiariaSolicitacaoSumarioAnexoValida();

            solicitacaoSumarioAnexo.EstadoValido();

            Assert.True(solicitacaoSumarioAnexo.EhValido, solicitacaoSumarioAnexo.ObterMensagensPorExtenso());
        }

        private DiariaSolicitacaoAnexo DiariaSolicitacaoSumarioAnexoValida()
        {
            return DiariaSolicitacaoAnexoBuilder
                .CriarUmaNovaDiariaSolicitacaoAnexo()
                .ComoTipoAnexoSolicitacaoDiaria(ETipoAnexoSolicitacaoDiaria.Disponiblidade_Orçamentária)
                .ComOrdem(2)
                .ComSumarioAnexo(new SumarioAnexo { SumarioAnexoID = 10 })
                .ComSituacao(ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
        }
    }
}