namespace Test.Logic.Modules.Service.Reuniao.Votacao
{
    using Builders.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using global::Domain.Logic.Entities.Reuniao.Votacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    public partial class ReuniaoServiceTest
    {
        [Test]
        public void Dado_Encerrar_Votação_Do_Tipo_Por_Opção_A_Quantidade_De_Voto_De_Cada_Opção_Deve_Ser_O_Total_De_Participantes_Que_Votaram_Na_Mesma()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaEncerrarVotacaoPorOpcao());

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Votacoes.Last().OpcoesAtivas.All(o => o.QtdVoto == o.Participantes.Count));
        }

        [Test]
        public void Ao_Encerrar_Votação_Do_Tipo_Por_Opção_O_Campo_Usuario_De_Atualizacao_E_Data_Atualizacao_Das_Opcoes_Devem_Estar_Preenchidos()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaEncerrarVotacaoPorOpcao());

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Votacoes.Last().OpcoesAtivas.All(o => o.UsuarioAtualizacaoID == _usuarioLogado.UsuarioID && o.DataAtualizacao.Value.Date == DateTime.Today));
           
        }


        [Test]
        public void Dado_Encerrar_Votação_Do_Tipo_Por_Opção_Em_Que_Possua_A_Opção_Mais_Votada_O_Campo_Opção_Mais_Votada_Da_Votação_Deve_Estar_Preenchido_E_Dve_Corresponder_A_Opção_Ativa_Com_A_Maior_Quantidade_De_Voto()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaEncerrarVotacaoPorOpcao());

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniao.Votacoes.Last().OpcoesAtivas.First(o => o.ReuniaoVotacaoOpcaoID == 1).ReuniaoVotacaoOpcaoID, reuniao.Votacoes.Last().ReuniaoVotacaoOpcaoMaisVotadaID);
        }

        [Test]
        public void Dado_Encerrar_Votação_Do_Tipo_Por_Opção_Em_Que_Possua_A_Opção_Mais_Votada_O_Campo_Resultado_Votação_Da_Opção_Mais_Votada_Deve_Ser_Aprovado()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaEncerrarVotacaoPorOpcao());

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(EResultadoVotacao.Aprovado, reuniao.Votacoes.Last().OpcaoMaisVotada.ResultadoVotacaoValorID);
        }

        [Test]
        public void Dado_Encerrar_Votação_Do_Tipo_Por_Opção_Em_Que_Possua_A_Opção_Mais_Votada_O_Campo_Resultado_Votação_Da_Votação_Deve_Ser_Aprovado()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaEncerrarVotacaoPorOpcao());

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(EResultadoVotacao.Aprovado, reuniao.Votacoes.Last().ResultadoVotacaoValorID);
        }

        [Test]
        public void Ao_Encerrar_Votação_Do_Tipo_Por_Opção_Em_Que_Possua_A_Opção_Mais_Votada_O_Campo_Resultado_Final_Votação_Da_Votação_Deve_Ser_Aprovado()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaEncerrarVotacaoPorOpcao());

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(EResultadoVotacao.Aprovado, reuniao.Votacoes.Last().ResultadoVotacaoValorID);
            Assert.AreEqual(EResultadoVotacao.Aprovado, reuniao.Votacoes.Last().ResultadoFinalVotacaoValorID);
        }

        [Test]
        public void Dado_Encerrar_Votação_Do_Tipo_Por_Opção_Em_Que_Possua_A_Opção_Mais_Votada_O_Campo_Resultado_Votação_Das_Opções_Diferente_Da_Mais_Votada_Deve_Ser_Rejeitado()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaEncerrarVotacaoPorOpcao());

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Votacoes.Last().OpcoesAtivas.Where(o => o.ReuniaoVotacaoOpcaoID != reuniao.Votacoes.Last().ReuniaoVotacaoOpcaoMaisVotadaID).All(o => o.ResultadoVotacaoValorID == EResultadoVotacao.Rejeitado));
        }

        [Test]
        public void Dado_Encerrar_Votação_Do_Tipo_Por_Opção_Em_Que_Possua_Duas_Ou_Mais_Opções_Mais_Votadas_O_Campo_Opção_Mais_Votada_Da_Votação_Não_Deve_Estar_Preenchido()
        {
            var reuniao = ReuniaoValidaParaEncerrarVotacaoPorOpcao();
            var opcao1 = reuniao.Votacoes.Last().Opcoes.First(o => o.ReuniaoVotacaoOpcaoID == 1);
            var opcao2 = reuniao.Votacoes.Last().Opcoes.First(o => o.ReuniaoVotacaoOpcaoID == 2).Participantes = opcao1.Participantes;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(null, reuniao.Votacoes.Last().ReuniaoVotacaoOpcaoMaisVotadaID);
        }

        [Test]
        public void Dado_Encerrar_Votação_Do_Tipo_Por_Opção_Em_Que_Possua_Duas_Ou_Mais_Opções_Mais_Votadas_O_Campo_Resultado_Votação_Da_Votação_Deve_Ser_Empate()
        {
            var reuniao = ReuniaoValidaParaEncerrarVotacaoPorOpcao();
            var opcao1 = reuniao.Votacoes.Last().Opcoes.First(o => o.ReuniaoVotacaoOpcaoID == 1);
            var opcao2 = reuniao.Votacoes.Last().Opcoes.First(o => o.ReuniaoVotacaoOpcaoID == 2);
            opcao2.Participantes = opcao1.Participantes;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(EResultadoVotacao.Empate, reuniao.Votacoes.Last().ResultadoVotacaoValorID);
        }

        [Test]
        public void Ao_Encerrar_Votação_Do_Tipo_Por_Opção_Em_Que_Possua_Duas_Ou_Mais_Opções_Mais_Votadas_O_Campo_Resultado_Votação_Da_Votação_Deve_Ser_Empate_E_O_Resultado_Final_Deve_Ser_Nulo()
        {
            var reuniao = ReuniaoValidaParaEncerrarVotacaoPorOpcao();
            var opcao1 = reuniao.Votacoes.Last().Opcoes.First(o => o.ReuniaoVotacaoOpcaoID == 1);
            var opcao2 = reuniao.Votacoes.Last().Opcoes.First(o => o.ReuniaoVotacaoOpcaoID == 2);
            opcao2.Participantes = opcao1.Participantes;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(EResultadoVotacao.Empate, reuniao.Votacoes.Last().ResultadoVotacaoValorID);
            Assert.AreEqual(null, reuniao.Votacoes.Last().ResultadoFinalVotacaoValorID);
        }

        [Test]
        public void Dado_Encerrar_Votação_Do_Tipo_Por_Opção_Em_Que_Possua_Duas_Ou_Mais_Opções_Mais_Votadas_O_Campo_Resultado_Votação_Das_Opções_Empatadas_Deve_Ser_Empate()
        {
            var reuniao = ReuniaoValidaParaEncerrarVotacaoPorOpcao();
            var opcao1 = reuniao.Votacoes.Last().Opcoes.First(o => o.ReuniaoVotacaoOpcaoID == 1);
            var opcao2 = reuniao.Votacoes.Last().Opcoes.First(o => o.ReuniaoVotacaoOpcaoID == 2);
            opcao2.Participantes = opcao1.Participantes;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(EResultadoVotacao.Empate, opcao1.ResultadoVotacaoValorID);
            Assert.AreEqual(EResultadoVotacao.Empate, opcao2.ResultadoVotacaoValorID);
        }

        [Test]
        public void Dado_Encerrar_Votação_Do_Tipo_Por_Opção_Em_Que_Possua_Duas_Ou_Mais_Opções_Mais_Votadas_O_Campo_Resultado_Votação_Das_Opções_Diferentes_Das_Empatadas_Deve_Ser_Rejeitado()
        {
            var reuniao = ReuniaoValidaParaEncerrarVotacaoPorOpcao();
            var opcao1 = reuniao.Votacoes.Last().Opcoes.First(o => o.ReuniaoVotacaoOpcaoID == 1);
            var opcao2 = reuniao.Votacoes.Last().Opcoes.First(o => o.ReuniaoVotacaoOpcaoID == 2);
            opcao2.Participantes = opcao1.Participantes;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Votacoes.Last().OpcoesAtivas.Where(o => !new[] { opcao1.ReuniaoVotacaoOpcaoID, opcao2.ReuniaoVotacaoOpcaoID }.Contains(o.ReuniaoVotacaoOpcaoID)).All(o => o.ResultadoVotacaoValorID == EResultadoVotacao.Rejeitado));
        }

        private Reuniao ReuniaoValidaParaEncerrarVotacaoPorOpcao()
        {
            var reuniao = ReuniaoValidaParaEncerrarVotacao();
            reuniao.Votacoes.Last().TipoVotacaoValorID = ETipoVotacaoReuniao.Por_Opção;
            reuniao.Votacoes.Last().ParticipantesVotacao.ToList().ForEach(p => p.VotoValorID = null);
            reuniao.Votacoes.Last().ParticipantesVotacao.First(p => p.ReuniaoParticipanteID == 1).ReuniaoVotacaoOpcaoID = 1;
            reuniao.Votacoes.Last().ParticipantesVotacao.First(p => p.ReuniaoParticipanteID == 2).ReuniaoVotacaoOpcaoID = 1;
            reuniao.Votacoes.Last().ParticipantesVotacao.First(p => p.ReuniaoParticipanteID == 3).ReuniaoVotacaoOpcaoID = 2;
            reuniao.Votacoes.Last().ParticipantesVotacao.First(p => p.ReuniaoParticipanteID == 4).ReuniaoVotacaoOpcaoID = 3;
            var opcao1 = ReuniaoVotacaoOpcaoBuilder
                .CriarUmaNovaOpcao()
                .ComReuniaoVotacaoOpcaoID(1)
                .ComDescricao("Opção 1")
                .ComSituacao(ESituacaoReuniaoVotacaoOpcao.ATIVA)
                .AdicionarParticipante(reuniao.Votacoes.Last().ParticipantesVotacao.First(p => p.ReuniaoParticipanteID == 1))
                .AdicionarParticipante(reuniao.Votacoes.Last().ParticipantesVotacao.First(p => p.ReuniaoParticipanteID == 2))
                .Criar();
            var opcao2 = ReuniaoVotacaoOpcaoBuilder
                .CriarUmaNovaOpcao()
                .ComReuniaoVotacaoOpcaoID(2)
                .ComDescricao("Opção 2")
                .ComSituacao(ESituacaoReuniaoVotacaoOpcao.ATIVA)
                .AdicionarParticipante(reuniao.Votacoes.Last().ParticipantesVotacao.First(p => p.ReuniaoParticipanteID == 3))
                .Criar();
            var opcao3 = ReuniaoVotacaoOpcaoBuilder
                .CriarUmaNovaOpcao()
                .ComReuniaoVotacaoOpcaoID(3)
                .ComDescricao("Opção 3")
                .ComSituacao(ESituacaoReuniaoVotacaoOpcao.ATIVA)
                .AdicionarParticipante(reuniao.Votacoes.Last().ParticipantesVotacao.First(p => p.ReuniaoParticipanteID == 4))
                .Criar();
            reuniao.Votacoes.Last().Opcoes.Add(opcao1);
            reuniao.Votacoes.Last().Opcoes.Add(opcao2);
            reuniao.Votacoes.Last().Opcoes.Add(opcao3);

            return reuniao;
        }
    }
}