namespace Test.Logic.Modules.Service.Processo.Administrativo
{
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.Processo.Administrativo;
    using System.Collections.Generic;
    using Test.Logic.Builders.Administracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;
    using System;

    [TestFixture]
    public class NovoProcessoAdministrativoTest
    {
        private readonly INovoProcessoAdministrativoService _service;
        private readonly Mock<IProcessoAdministrativoRepository> _repositorioProcessoAdministrativo;
        private readonly UsuarioLogado _usuarioLogado;

        public NovoProcessoAdministrativoTest()
        {
            _repositorioProcessoAdministrativo = new Mock<IProcessoAdministrativoRepository>();
            var protocoloService = new Mock<IProtocoloService>();
            var repositorioArea = new Mock<IAreaRepository>();

            ConfigurarMock(protocoloService, repositorioArea);

            _service = new NovoProcessoAdministrativoService(_repositorioProcessoAdministrativo.Object, protocoloService.Object, repositorioArea.Object);
            _usuarioLogado = new UsuarioLogado { CPF = "31061756211", Email = "teste@teste.com.br", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 33, PessoaID = 36 , PessoaAreas = new List<PessoaArea> { PessoaAreaBuilder.CriarUmaNovaPessoaArea().ComDataInicio(Today.AddYears(-1)).ComAreaID(1).Criar()}};
        }

