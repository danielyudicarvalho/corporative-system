using Domain.Logic.ConstantTypes.Reuniao;

namespace Test.Logic.Modules.Service.Reuniao.Convocacao
{
    using Builders.Reuniao.Convocacao;
    using Builders.Reuniao.Pauta;
    using Builders.Reuniao.Votacao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Reuniao.Convocacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    public partial class ParticipanteReuniaoConvocacaoTest
    {
        [Test]
        public void Ao_Registrar_Leitura_Da_Convocacao_E_Nao_For_Possivel_Encontrar_A_Convocacao_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>()));

            var convocacao = service.RegistrarLeitura(Guid.Empty, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Registrar_Leitura_Da_Convocacao_E_A_Mesma_Nao_Estivar_Ativa_Retornar_Quebra_De_Regra()
        {
            var convocacaoBD = ConvocacaoLeituraValida();
            convocacaoBD.SituacaoValorID = ESituacaoReuniaoConvocacao.CANCELADA;
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarLeitura(id, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Registrar_Leitura_Da_Convocacao_Em_Que_A_Pauta_Possua_Reunião_Valida_Diferente_De_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.INICIADA)
                .ComReuniaoID(10)
                .Criar();
            var convocacaoBD = ConvocacaoLeituraValida();
            convocacaoBD.Pauta.ReuniaoValida = reuniao;
            convocacaoBD.Pauta.ReuniaoValidaID = reuniao.ReuniaoID;
            convocacaoBD.Pauta.Reunioes.Add(reuniao);
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarLeitura(id, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Registrar_Leitura_Da_Convocacao_E_O_Id_Nao_For_Do_Convocado_Retornar_Quebra_De_Regra()
        {
            var convocacaoBD = ConvocacaoLeituraValida();
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarLeitura(Guid.NewGuid(), _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Registrar_Leitura_Da_Convocacao_E_O_Registro_Do_Convocado_Nao_Estiver_Atvio_Retornar_Quebra_De_Regra()
        {
            var convocacaoBD = ConvocacaoLeituraValida();
            convocacaoBD.Convocados.First().SituacaoValorID = ESituacaoReuniaoConvocado.CANCELADO;
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarLeitura(id, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Registrar_Leitura_Da_Convocacao_E_O_Convocado_Nao_Possuir_Usuario_Retornar_Quebra_De_Regra()
        {
            var convocacaoBD = ConvocacaoLeituraValida();
            convocacaoBD.Convocados.First().UsuarioID = null;
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarLeitura(id, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Registrar_Leitura_Da_Convocacao_E_Com_Um_Usuario_Diferente_Do_Convocado_Retornar_Quebra_De_Regra()
        {
            var convocacaoBD = ConvocacaoLeituraValida();
            convocacaoBD.Convocados.First().UsuarioID = 1500;
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarLeitura(id, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Registrar_Leitura_Da_Convocacao_Que_Ja_Possua_Data_De_Leitura_A_Mesma_Nao_Deve_Ser_Alterada()
        {
            var data = Now.AddDays(-5);
            var convocacaoBD = ConvocacaoLeituraValida();
            convocacaoBD.Convocados.First().DataLeitura = data;
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarLeitura(id, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(data, convocacao.Convocados.First().DataLeitura);
        }

        [Test]
        public void Ao_Registrar_Leitura_Da_Convocacao_Que_Satisfaca_Toas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var convocacaoBD = ConvocacaoLeituraValida();
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarLeitura(id, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Registrar_Leitura_Da_Convocacao_A_Data_Da_Leitura_Deve_Ser_Preenchida()
        {
            var convocacaoBD = ConvocacaoLeituraValida();
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarLeitura(id, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, convocacao.Convocados.First().DataLeitura.Value.Date);
            Assert.AreEqual(Today, convocacao.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, convocacao.UsuarioAtualizacaoID);
        }

        [Test]
        public void Ao_Registrar_Leitura_Da_Convocacao_Para_Um_Convocado_Que_Nao_Possua_Usuario_So_Deve_Ser_Permitido_Se_Usuario_Logado_For_Sistema()
        {
            var convocacaoBD = ConvocacaoLeituraValida();
            convocacaoBD.Convocados.First().UsuarioID = null;
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);
            var sistemaLogado = new UsuarioLogado { UsuarioID = EUsuario.SISTEMA.ToInt32() };

            var convocacao = service.RegistrarLeitura(id, sistemaLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(sistemaLogado.UsuarioID, convocacao.UsuarioAtualizacaoID);
        }

        [Test]
        public void Ao_Registrar_Leitura_Da_Convocacao_A_Data_Da_Leitura_Deve_Ser_Preenchida_No_Historico()
        {
            var convocacaoBD = ConvocacaoLeituraValida();
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarLeitura(id, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, convocacao.Convocados.First().Historicos.First().DataLeitura.Value.Date);
            Assert.AreEqual(EAcaoReuniaoConvocado.Convocação_Visualizada, convocacao.Convocados.First().Historicos.First().AcaoValorID);
        }

        private ReuniaoConvocacao ConvocacaoLeituraValida()
        {
            return ReuniaoConvocacaoBuilder.CriarUmaNovaConvocacao()
                .ComSituacao(ESituacaoReuniaoConvocacao.ATIVA)
                .ComPauta(ReuniaoPautaBuilder.CriarUmaNovaPauta()
                    .ComReuniaoPautaID(5)
                    .ComSituacao(ESituacaoReuniaoPauta.ATIVA)
                    .Criar())
                .ComTexto("Texto")
                .AdicionarConvocado(ReuniaoConvocadoBuilder.CriarUmNovoConvocado()
                    .ComSituacao(ESituacaoReuniaoConvocado.ATIVO)
                    .ComDataEnvio(Today)
                    .ComEmail("teste@teste.com")
                    .ComPessoaFisicaID(9)
                    .ComUsuarioID(_usuarioLogado.UsuarioID)
                    .ComId(id)
                    .Criar())
                .Criar();
        }
    }
}