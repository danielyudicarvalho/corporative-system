namespace Test.Logic.Modules.Service.Financeiro.Boleto
{
    using Builders.Autenticacao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaJuridica;
    using Builders.Financeiro.Boleto;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public partial class GerarSegundaViaBoletoServiceTest
    {
        [Test]
        public void Dado_Obter_Para_Gerar_BoletoNet_De_Um_Boleto_Que_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var boleto = _service.ObterParaGerarBoletoNet(1, _usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Obter_Para_Gerar_BoletoNet_Em_Que_O_Usuário_Logado_Não_Seja_Funcionário_Do_CREA_E_O_Pagador_Seja_Pessoa_Física_E_O_Pagador_Não_Seja_O_Usuário_Logado_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSerImpressoPorUsuarioLogado();
            var usuarioLogado = new UsuarioLogado { PessoaID = boleto.PagadorPessoaID + 1 };
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.ObterParaGerarBoletoNet(boleto.BoletoID, usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Obter_Para_Gerar_BoletoNet_Em_Que_O_Usuário_Logado_Não_Seja_Funcionário_Do_CREA_E_O_Pagador_Seja_Pessoa_Física_E_O_Pagador_Seja_O_Usuário_Logado_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSerImpressoPorUsuarioLogado();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.ObterParaGerarBoletoNet(boleto.BoletoID, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Obter_Para_Gerar_BoletoNet_Em_Que_O_Usuário_Logado_Não_Seja_Funcionário_Do_CREA_E_O_Pagador_Seja_Pessoa_Física_E_O_Pagador_E_O_Corresponsável_Não_Seja_O_Usuário_Logado_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSerImpressoPorUsuarioLogado();
            var usuarioLogado = new UsuarioLogado { PessoaID = boleto.PagadorPessoaID + 1 };
            boleto.PessoaCorresponsavelID = usuarioLogado.PessoaID + 1;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.ObterParaGerarBoletoNet(boleto.BoletoID, usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Obter_Para_Gerar_BoletoNet_Em_Que_O_Usuário_Logado_Não_Seja_Funcionário_Do_CREA_E_O_Pagador_Seja_Pessoa_Física_E_O_Pagador_Não_Seja_O_Usuário_Logado_Mas_O_Corresponsável_Seja_O_Usuário_Logado_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSerImpressoPorUsuarioLogado();
            var usuarioLogado = new UsuarioLogado { PessoaID = boleto.PagadorPessoaID + 1 };
            boleto.PessoaCorresponsavelID = usuarioLogado.PessoaID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.ObterParaGerarBoletoNet(boleto.BoletoID, usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Obter_Para_Gerar_BoletoNet_Em_Que_O_Usuário_Logado_Não_Seja_Funcionário_Do_CREA_E_O_Pagador_Seja_Pessoa_Jurídica_E_O_Usuário_Logado_Não_Pertença_Ao_Quadro_De_Usuários_Da_Empresa_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSerImpressoPorUsuarioLogado();
            boleto.PagadorPessoa = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.ObterParaGerarBoletoNet(boleto.BoletoID, new UsuarioLogado { PessoaID = boleto.PagadorPessoaID + 1 });

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Obter_Para_Gerar_BoletoNet_Em_Que_O_Usuário_Logado_Não_Seja_Funcionário_Do_CREA_E_O_Pagador_Seja_Pessoa_Jurídica_E_O_Usuário_Logado_Pertença_Ao_Quadro_De_Usuários_Da_Empresa_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSerImpressoPorUsuarioLogado();
            var usuarioLogado = new UsuarioLogado { PessoaID = boleto.PagadorPessoaID + 1 };
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(usuarioLogado.UsuarioID)
                .Criar();
            var usuarioGrupoAcessoPerfil = UsuarioGrupoAcessoPerfilBuilder
                .CriarUmNovoUsuarioGrupoAcessoPerfil()
                .ComUsuario(usuario)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var grupoAcessoPerfil = GrupoAcessoPerfilBuilder
                .CriarUmNovoGrupoAcessoPerfil()
                .ComPerfilID((int)EPerfil.EMPRESA_DO_SISTEMA)
                .AdicionarUsuarioGrupoAcessoPerfil(usuarioGrupoAcessoPerfil)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var grupoAcesso = GrupoAcessoBuilder
                .CriarUmNovoGrupoAcesso()
                .AdicionarGrupoAcessoPerfil(grupoAcessoPerfil)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            boleto.PagadorPessoa = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .AdicionarGrupoAcesso(grupoAcesso)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.ObterParaGerarBoletoNet(boleto.BoletoID, usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Obter_Para_Gerar_BoletoNet_Em_Que_O_Usuário_Logado_Seja_Funcionário_Do_CREA_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSerImpressoPorUsuarioLogado();
            boleto.PagadorPessoaID += 1;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);

            boleto = _service.ObterParaGerarBoletoNet(boleto.BoletoID, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        private Boleto BoletoValidoParaSerImpressoPorUsuarioLogado()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj(_usuarioLogado.CPF)
                .ComNome(_usuarioLogado.Nome)
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComEmail(_usuarioLogado.Email)
                .ComTelefoneCelular()
                .ComEnderecoDeCorrespondecia()
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
            return BoletoBuilder
                .CriarUmNovoBoleto()
                .ComPagadorPessoa(pessoaFisica)
                .Criar();
        }
    }
}