        [Test]
        public void Dado_Um_Processo_Físico_Que_Não_Tenha_Informado_O_Número_Do_Protocolo_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoFisicoValidoParaCadastro();
            processoAdministrativo.NumeroProtocolo = null;
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Físico_Que_Não_Tenha_Informado_A_Data_Da_Geração_Do_Protocolo_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoFisicoValidoParaCadastro();
            processoAdministrativo.DataGeracaoProtocolo = null;
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Físico_Que_Tenha_Informado_A_Data_Da_Geração_Do_Protocolo_Inválida_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoFisicoValidoParaCadastro();
            processoAdministrativo.DataGeracaoProtocolo = MinValue;
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Físico_Que_Tenha_Informado_A_Data_Da_Geração_Do_Protocolo_Futura_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoFisicoValidoParaCadastro();
            processoAdministrativo.DataGeracaoProtocolo = Today.AddDays(1);
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Físico_Que_Tenha_Informado_Um_Número_De_Protocolo_Que_Já_Tenha_Sido_Utilizado_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoFisicoValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(true);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Não_Tenha_Informado_O_Serviço_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            processoAdministrativo.Servico = null;
            processoAdministrativo.ServicoID = 0;
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Não_Tenha_Informado_A_Área_De_Origem_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            processoAdministrativo.AreaOrigem = null;
            processoAdministrativo.AreaOrigemID = 0;
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Não_Tenha_Informado_O_Nível_De_Acesso_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            processoAdministrativo.NivelAcessoValorID = 0;
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Não_Tenha_Informado_A_Área_Interessada_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            processoAdministrativo.AreaInteressada = null;
            processoAdministrativo.AreaInteressadaID = 0;
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Não_Tenha_Informado_O_Assunto_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            processoAdministrativo.Assunto = null;
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Não_Tenha_Informado_Ao_Menos_Um_Interessado_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            processoAdministrativo.Interessados.Clear();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Tenha_Informado_Interessado_Sem_CpfCnpj_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            processoAdministrativo.Interessados.ToList().ForEach(i => { i.CpfCnpj = string.Empty; });
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Tenha_Informado_Interessado_Sem_Nome_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            processoAdministrativo.Interessados.ToList().ForEach(i => { i.Nome = string.Empty; });
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Tenha_Informado_Interessado_Com_Cpf_Inválido_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            processoAdministrativo.Interessados.ToList().ForEach(i => { i.CpfCnpj = "99999999999"; });
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Tenha_Informado_Interessado_Com_Cnpj_Inválido_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            processoAdministrativo.Interessados.ToList().ForEach(i => { i.CpfCnpj = "99999999999999"; });
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Tenha_Informado_Interessado_Com_Cpf_Inválido_Com_Quantidade_De_Caracteres_Menor_Que_11_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            processoAdministrativo.Interessados.ToList().ForEach(i => { i.CpfCnpj = "123456789"; });
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Tenha_Informado_Interessado_Com_Cnpj_Inválido_Com_Quantidade_De_Caracteres_Menor_Que_14_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            processoAdministrativo.Interessados.ToList().ForEach(i => { i.CpfCnpj = "1234567898412"; });
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Tenha_Informado_Interessado_Com_Email_Inválido_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            processoAdministrativo.Interessados.ToList().ForEach(i => { i.Email = "email@email"; });
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Tenha_Informado_Interessado_Duplicado_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            processoAdministrativo.Interessados.Add(processoAdministrativo.Interessados.Last());
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gerar_Um_Novo_Processo_E_O_Usuario_Logado_Nao_Pertenca_A_Area_De_Origem_Do_Processo_Retornar_Quebra_De_Regra()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            processoAdministrativo.AreaOrigemID = 5000;
            processoAdministrativo.Interessados.Add(processoAdministrativo.Interessados.Last());
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Dado_Um_Processo_Gerado_O_Campo_Data_De_Cadastro_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.DataCadastro.Date, Today);
        }

        [Test]
        public void Dado_Um_Processo_Gerado_O_Campo_Usuario_De_Cadastro_Deve_Corresponder_Ao_Usuario_Logado()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.UsuarioCadastroID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dado_Um_Processo_Gerado_A_Área_Atual_Deve_Ser_A_Área_De_Origem()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.AreaAtualID, processoAdministrativo.AreaOrigemID);
        }

        [Test]
        public void Dado_Um_Processo_Restrito_Gerado_O_Usuario_De_Cadastro_Deve_Estar_Na_Lista_De_Restrições_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            processoAdministrativo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.NivelAcessos.Any(na => na.UsuarioID == processoAdministrativo.UsuarioCadastroID));
        }

        [Test]
        public void Dado_Um_Processo_Restrito_Gerado_O_Usuario_De_Cadastro_Deve_Estar_Na_Lista_De_Restrições_Do_Processo_Como_Ativo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            processoAdministrativo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.NivelAcessos.Any(na => na.SituacaoValorID == ESituacao.ATIVO && na.UsuarioID == processoAdministrativo.UsuarioCadastroID));
        }

        [Test]
        public void Dado_Um_Processo_Restrito_Gerado_Deve_Possuir_Ao_Menos_Um_Interessado()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            processoAdministrativo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.Interessados.Any());
        }

        [Test]
        public void Dado_Um_Processo_Gerado_A_Situação_Deve_Ser_Ativo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.SituacaoValorID, ESituacaoProcessoAdministrativo.ATIVO);
        }

        [Test]
        public void Dado_Um_Processo_Digital_Gerado_O_Campo_ProtocoloID_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.ProtocoloID.HasValue, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Físico_Gerado_O_Campo_ProtocoloID_Deve_Estar_Vazio()
        {
            var processoAdministrativo = ObterProcessoAdministrativoFisicoValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.False(processoAdministrativo.ProtocoloID.HasValue);
        }

        [Test]
        public void Dado_Um_Processo_Digital_Gerado_O_Campo_Número_Do_Processo_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(!string.IsNullOrWhiteSpace(processoAdministrativo.NumeroProtocolo));
        }

        [Test]
        public void Dado_Um_Processo_Gerado_O_Campo_AreaInteressadaDescricao_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(!string.IsNullOrWhiteSpace(processoAdministrativo.AreaInteressadaDescricao));
        }

        [Test]
        public void Dado_Um_Processo_Gerado_O_Campo_UsuarioRecebimentoAtualID_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.UsuarioRecebimentoAtualID.HasValue);
        }

        [Test]
        public void Dado_Um_Processo_Gerado_O_Campo_UsuarioRecebimentoAtualID_Deve_Ser_O_ID_Do_Usuário_Logado()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.UsuarioRecebimentoAtualID.HasValue);
            Assert.AreEqual(processoAdministrativo.UsuarioRecebimentoAtualID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dado_Um_Processo_Gerado_A_Última_Ação_Do_Processo_Deve_Ser_Novo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.UltimaAcaoValorID, EAcaoProcessoAdministrativo.Novo);
        }

        [Test]
        public void Dado_Um_Processo_Gerado_A_Ação_Do_Último_Histórico_Deve_Ser_A_Última_Ação_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().AcaoValorID, processoAdministrativo.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Um_Processo_Gerado_A_Área_De_Origem_Do_Último_Histórico_Deve_Ser_A_Área_De_Origem_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().AreaOrigemID, processoAdministrativo.AreaOrigemID);
        }

        [Test]
        public void Dado_Um_Processo_Gerado_A_Área_Atual_Do_Último_Histórico_Deve_Ser_A_Área_Atual_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().AreaAtualID, processoAdministrativo.AreaAtualID);
        }

        [Test]
        public void Dado_Um_Processo_Gerado_A_Área_Interessada_Do_Último_Histórico_Deve_Ser_A_Área_Interessada_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().AreaInteressadaID, processoAdministrativo.AreaInteressadaID);
        }

        [Test]
        public void Dado_Um_Processo_Gerado_A_Descrição_Da_Área_Interessada_Do_Último_Histórico_Deve_Ser_A_Descrição_Da_Área_Interessada_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().AreaInteressadaDescricao, processoAdministrativo.AreaInteressadaDescricao);
        }

        [Test]
        public void Dado_Um_Processo_Gerado_O_Serviço_Do_Último_Histórico_Deve_Ser_O_Serviço_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().ServicoID, processoAdministrativo.ServicoID);
        }

        [Test]
        public void Dado_Um_Processo_Gerado_A_Situação_Do_Último_Histórico_Deve_Ser_A_Situação_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().SituacaoValorID, processoAdministrativo.SituacaoValorID);
        }

        [Test]
        public void Dado_Um_Processo_Gerado_O_Nível_De_Acesso_Do_Último_Histórico_Deve_Ser_O_Nível_De_Acesso_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().NivelAcessoValorID, processoAdministrativo.NivelAcessoValorID);
        }

        [Test]
        public void Dado_Um_Processo_Gerado_O_UsuarioRecebimentoAtualID_Do_Último_Histórico_Deve_Ser_O_UsuarioRecebimentoAtualID_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().UsuarioRecebimentoAtualID, processoAdministrativo.UsuarioRecebimentoAtualID);
        }

        [Test]
        public void Dado_Um_Processo_Gerado_O_Assunto_Do_Último_Histórico_Deve_Ser_O_Assunto_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().Assunto, processoAdministrativo.Assunto);
        }

        [Test]
        public void Dado_Um_Processo_Físico_Gerado_O_Número_Do_Protocolo_Do_Último_Histórico_Deve_Ser_O_Número_Do_Protocolo_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoFisicoValidoParaCadastro();
            var numeroProtocoloOriginal = processoAdministrativo.NumeroProtocolo;
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().NumeroProtocolo, numeroProtocoloOriginal);
        }

        [Test]
        public void Dado_Um_Processo_Físico_Gerado_A_Data_Da_Geração_Do_Protocolo_Do_Último_Histórico_Deve_Ser_A_Data_Da_Geração_Do_Protocolo_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoFisicoValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().DataGeracaoProtocolo, processoAdministrativo.DataGeracaoProtocolo);
        }

        [Test]
        public void Dado_Um_Processo_Digital_Que_Informou_Todos_Os_Campos_Obrigatórios_Deve_Gerar_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Físico_Que_Informou_Todos_Os_Campos_Obrigatórios_Deve_Gerar_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoFisicoValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Novo_Processo_Digital_O_Campo_Id_Deve_Possuir_Um_Novo_Guid()
        {
            var processoAdministrativo = ObterProcessoAdministrativoDigitalValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreNotEqual(Guid.Empty,processoAdministrativo.Id);

        }

        [Test]
        public void Ao_Gerar_Um_Novo_Processo_Físico_O_Campo_Id_Deve_Possuir_Um_Novo_Guid()
        {
            var processoAdministrativo = ObterProcessoAdministrativoFisicoValidoParaCadastro();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Novo(processoAdministrativo, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreNotEqual(Guid.Empty, processoAdministrativo.Id);
        }

        private void ConfigurarMock(Mock<IProtocoloService> protocoloService, Mock<IAreaRepository> repositorioArea)
        {
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.Inserir(It.IsAny<ProcessoAdministrativo>())).Returns(true);
            protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(new Protocolo { NumeroProtocolo = "20170000000", TipoProtocoloValorID = ETipoProtocolo.Processo_Administrativo, Tipo = "P" });
            repositorioArea.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(new Area { AreaID = 1, Descricao = "Area Interessada" });
        }
        private ProcessoAdministrativo ObterProcessoAdministrativoDigitalValidoParaCadastro()
        {
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                .ComAreaOrigem(new Area { AreaID = 1, Descricao = "Area Origem" })
                .ComAreaInteressada(new Area { AreaID = 1 })
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .AdicionarInteressado(new ProcessoAdmInteressado { PessoaID = 1, CpfCnpj = "89456158900", Nome = "Interessado", SituacaoValorID = ESituacao.ATIVO })
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                .ComAssunto("Assunto")
                .Criar();
        }
        private ProcessoAdministrativo ObterProcessoAdministrativoFisicoValidoParaCadastro()
        {
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                .ComAreaOrigem(new Area { AreaID = 1, Descricao = "Area Origem" })
                .ComAreaInteressada(new Area { AreaID = 1 })
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .AdicionarInteressado(new ProcessoAdmInteressado { PessoaID = 1, CpfCnpj = "89456158900", Nome = "Interessado", SituacaoValorID = ESituacao.ATIVO })
                .ComNumeroProtocolo("123456")
                .ComDataGeracaoProtocolo(Today)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Físico)
                .ComAssunto("Assunto")
                .Criar();
        }
    }
}