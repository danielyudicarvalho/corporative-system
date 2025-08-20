namespace Test.Logic.Modules.Service.Processo.Administrativo.Postagem
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.Postagem;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class ProcessoAdmPostagemCancelarNumeroARTest : BaseProcessoAdmPostagemServiceTest
    {
        [Test]
        public void Dado_Um_ProcessoAdmPostagem_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Cancelar_AR()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAdmPostagem = _service.CancelarNumeroAR(1, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmPostagem_Em_Que_A_Situação_Do_Processo_Administrativo_Não_Seja_Ativo_Não_Deve_Permitir_Cancelar_AR()
        {
            var processoAdmPostagem = ProcessoAdmPostagem();
            processoAdmPostagem.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ANEXADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);

            processoAdmPostagem = _service.CancelarNumeroAR(1, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmPostagem_Em_Que_A_Situação_Não_Seja_Ativo_Não_Deve_Permitir_Cancelar_AR()
        {
            var processoAdmPostagem = ProcessoAdmPostagem();
            processoAdmPostagem.SituacaoValorID = ESituacaoProcessoAdmPostagem.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);

            processoAdmPostagem = _service.CancelarNumeroAR(1, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmPostagem_Em_Que_O_Interessado_Do_Processo_Administrativo_Não_Esteja_Ativo_Não_Deve_Permitir_Cancelar_AR()
        {
            var processoAdmPostagem = ProcessoAdmPostagem();
            processoAdmPostagem.ProcessoAdministrativo.Interessados.ToList().ForEach(i => i.SituacaoValorID = ESituacao.CANCELADO);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);

            processoAdmPostagem = _service.CancelarNumeroAR(1, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmPostagem_Em_Que_A_Área_De_Cadastro_Seja_Diferente_Da_Área_Atual_Do_Processo_Administrativo_Não_Deve_Permitir_Cancelar_AR()
        {
            var processoAdmPostagem = ProcessoAdmPostagem();
            processoAdmPostagem.AreaCadastroID += 10;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);

            processoAdmPostagem = _service.CancelarNumeroAR(1, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmPostagem_Em_Que_O_Processo_Administrativo_Não_Tenha_Sido_Recebido_Não_Deve_Permitir_Cancelar_AR()
        {
            var processoAdmPostagem = ProcessoAdmPostagem();
            processoAdmPostagem.ProcessoAdministrativo.UsuarioRecebimentoAtualID = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);

            processoAdmPostagem = _service.CancelarNumeroAR(1, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmPostagem_Em_Que_O_Usuário_Logado_Não_Pertença_A_Área_Atual_Do_Processo_Administrativo_Não_Deve_Permitir_Cancelar_AR()
        {
            var processoAdmPostagem = ProcessoAdmPostagem();
            var usuarioLogado = new UsuarioLogado { CPF = "60259497274", Email = "teste@teste.com.br", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 100, PessoaAreas = new List<PessoaArea> { new PessoaArea { PessoaID = 100, AreaID = processoAdmPostagem.AreaCadastroID + 10 } } };
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);

            processoAdmPostagem = _service.CancelarNumeroAR(1, usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmPostagem_Em_Que_O_Processo_Administrativo_Seja_Restrito_E_O_Usuário_Logado_Não_Esteja_No_Nível_De_Acesso_Não_Deve_Permitir_Cancelar_AR()
        {
            var processoAdmPostagem = ProcessoAdmPostagem();
            processoAdmPostagem.ProcessoAdministrativo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);

            processoAdmPostagem = _service.CancelarNumeroAR(1, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmPostagem_Em_Que_Situação_Da_Postagem_Não_Seja_Informado_Identificação_AR_Não_Deve_Permitir_Cancelar_AR()
        {
            var processoAdmPostagem = ProcessoAdmPostagem();
            processoAdmPostagem.SituacaoPostagemValorID = ESituacaoPostagem.NÃO_POSTADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);

            processoAdmPostagem = _service.CancelarNumeroAR(1, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Cancelamento_De_AR_Realizado_O_Campo_SituaçãoPostagemValorID_Deve_Ser_Não_Postado()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagem);

            var processoAdmPostagem = _service.CancelarNumeroAR(1, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPostagem.NÃO_POSTADO, processoAdmPostagem.SituacaoPostagemValorID);
        }

        [Test]
        public void Dado_Um_Cancelamento_De_AR_Realizado_O_Campo_UltimoControlePostagemID_Não_Deve_Possuir_Valor()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagem);

            var processoAdmPostagem = _service.CancelarNumeroAR(1, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.False(processoAdmPostagem.UltimoControlePostagemID.HasValue);
        }

        [Test]
        public void Dado_Um_Cancelamento_De_AR_Realizado_O_Campo_DataAtualizacao_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagem);

            var processoAdmPostagem = _service.CancelarNumeroAR(1, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.True(processoAdmPostagem.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, processoAdmPostagem.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Um_Cancelamento_De_AR_Realizado_O_Campo_UsuarioAtualizacaoID_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdmPostagem);

            var processoAdmPostagem = _service.CancelarNumeroAR(1, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.True(processoAdmPostagem.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, processoAdmPostagem.UsuarioAtualizacaoID);
        }

        private ProcessoAdmPostagem ProcessoAdmPostagem()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(254)
                .ComNome("Pessoa")
                .ComCpfCnpj(_usuarioLogado.CPF)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComSituacao(ESituacao.ATIVO)
                .ComPessoa(pessoa)
                .ComCpfCnpj(pessoa.CpfCnpj)
                .ComNome(pessoa.Nome)
                .ComPessoaID(pessoa.PessoaID)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .ComDescricao("Área Atual")
                .Criar();
            var usuarioRecebimento = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome("Usuário Recebimento")
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(10)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(areaAtual)
                .ComAreaInteressada(areaAtual)
                .ComAreaOrigem(areaAtual)
                .ComUsuarioRecebimentoAtual(usuarioRecebimento)
                .AdicionarInteressado(interessado)
                .Criar();
            var controlePostagem = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComControlePostagemID(10)
                .ComNumeroAR("AR205666545BR")
                .Criar();
            return ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(20)
                .ComPessoa(pessoa)
                .ComAreaCadastro(areaAtual)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComUltimoControlePostagem(controlePostagem)
                .AdicionarControlePostagem(controlePostagem)
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .ComSituacaoPostagem(ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR)
                .Criar();
        }
    }
}