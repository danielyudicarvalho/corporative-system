using Domain.Logic.ConstantTypes.Reuniao;

namespace Test.Logic.Modules.Service.Reuniao.Convocacao
{
    using Builders.Administracao;
    using Builders.Reuniao.Agenda;
    using Builders.Reuniao.Convocacao;
    using Builders.Reuniao.Pauta;
    using Builders.Reuniao.Votacao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Administracao.Notificacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Reuniao.Convocacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ReuniaoConvocacaoServiceTest
    {
        private const string _enderecoDaAplicacao = "EnderecoDaAplicacao";

        [Test]
        public void Dado_Enviar_Convocação_Em_Que_A_Convocação_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var convocacao = _service.Enviar(10, _enderecoDaAplicacao, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Convocação_Em_Que_A_Convocação_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaEnviarConvocacao();
            convocacao.SituacaoValorID = ESituacaoReuniaoConvocacao.CANCELADA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.Enviar(convocacao.ReuniaoConvocacaoID, _enderecoDaAplicacao, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Convocação_Em_Que_A_Pauta_Possua_Reunião_Valida_Diferente_De_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.INICIADA)
                .ComReuniaoID(10)
                .Criar();
            var convocacao = ConvocacaoValidaParaEnviarConvocacao();
            convocacao.Pauta.ReuniaoValida = reuniao;
            convocacao.Pauta.ReuniaoValidaID = reuniao.ReuniaoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.Enviar(convocacao.ReuniaoConvocacaoID, _enderecoDaAplicacao, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Convocação_Em_Que_A_Pauta_Da_Convocação_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaEnviarConvocacao();
            convocacao.Pauta.SituacaoValorID = ESituacaoReuniaoPauta.CANCELADA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.Enviar(convocacao.ReuniaoConvocacaoID, _enderecoDaAplicacao, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Convocação_Em_Que_A_Mesma_Não_Possua_Convocados_Ativos_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaEnviarConvocacao();
            convocacao.Convocados.ToList().ForEach(convocado => convocado.SituacaoValorID = ESituacaoReuniaoConvocado.CANCELADO);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.Enviar(convocacao.ReuniaoConvocacaoID, _enderecoDaAplicacao, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Convocação_Em_Que_A_Mesma_Já_Tenha_Sido_Enviada_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaEnviarConvocacao();
            convocacao.DataEnvio = Today.AddDays(-1);
            convocacao.UsuarioEnvioID = _usuarioLogado.UsuarioID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.Enviar(convocacao.ReuniaoConvocacaoID, _enderecoDaAplicacao, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Convocação_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaEnviarConvocacao());

            var convocacao = _service.Enviar(10, _enderecoDaAplicacao, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Convocação_Realizada_O_Usuário_De_Envio_Da_Convocação_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaEnviarConvocacao());

            var convocacao = _service.Enviar(10, _enderecoDaAplicacao, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacao.UsuarioEnvioID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, convocacao.UsuarioEnvioID);
        }

        [Test]
        public void Dado_Enviar_Convocação_Realizada_A_Data_De_Envio_Da_Convocação_Deve_Estar_Preenchida_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaEnviarConvocacao());

            var convocacao = _service.Enviar(10, _enderecoDaAplicacao, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacao.DataEnvio.HasValue);
            Assert.AreEqual(Today, convocacao.DataEnvio.Value.Date);
        }

        [Test]
        public void Dado_Enviar_Convocação_Realizada_O_Usuário_De_Envio_Dos_Convocados_Ativos_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Usuário_Logado()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaEnviarConvocacao());

            var convocacao = _service.Enviar(10, _enderecoDaAplicacao, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacao.ConvocadosAtivos.All(c => c.UsuarioEnvioID.HasValue));
            Assert.True(convocacao.ConvocadosAtivos.All(c => c.UsuarioEnvioID == _usuarioLogado.UsuarioID));
        }

