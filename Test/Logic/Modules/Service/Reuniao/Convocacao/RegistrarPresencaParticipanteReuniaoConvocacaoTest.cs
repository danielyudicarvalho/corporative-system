namespace Test.Logic.Modules.Service.Reuniao.Convocacao
{
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using Builders.Reuniao.Convocacao;
    using Builders.Reuniao.Pauta;
    using Builders.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using global::Domain.Logic.Entities.Reuniao.Convocacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;
    using Test.Logic.Builders.Cadastro.PessoaFisica;
    using Test.Logic.Builders.Cadastro;
    using Commons.Util;

    public partial class ParticipanteReuniaoConvocacaoTest
    {
        [Test]
        public void Ao_Registrar_Presenca_Da_Convocacao_E_Nao_For_Possivel_Encontrar_A_Convocacao_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>()));

            var convocacao = service.RegistrarPresenca(Guid.Empty, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Registrar_Presenca_Da_Convocacao_E_O_Usuario_For_Grupo_Acesso_Externo_E_Nao_For_O_Convocado_Retornar_Quebra_De_Regra()
        {
            var convocacaoBD = ConvocacaoPresencaValida();
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarPresenca(id, usuarioExterno);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Registrar_Presenca_Da_Convocacao_E_O_Usuario_For_Grupo_Acesso_CREA_E_Nao_For_O_Convocado_Retornar_Retornar_Quebra_De_Regra()
        {    var convocacaoBD = ConvocacaoPresencaValida();
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var usuarioLogado = new UsuarioLogado { PessoaID = 15, GrupoAcessoID = EGrupoAcesso.CREA.ToInt32() };

            var convocacao = service.RegistrarPresenca(id, usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Registrar_Presenca_Da_Convocacao_E_O_Usuario_For_Grupo_Acesso_CREA_E_Nao_For_O_Convocado_E_O_Convocado_Nao_Possuir_Vinculo_Com_Pessoa_Fisica_Retornar_Sucesso()
        {
            var convocacaoBD = ConvocacaoPresencaValida();
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);
            convocacaoBD.Convocados.First().PessoaFisica = null;
            convocacaoBD.Convocados.First().PessoaFisicaID = null;

            var usuarioLogado = new UsuarioLogado { PessoaID = 15, GrupoAcessoID = EGrupoAcesso.CREA.ToInt32(), UsuarioID = 1232 };

            var convocacao = service.RegistrarPresenca(id, usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Registrar_Presenca_Da_Convocacao_E_O_Usuario_For_Grupo_Acesso_CREA_E_Nao_For_O_Convocado_E_O_Convocado_Nao_Possuir_Usuario_Retornar_Sucesso()
        {
            var convocacaoBD = ConvocacaoPresencaValida();
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);
            convocacaoBD.Convocados.First().PessoaFisica.Usuarios.Clear();

            var usuarioLogado = new UsuarioLogado { PessoaID = 15, GrupoAcessoID = EGrupoAcesso.CREA.ToInt32(), UsuarioID = 1232 };

            var convocacao = service.RegistrarPresenca(id, usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Registrar_Presenca_Da_Convocacao_E_O_Usuario_For_Grupo_Acesso_Externo_E_For_O_Convocado_Retornar_Sucesso()
        {
            var convocacaoBD = ConvocacaoPresencaValida();
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            convocacaoBD.Convocados.First(x => x.Id == id).PessoaFisicaID = usuarioExterno.PessoaID;

            var convocacao = service.RegistrarPresenca(id, usuarioExterno);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Registrar_Presenca_Da_Convocacao_E_O_Usuario_For_Sistema_Retornar_Sucesso()
        {
            var convocacaoBD = ConvocacaoPresencaValida();
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarPresenca(id, new UsuarioLogado(EUsuario.SISTEMA));

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Registrar_Presenca_Da_Convocacao_E_A_Mesma_Nao_Estivar_Ativa_Retornar_Quebra_De_Regra()
        {
            var convocacaoBD = ConvocacaoPresencaValida();
            convocacaoBD.SituacaoValorID = ESituacaoReuniaoConvocacao.CANCELADA;
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarPresenca(id, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Registrar_Presenca_Da_Convocacao_Em_Que_A_Pauta_Possua_Reunião_Valida_Diferente_De_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.INICIADA)
                .ComReuniaoID(10)
                .Criar();
            var convocacaoBD = ConvocacaoPresencaValida();
            convocacaoBD.Pauta.ReuniaoValida = reuniao;
            convocacaoBD.Pauta.ReuniaoValidaID = reuniao.ReuniaoID;
            convocacaoBD.Pauta.Reunioes.Add(reuniao);
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarPresenca(id, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Registrar_Presenca_Da_Convocacao_E_O_Id_Nao_For_Do_Convocado_Retornar_Quebra_De_Regra()
        {
            var convocacaoBD = ConvocacaoPresencaValida();
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarPresenca(Guid.NewGuid(), _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Registrar_Presenca_Da_Convocacao_E_O_Registro_Do_Convocado_Nao_Estiver_Atvio_Retornar_Quebra_De_Regra()
        {
            var convocacaoBD = ConvocacaoPresencaValida();
            convocacaoBD.Convocados.First().SituacaoValorID = ESituacaoReuniaoConvocado.CANCELADO;
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarPresenca(id, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Registrar_Presenca_Da_Convocacao_Que_Ja_Possua_Data_De_Leitura_A_Mesma_Nao_Deve_Ser_Alterada()
        {
            var data = Now.AddDays(-1);
            var convocacaoBD = ConvocacaoPresencaValida();
            convocacaoBD.Convocados.First().DataLeitura = data;
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarPresenca(id, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(data, convocacao.Convocados.First().DataLeitura);
        }

        [Test]
        public void Ao_Registrar_Presenca_Da_Convocacao_Que_Satisfaca_Toas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var convocacaoBD = ConvocacaoPresencaValida();
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarPresenca(id, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Registrar_Presensa_Da_Convocacao_A_Data_Da_Leitura_Deve_Estar_Preenchida_E_O_TipoConfirmacaoValorID_Deve_Ser_Presença_Confirmada()
        {
            var convocacaoBD = ConvocacaoPresencaValida();
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarPresenca(id, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacao.Convocados.First().DataLeitura.HasValue);
            Assert.AreEqual(ETipoConfirmacaoPresenca.Presença_Confirmada, convocacao.Convocados.First().TipoConfirmacaoValorID);
            Assert.AreEqual(Today, convocacao.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, convocacao.UsuarioAtualizacaoID);
        }

        [Test]
        public void Ao_Registrar_Presensa_Da_Convocacao_O_Presença_Confirmada_Deve_Ser_Preenchida_No_Historico()
        {
            var convocacaoBD = ConvocacaoPresencaValida();
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarPresenca(id, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoConfirmacaoPresenca.Presença_Confirmada, convocacao.Convocados.First().Historicos.Last().TipoConfirmacaoValorID);
            Assert.AreEqual(EAcaoReuniaoConvocado.Presença__Ausência, convocacao.Convocados.First().Historicos.Last().AcaoValorID);
        }

        [Test]
        public void Ao_Registrar_Presensa_Da_Convocacao_Que_Possua_Ausência_Informada_A_Justificativa_Deve_Ser_Removida()
        {
            var convocacaoBD = ConvocacaoPresencaValida();
            convocacaoBD.Convocados.First().TipoConfirmacaoValorID = ETipoConfirmacaoPresenca.Justificativa_de_Ausência_Informada;
            convocacaoBD.Convocados.First().Justificativa = "Teste justificativa";
            repository.Setup(x => x.ObterPorConvocadoID(It.IsAny<Guid>())).Returns(convocacaoBD);

            var convocacao = service.RegistrarPresenca(id, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoConfirmacaoPresenca.Presença_Confirmada, convocacao.Convocados.First().TipoConfirmacaoValorID);
            Assert.AreEqual(null, convocacao.Convocados.First().Justificativa);
            Assert.AreEqual(ETipoConfirmacaoPresenca.Presença_Confirmada, convocacao.Convocados.First().Historicos.Last().TipoConfirmacaoValorID);
        }

        private ReuniaoConvocacao ConvocacaoPresencaValida()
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
                    .ComDataEnvio(Now.AddDays(-2))
                    .ComDataLeitura(Now.AddDays(-1))
                    .ComEmail("teste@teste.com")                    
                    .ComPessoaFisica(PessoaFisicaBuilder.CriarUmaNovaPessoaFisica()
                                        .ComUsuario()                                    
                                        .ComPessoa(PessoaBuilder.CriarUmaNovaPessoa()
                                                    .ComNome("Fulano")
                                                    .ComPessoaID(_usuarioLogado.PessoaID)
                                                    .Criar())
                                        .Criar())
                    .ComId(id)
                    .Criar())
                .Criar();
        }
    }
}