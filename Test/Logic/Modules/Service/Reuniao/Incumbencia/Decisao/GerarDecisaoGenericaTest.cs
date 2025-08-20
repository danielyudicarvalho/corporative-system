namespace Test.Logic.Modules.Service.Reuniao.Incumbencia.Decisao
{
    using Moq;
    using System;
    using System.Linq;
    using NUnit.Framework;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using Test.Logic.Builders.Reuniao.Incumbencia;
    using static System.DateTime;

    [TestFixture]
    public  partial class DecisaoReuniaoTest
    {
        [Test]
        public void Ao_Gerar_Decisao_Generica_E_Nao_Encontrar_A_Reuniao_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));
            var reuniao = service.GerarDecisaoGenerica(Guid.Empty, usuarioLogado);

            Assert.False(reuniao.EhValido,reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Decisao_Generica_E_A_Situacao_Da_Reuniao_Nao_For_Encerrada_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoDecisao();
            reuniaoBD.SituacaoValorID = ESituacaoReuniao.EM_ANDAMENTO;
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);
            
            var reuniao = service.GerarDecisaoGenerica(codigoReuniao, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Decisao_Generica_E_O_Ultimo_Numero_De_Decisao_Nao_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoDecisao();
            reuniaoBD.UltimoNumeroDecisao = null;
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.GerarDecisaoGenerica(codigoReuniao, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Decisao_Generica_E_Nao_Possuir_Item_Generico_Para_Votacao_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoDecisao();
            reuniaoBD.Votacoes.First().ItensVotacao.ToList().ForEach(c => { c.Item.ProcessoAdmDocumentoID = 1; });
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.GerarDecisaoGenerica(codigoReuniao, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Decisao_Generica_E_O_Mesmo_Ja_Possuir_Decisao_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoDecisao();
            reuniaoBD.Votacoes.First().ItensVotacao.ToList().ForEach(c => c.Decisoes.Add(ReuniaoDecisaoItemBuilder.CriarUmaNovaDecisao().ComSituacaoDecisaoValorID(ESituacaoDecisaoReuniao.PENDENTE).Criar()));
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.GerarDecisaoGenerica(codigoReuniao, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Decisao_Generica_E_Nao_For_Possivel_Obter_A_Mensagem_Padrao_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoDecisao();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            mensagemService.Setup(
                x => x.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao{EhValido =  false});

            var reuniao = service.GerarDecisaoGenerica(codigoReuniao, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Decisao_Generica_E_A_Reuniao_Estiver_Acontecido_A_Mais_De_Um_Ano_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoDecisao();
            reuniaoBD.Pauta.Agenda.Exercicio = Today.AddYears(-2).Year;

            mensagemService.Setup(
                x => x.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao { MensagemFormatada = "TESTE" });

            var reuniao = service.GerarDecisaoGenerica(codigoReuniao, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gerar_Decisao_Generica_E_Agenda_Da_Reuniao_For_Futura_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoDecisao();
            reuniaoBD.Pauta.Agenda.Exercicio = Today.AddYears(1).Year;

            mensagemService.Setup(
                x => x.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao{MensagemFormatada = "TESTE"});

            var reuniao = service.GerarDecisaoGenerica(codigoReuniao, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Decisao_Generica_O_Processo_Adm_Nao_Foi_Gerado_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoDecisao();
            reuniaoBD.ProcessoAdministrativoID = null;

            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            mensagemService.Setup(
                x => x.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao { MensagemFormatada = "TESTE" });

            var reuniao = service.GerarDecisaoGenerica(codigoReuniao, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Decisao_Generica_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var reuniaoBD = ObterReuniaoDecisao();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            mensagemService.Setup(
                x => x.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao { MensagemFormatada = "TESTE" });


            var reuniao = service.GerarDecisaoGenerica(codigoReuniao, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gerar_Decisao_Generica_As_Decisoes_Devem_Estar_Com_A_Situacao_Pendente()
        {
            var reuniaoBD = ObterReuniaoDecisao();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            mensagemService.Setup(
                x => x.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao { MensagemFormatada = "TESTE" });


            var reuniao = service.GerarDecisaoGenerica(codigoReuniao, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x=>x.ItensVotacaoAtivos.Any(i=>i.Item.TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica && i.Decisoes.All(d=>d.SituacaoDecisaoValorID == ESituacaoDecisaoReuniao.PENDENTE))));
            Assert.True(reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(i => i.Item.TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica && i.Decisoes.All(d => d.SituacaoDecisaoValorID == ESituacaoDecisaoReuniao.PENDENTE))));
        }

        [Test]
        public void Ao_Gerar_Decisao_Generica_O_Numero_Da_Decisoes_Deve_Ser_Maior_Que_O_Ultimo_Numero_Informado()
        {
            var reuniaoBD = ObterReuniaoDecisao();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            mensagemService.Setup(
                x => x.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao { MensagemFormatada = "TESTE" });


            var reuniao = service.GerarDecisaoGenerica(codigoReuniao, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(i => i.Item.TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica && i.Decisoes.All(d => d.Numero > reuniao.UltimoNumeroDecisao))));
            Assert.True(reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(i => i.Item.TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica && i.Decisoes.All(d => d.Numero > reuniao.UltimoNumeroDecisao))));
        }

        [Test]
        public void Ao_Gerar_Decisao_Generica_As_Decisoes_Devem_Porssuir_O_Texto_Da_Decisao()
        {
            var reuniaoBD = ObterReuniaoDecisao();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            mensagemService.Setup(
                x => x.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao { MensagemFormatada = "TESTE" });


            var reuniao = service.GerarDecisaoGenerica(codigoReuniao, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(i => i.Item.TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica && i.Decisoes.All(d => d.Texto != null))));
            Assert.True(reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(i => i.Item.TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica && i.Decisoes.All(d => d.Texto != null))));
        }

        [Test]
        public void Ao_Gerar_Decisao_Generica_O_Usuario_Que_Deve_Assinar_A_Decisao_Deve_Ser_Quem_Presidiu_A_Votacao()
        {
            var reuniaoBD = ObterReuniaoDecisao();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            mensagemService.Setup(
                x => x.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao { MensagemFormatada = "TESTE" });


            var reuniao = service.GerarDecisaoGenerica(codigoReuniao, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(i => i.Item.TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica && i.Decisoes.All(d => d.ReuniaoVotacaoParticipanteAssinadorID == x.ParticipantesVotacao.First(p=>p.AcaoValorID == EAcaoParticipanteReuniao.Preside).ReuniaoVotacaoParticipanteID))));
            Assert.True(reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(i => i.Item.TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica && i.Decisoes.All(d => d.ReuniaoVotacaoParticipanteAssinadorID == x.ParticipantesVotacao.First(p => p.AcaoValorID == EAcaoParticipanteReuniao.Preside).ReuniaoVotacaoParticipanteID))));
        }

        

        [Test]
        public void Ao_Gerar_Decisao_Generica_O_Exercicio_Da_Decisao_Deve_Corresponder_Ao_Exercicio_Da_Reuniao()
        {
            var reuniaoBD = ObterReuniaoDecisao();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            mensagemService.Setup(
                x => x.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao { MensagemFormatada = "TESTE" });


            var reuniao = service.GerarDecisaoGenerica(codigoReuniao, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(i => i.Item.TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica && i.Decisoes.All(d => d.Exercicio == reuniao.Pauta.Agenda.Exercicio))));
            Assert.True(reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(i => i.Item.TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica && i.Decisoes.All(d => d.Exercicio == reuniao.Pauta.Agenda.Exercicio))));
        }


        [Test]
        public void Ao_Gerar_Decisao_Generica_O_Usuario_De_Cadastro_Da_Decisao_Deve_Corresponder_Ao_Logado()
        {
            var reuniaoBD = ObterReuniaoDecisao();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            mensagemService.Setup(
                x => x.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao { MensagemFormatada = "TESTE" });


            var reuniao = service.GerarDecisaoGenerica(codigoReuniao, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(i => i.Item.TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica && i.Decisoes.All(d => d.UsuarioCadastroID == usuarioLogado.UsuarioID))));
            Assert.True(reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(i => i.Item.TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica && i.Decisoes.All(d => d.UsuarioCadastroID == usuarioLogado.UsuarioID))));
        }

        [Test]
        public void Ao_Gerar_Decisao_Generica_O_Data_De_Cadastro_Da_Decisao_Deve_Corresponder_Hoje()
        {
            var reuniaoBD = ObterReuniaoDecisao();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            mensagemService.Setup(
                x => x.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao { MensagemFormatada = "TESTE" });


            var reuniao = service.GerarDecisaoGenerica(codigoReuniao, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(i => i.Item.TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica && i.Decisoes.All(d => d.DataCadastro.Date == Today))));
            Assert.True(reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Any(x => x.ItensVotacaoAtivos.Any(i => i.Item.TipoProcessoValorID == ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica && i.Decisoes.All(d => d.DataCadastro.Date == Today))));
        }
    }
}