        [Test]
        public void Dado_Enviar_Convocação_Realizada_A_Data_De_Envio_Dos_Convocados_Ativos_Devem_Estar_Preenchidas_E_Devem_Corresponder_Ao_Dia_De_Hoje()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaEnviarConvocacao());

            var convocacao = _service.Enviar(10, _enderecoDaAplicacao, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacao.ConvocadosAtivos.All(c => c.DataEnvio.HasValue));
            Assert.True(convocacao.ConvocadosAtivos.All(c => c.DataEnvio.Value.Date == Today));
        }

        [Test]
        public void Dado_Enviar_Convocação_Realizada_Os_Convocados_Ativos_Devem_Possuir_Histórico_Valido()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaEnviarConvocacao());

            var convocacao = _service.Enviar(10, _enderecoDaAplicacao, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacao.ConvocadosAtivos.All(c => c.Historicos.Any(h => h.AcaoValorID == EAcaoReuniaoConvocado.Envio && h.Email == null && h.Usuario == null && h.DataEnvio.DateToStr() == c.DataEnvio.DateToStr() && h.UsuarioEnvioID == c.UsuarioEnvioID)));
        }

        [Test]
        public void Dado_Enviar_Convocação_Realizada_O_Email_Deve_Ser_Enviado()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaEnviarConvocacao());

            _service.Enviar(10, _enderecoDaAplicacao, _usuarioLogado);

            _enviarEmail.Verify(_ => _.EnviarEmailNotificador(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>()));
        }

        [Test]
        public void Dado_Enviar_Convocação_Realizada_Em_Que_A_Convocação_Possua_Convocados_Ativos_Com_Usuário_No_Sistema_A_Notificação_Deve_Ser_Enviada()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaEnviarConvocacao());

            _service.Enviar(10, _enderecoDaAplicacao, _usuarioLogado);

            _notificacaoService.Verify(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>()));
        }

        private ReuniaoConvocacao ConvocacaoValidaParaEnviarConvocacao()
        {
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao(EAreaInstancia.Câmara_Especializada_de_Agronomia.Descricao())
                .ComAreaID((int)EAreaInstancia.Câmara_Especializada_de_Agronomia)
                .Criar();
            var agenda = AgendaReuniaoBuilder
                .CriarUmaNovaAgendaReuniao()
                .ComSituacaoValorID(ESituacaoAgendaReuniao.ATIVO)
                .ComAgendaReuniaoID(5)
                .ComFinalidadeValorID(EFinalidadeReuniao.Câmara_especializada)
                .ComArea(area)
                .ComTipoReuniaoValorID(ETipoReuniao.Ordinária)
                .ComDataHoraInicio(Today.AddDays(1))
                .ComDataHoraPrevisaoFim(Today.AddDays(2))
                .Criar();
            var pauta = ReuniaoPautaBuilder
                .CriarUmaNovaPauta()
                .ComAgendaReuniao(agenda)
                .ComSituacao(ESituacaoReuniaoPauta.ATIVA)
                .ComReuniaoPautaID(15)
                .Criar();
            var convocacaoPessoaFisica = ReuniaoConvocadoBuilder
                .CriarUmNovoConvocado()
                .ComPessoaFisicaID(_usuarioLogado.PessoaID)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComEmail("email_@gmail.com")
                .ComSituacao(ESituacaoReuniaoConvocado.ATIVO)
                .ComId(Guid.NewGuid())
                .Criar();
            var convocacaoExterno = ReuniaoConvocadoBuilder
                .CriarUmNovoConvocado()
                .ComSituacao(ESituacaoReuniaoConvocado.ATIVO)
                .ComEmail("email_@gmail.com")
                .ComId(Guid.NewGuid())
                .Criar();
            return ReuniaoConvocacaoBuilder
                .CriarUmaNovaConvocacao()
                .ComSituacao(ESituacaoReuniaoConvocacao.ATIVA)
                .ComTexto("Texto da Convocação")
                .ComPauta(pauta)
                .AdicionarConvocado(convocacaoPessoaFisica)
                .AdicionarConvocado(convocacaoExterno)
                .Criar();
        }
    }
}