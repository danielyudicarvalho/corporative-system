namespace Test.Logic.Modules.Service.Cadastro.Pessoa.PF
{
    using System;
    using System.Linq;
    using Moq;
    using NUnit.Framework;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using global::Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica;
    using global::Domain.Logic.Services.Cadastro.PessoaFisica;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PF;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using Test.Logic.Builders.Cadastro.PessoaFisica;
    using Test.Logic.Builders.Autenticacao.Usuario;
    using Test.Logic.Builders.Cadastro;

    [TestFixture]
    public class AtualizacaoCadastralTest
    {
        private readonly Mock<IPessoaFisicaRepository> repository;
        private readonly Mock<ICalendarioRepository> calendarioRepository;
        private readonly Mock<IPessoaService> pessoaService;
        private readonly Mock<IUsuarioService> usuarioService;
        private readonly IPessoaFisicaService service;

        private UsuarioLogado usuarioLogado = new UsuarioLogado { UsuarioID = 1, PerfilID = EPerfil.PROFISSIONAL_DO_SISTEMA.ToInt16() };

        public AtualizacaoCadastralTest()
        {
            repository = new Mock<IPessoaFisicaRepository>();
            repository.Setup(x => x.Atualizar(It.IsAny<PessoaFisica>())).Returns(true);
            calendarioRepository = new Mock<ICalendarioRepository>();
            pessoaService = new Mock<IPessoaService>();
            usuarioService = new Mock<IUsuarioService>();
            service = new PessoaFisicaService(repository.Object, calendarioRepository.Object, pessoaService.Object, usuarioService.Object);
        }

        [Test]
        public void Ao_Informar_Uma_Atualizacao_Cadastral_E_Nao_Encontrar_A_Pessoa_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var pessoaFisica = service.AtualizarCadastro(PessoaFisicaBuilder.CriarUmaNovaPessoaFisica().Criar(), string.Empty, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Informar_Uma_Atualizacao_Cadastral_E_A_Senha_Estiver_Incorreta_Retornar_Quebra_De_Regra()
        {
            var usuario = UsuarioBuilder.CriarUmNovoUsuario()
                .Criar();
            usuario.AdicionarQuebraDeRegra("Senha incoreta!");

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(usuario);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());

            var pessoaFisica = service.AtualizarCadastro(PessoaFisicaBuilder.CriarUmaNovaPessoaFisica().Criar(), string.Empty, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }
        
        [Test]
        public void Ao_Informar_Uma_Atualizacao_Cadastral_E_Nao_Informar_Endereco_Retornar_Quebra_De_Regra()
        {
            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());

            var pessoaView =
                PessoaFisicaBuilder.
                    CriarUmaNovaPessoaFisica()
                    .ComPessoa(
                        PessoaBuilder
                            .CriarUmaNovaPessoa()
                            .ComCpfCnpj("01343252148")
                            .ComPessoaID(5)
                            .ComEmail("teste@crea.com.br")
                            .AdicionarTelefone(TelefoneBuilder
                                .CriarUmNovoTelefone()
                                .ComDDD("67")
                                .ComNumero("99995555")
                                .ComTipoTelefone(ETipoTelefone.CELULAR)
                                .Criar())
                            .Criar())
                    .Criar();


            var pessoaFisica = service.AtualizarCadastro(pessoaView, string.Empty, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Informar_Uma_Atualizacao_Cadastral_E_Nao_Informar_Telefone_Retornar_Quebra_De_Regra()
        {
            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());

            var pessoaView =
                PessoaFisicaBuilder.
                    CriarUmaNovaPessoaFisica()
                    .ComPessoa(
                        PessoaBuilder
                            .CriarUmaNovaPessoa()
                            .ComCpfCnpj("01343252148")
                            .ComPessoaID(5)
                            .ComEmail("teste@crea.com.br")
                            .ComEnderecoDeCorrespondecia()
                            .Criar())
                    .Criar();


            var pessoaFisica = service.AtualizarCadastro(pessoaView, string.Empty, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Informar_Uma_Atualizacao_Cadastral_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());

            var pessoaView =
                PessoaFisicaBuilder.
                    CriarUmaNovaPessoaFisica()
                    .ComPessoa(
                        PessoaBuilder
                            .CriarUmaNovaPessoa()
                            .ComCpfCnpj("01343252148")
                            .ComPessoaID(5)
                            .ComEmail("teste@crea.com.br")
                            .ComEnderecoDeCorrespondecia()
                            .AdicionarTelefone(TelefoneBuilder
                                .CriarUmNovoTelefone()
                                .ComDDD("67")
                                .ComNumero("99995555")
                                .ComTipoTelefone(ETipoTelefone.CELULAR)
                                .Criar())
                            .Criar())
                    .Criar();


            var pessoaFisica = service.AtualizarCadastro(pessoaView, string.Empty, usuarioLogado);

            Assert.True(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Informar_Uma_Atualizacao_Cadastral_E_Nao_Possuir_Calendario_Valido_Ao_Finalizar_Nao_Deve_Possuir_Regsitro_De_Ataulizacao_Cadastral()
        {
            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            calendarioRepository.Setup(x => x.ObterValidoPorTipoEPefilId(It.IsAny<ETipoCalendario>(), It.IsAny<int>()));
            var pessoaView =
                PessoaFisicaBuilder.
                    CriarUmaNovaPessoaFisica()
                    .ComPessoa(
                        PessoaBuilder
                            .CriarUmaNovaPessoa()
                            .ComCpfCnpj("01343252148")
                            .ComPessoaID(5)
                            .ComEmail("teste@crea.com.br")
                            .ComEnderecoDeCorrespondecia()
                            .AdicionarTelefone(TelefoneBuilder
                                .CriarUmNovoTelefone()
                                .ComDDD("67")
                                .ComNumero("99995555")
                                .ComTipoTelefone(ETipoTelefone.CELULAR)
                                .Criar())
                            .Criar())
                    .Criar();


            var pessoaFisica = service.AtualizarCadastro(pessoaView, string.Empty, usuarioLogado);

            Assert.True(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());
            Assert.False(pessoaFisica.AtualizacoesCadastrais.Any());

        }
        
        [Test]
        public void Ao_Informar_Uma_Atualizacao_Cadastral_E_Possuir_Calendario_Valido_Ao_Finalizar_Deve_Possuir_Regsitro_De_Ataulizacao_Cadastral()
        {
            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            calendarioRepository.Setup(x => x.ObterValidoPorTipoEPefilId(It.IsAny<ETipoCalendario>(), It.IsAny<int>())).Returns(CalendarioBuilder
                .CriarUmNovoCalendario()
                .ComSituacaoValorID(ESituacaoCalendario.ATIVO)
                .ComCalendarioID(1)
                .ComDataInicio(DateTime.Today)
                .ComDataFim(DateTime.Today)
                .ComTipoCalendarioValorID(ETipoCalendario.Atualização_Cadastral)
                .Criar());

            var pessoaView =
                PessoaFisicaBuilder.
                    CriarUmaNovaPessoaFisica()
                    .ComPessoa(
                        PessoaBuilder
                            .CriarUmaNovaPessoa()
                            .ComCpfCnpj("01343252148")
                            .ComPessoaID(5)
                            .ComEmail("teste@crea.com.br")
                            .ComEnderecoDeCorrespondecia()
                            .AdicionarTelefone(TelefoneBuilder
                                .CriarUmNovoTelefone()
                                .ComDDD("67")
                                .ComNumero("99995555")
                                .ComTipoTelefone(ETipoTelefone.CELULAR)
                                .Criar())
                            .Criar())
                    .Criar();


            var pessoaFisica = service.AtualizarCadastro(pessoaView, string.Empty, usuarioLogado);

            Assert.True(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());
            Assert.True(pessoaFisica.AtualizacoesCadastrais.Any());

        }

        [Test]
        public void Ao_Informar_Uma_Atualizacao_Cadastral_E_Possuir_Calendario_Valido_Ao_Finalizar_Deve_Possuir_Regsitro_De_Ataulizacao_Cadastral_Ativa_Com_Telefone_E_Endereco()
        {
            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            calendarioRepository.Setup(x => x.ObterValidoPorTipoEPefilId(It.IsAny<ETipoCalendario>(), It.IsAny<int>())).Returns(CalendarioBuilder
                .CriarUmNovoCalendario()
                .ComSituacaoValorID(ESituacaoCalendario.ATIVO)
                .ComCalendarioID(1)
                .ComDataInicio(DateTime.Today)
                .ComDataFim(DateTime.Today)
                .ComTipoCalendarioValorID(ETipoCalendario.Atualização_Cadastral)
                .Criar());

            var pessoaView =
                PessoaFisicaBuilder.
                    CriarUmaNovaPessoaFisica()
                    .ComPessoa(
                        PessoaBuilder
                            .CriarUmaNovaPessoa()
                            .ComCpfCnpj("01343252148")
                            .ComPessoaID(5)
                            .ComEmail("teste@crea.com.br")
                            .ComEnderecoDeCorrespondecia()
                            .AdicionarTelefone(TelefoneBuilder
                                .CriarUmNovoTelefone()
                                .ComDDD("67")
                                .ComNumero("99995555")
                                .ComTipoTelefone(ETipoTelefone.CELULAR)
                                .Criar())
                            .Criar())
                    .Criar();


            var pessoaFisica = service.AtualizarCadastro(pessoaView, string.Empty, usuarioLogado);

            Assert.True(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());
            Assert.True(pessoaFisica.AtualizacoesCadastrais.Any(x=>x.SituacaoValorID == ESituacaoAtualizacaoCadastral.ATIVO && x.Telefones.Any() && x.Enderecos.Any()));

        }


        private PessoaFisica ObterPessoaFisica()
        {
            return PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(PessoaBuilder
                    .CriarUmaNovaPessoa()
                    .ComCpfCnpj("01343252148")
                    .ComPessoaID(5)
                    .ComEmail("teste@crea.com.br")
                    .Criar())
                .Criar();
        }
    }
}
