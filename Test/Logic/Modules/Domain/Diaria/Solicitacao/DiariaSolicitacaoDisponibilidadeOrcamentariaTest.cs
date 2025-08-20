namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro.Arquivo;
    using Builders.Diaria;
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
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class DiariaSolicitacaoDisponibilidadeOrcamentariaTest
    {
        private readonly UsuarioLogado _usuarioLogado;

        public DiariaSolicitacaoDisponibilidadeOrcamentariaTest()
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
        public void Dado_Estado_Valido_Em_Que_O_Sumário_Anexo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var disponibilidadeOrcamentaria = DiariaSolicitacaoDisponibilidadeOrcamentariaValida();
            disponibilidadeOrcamentaria.SolicitacaoAnexo = null;

            disponibilidadeOrcamentaria.EstadoValido();

            Assert.False(disponibilidadeOrcamentaria.EhValido, disponibilidadeOrcamentaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_Não_Possua_Disponibilidade_E_O_Motivo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var disponibilidadeOrcamentaria = DiariaSolicitacaoDisponibilidadeOrcamentariaValida();
            disponibilidadeOrcamentaria.PossuiDisponibilidade = false;
            disponibilidadeOrcamentaria.DiariaMotivoRejeicao = null;

            disponibilidadeOrcamentaria.EstadoValido();

            Assert.False(disponibilidadeOrcamentaria.EhValido, disponibilidadeOrcamentaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_Não_Possua_Disponibilidade_E_O_Motivo_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var disponibilidadeOrcamentaria = DiariaSolicitacaoDisponibilidadeOrcamentariaValida();
            var motivo = DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComTipoMotivo(ETipoDiariaMotivo.Rejeitar_disponibilidade_orçamentária)
                .ComDescricao("Rejeitar")
                .ComSituacao(ESituacaoDiariaMotivo.CANCELADO)
                .Criar();
            disponibilidadeOrcamentaria.PossuiDisponibilidade = false;
            disponibilidadeOrcamentaria.DiariaMotivoRejeicao = motivo;
            disponibilidadeOrcamentaria.DiariaMotivoRejeicaoID = motivo.DiariaMotivoID;

            disponibilidadeOrcamentaria.EstadoValido();

            Assert.False(disponibilidadeOrcamentaria.EhValido, disponibilidadeOrcamentaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_Não_Possua_Disponibilidade_E_O_Motivo_Não_Seja_Do_Tipo_Rejeitar_Disponibilidade_Orçamentária_Deve_Retornar_Quebra_De_Regra()
        {
            var disponibilidadeOrcamentaria = DiariaSolicitacaoDisponibilidadeOrcamentariaValida();
            var motivo = DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComTipoMotivo(ETipoDiariaMotivo.Rejeitar_solicitação_diária)
                .ComDescricao("Rejeitar")
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .Criar();
            disponibilidadeOrcamentaria.PossuiDisponibilidade = false;
            disponibilidadeOrcamentaria.DiariaMotivoRejeicao = motivo;
            disponibilidadeOrcamentaria.DiariaMotivoRejeicaoID = motivo.DiariaMotivoID;

            disponibilidadeOrcamentaria.EstadoValido();

            Assert.False(disponibilidadeOrcamentaria.EhValido, disponibilidadeOrcamentaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_Nenhum_Anexo_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var disponibilidadeOrcamentaria = DiariaSolicitacaoDisponibilidadeOrcamentariaValida();
            disponibilidadeOrcamentaria.SolicitacaoAnexo = null;

            disponibilidadeOrcamentaria.EstadoValido();

            Assert.False(disponibilidadeOrcamentaria.EhValido, disponibilidadeOrcamentaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_Atenda_A_Todos_Os_Requisitos_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var disponibilidadeOrcamentaria = DiariaSolicitacaoDisponibilidadeOrcamentariaValida();

            disponibilidadeOrcamentaria.EstadoValido();

            Assert.True(disponibilidadeOrcamentaria.EhValido, disponibilidadeOrcamentaria.ObterMensagensPorExtenso());
        }

        private DiariaSolicitacaoDisponibilidadeOrcamentaria DiariaSolicitacaoDisponibilidadeOrcamentariaValida()
        {
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[10])
                .ComNomeArquivo("Anexo.pdf")
                .ComSumarioAnexo(new SumarioAnexo { SumarioAnexoID = 15 })
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .AdicionarPessoaArea(_usuarioLogado.PessoaAreas.First())
                .Criar();
            var sumarioAnexo = DiariaSolicitacaoAnexoBuilder
                .CriarUmaNovaDiariaSolicitacaoAnexo()
                .ComSumarioAnexoID(15)
                .ComoTipoAnexoSolicitacaoDiaria(ETipoAnexoSolicitacaoDiaria.Disponiblidade_Orçamentária)
                .ComOrdem(2)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioDeveAssinar(usuario)
                .ComAnexo(anexo)
                .ComSituacao(ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            return DiariaSolicitacaoDisponibilidadeOrcamentariaBuilder
                .CriarUmaNovaDiariaSolicitacaoDisponibilidadeOrcamentaria()
                .ComSolicitacaoAnexo(sumarioAnexo)
                .PossuindoDisponibilidade()
                .ComSituacao(ESituacaoDiariaSolicitacaoDisponibilidadeOrcamentaria.ATIVA)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
        }
    }
}