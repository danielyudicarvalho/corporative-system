namespace Test.Logic.Modules.Service.Reuniao.Convocacao
{
    using Builders.Reuniao.Agenda;
    using Builders.Reuniao.Convocacao;
    using Builders.Reuniao.Pauta;
    using Builders.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Reuniao.Convocacao;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ReuniaoConvocacaoServiceTest
    {
        [Test]
        public void Dado_Alterar_Convocação_Em_Que_A_Convocação_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Convocação_Em_Que_A_Pauta_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaAlterar();
            convocacao.Pauta.SituacaoValorID = ESituacaoReuniaoPauta.CANCELADA;
            var convocacaoTela = ConvocacaoAlteracaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Convocação_Em_Que_A_Pauta_Possua_Reunião_Valida_Diferente_De_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.INICIADA)
                .ComReuniaoID(10)
                .Criar();
            var convocacao = ConvocacaoValidaParaAlterar();
            convocacao.Pauta.ReuniaoValida = reuniao;
            convocacao.Pauta.ReuniaoValidaID = reuniao.ReuniaoID;
            convocacao.Pauta.Reunioes.Add(reuniao);
            var convocacaoTela = ConvocacaoAlteracaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Convocação_Em_Que_O_Texto_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, null, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Convocação_Em_Que_O_Número_Da_Mensagem_Eletrônica_No_Texto_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            convocacaoTela.Texto += $" {ReuniaoConvocacao.TextoNumeroMensagemEletronica}";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Convocação_Em_Que_Nenhum_Convocado_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, new List<ReuniaoConvocado>(), new List<int>(), null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Convocação_Em_O_Convocado_Seja_Convidado_E_Não_Tenha_Seu_Nome_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            convocacaoTela.Convocados.Where(c => !c.PessoaFisicaID.HasValue).ToList().ForEach(convocado => convocado.Nome = null);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Convocação_Em_O_Convocado_Seja_Convidado_E_Não_Tenha_Seu_Email_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            convocacaoTela.Convocados.Where(c => !c.PessoaFisicaID.HasValue).ToList().ForEach(convocado => convocado.Email = null);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Convocação_Em_O_Convocado_Seja_Convidado_E_O_Email_Informado_Seja_Invalido_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            convocacaoTela.Convocados.Where(c => !c.PessoaFisicaID.HasValue).ToList().ForEach(convocado => convocado.Email = "email");
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Convocação_Em_O_Convocado_Seja_Conselheiro_E_O_Mesmo_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Convocação_Em_O_Convocado_Seja_Conselheiro_E_O_Mesmo_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            var conselheiro = Conselheiro();
            conselheiro.SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Convocação_Em_Que_O_Convocado_Seja_Pessoa_Física_E_A_Mesma_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            convocacaoTela.Convocados.ToList().ForEach(convocado => convocado.PessoaFisicaID = 10);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Convocação_Em_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Convocação_Realizada_A_Pauta_Deve_Possuir_Convocação_Valida()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, convocacao.Pauta.ConvocacaoValida);
        }

        [Test]
        public void Dado_Alterar_Convocação_Realizada_A_Convocação_Valida_Da_Pauta_Deve_Possuir_Convocação_Substituída()
        {
            var convocacao = ConvocacaoValidaParaAlterar();
            var convocacaoTela = ConvocacaoAlteracaoTela();
            var reuniaoConvocacaoID = convocacao.ReuniaoConvocacaoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, convocacao.Pauta.ConvocacaoValida.ConvocacaoSubstituida);
            Assert.AreEqual(reuniaoConvocacaoID, convocacao.Pauta.ConvocacaoValida.ReuniaoConvocacaoSubstituidaID);
        }

        [Test]
        public void Dado_Alterar_Convocação_Realizada_A_Pauta_Deve_Possuir_Convocação_Substituída()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacao.Pauta.Convocacoes.Any(c => c.SituacaoValorID == ESituacaoReuniaoConvocacao.SUBSTITUÍDA));
        }

        [Test]
        public void Dado_Alterar_Convocação_Realizada_A_Convocação_Deve_Possuir_Convocados_Ativos()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacao.ConvocadosAtivos.Any());
        }

        [Test]
        public void Dado_Alterar_Convocação_Realizada_A_Convocação_Deve_Possuir_Convocados_Ativos_Com_Histórico_Valido()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacao.ConvocadosAtivos.Any(convocado => convocado.Historicos.Any(historico => historico.Email == convocado.Email && historico.UsuarioID == convocado.UsuarioID)));
        }

        [Test]
        public void Dado_Alterar_Convocação_Realizada_A_Convocação_Deve_Possuir_O_Total_De_Convocados_Ativos_Informado_Pelo_Usuário()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            var totalConvocados = convocacaoTela.Convocados.Count + 1;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(totalConvocados, convocacao.ConvocadosAtivos.Count());
        }

        [Test]
        public void Dado_Alterar_Convocação_Realizada_A_Descrição_Do_Convocado_Deve_Corresponder_A_Informada_Pelo_Usuário()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacaoTela.Convocados.All(c => convocacao.ConvocadosAtivos.Any(convocado => convocado.Descricao == c.Descricao)));
        }

        [Test]
        public void Dado_Alterar_Convocação_Realizada_Em_Que_Possua_Convocados_Que_Não_Sejam_Cadastrados_No_Sistema_Os_Campos_Nome_E_Email_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(convocacaoTela.Convocados.First(c => !c.PessoaFisicaID.HasValue).Nome, convocacao.ConvocadosAtivos.First(c => !c.PessoaFisicaID.HasValue).Nome);
            Assert.AreEqual(convocacaoTela.Convocados.First(c => !c.PessoaFisicaID.HasValue).Email, convocacao.ConvocadosAtivos.First(c => !c.PessoaFisicaID.HasValue).Email);
        }

        [Test]
        public void Dado_Alterar_Convocação_Realizada_Em_Que_O_Convocado_Seja_Conselheiro_O_Nome_Do_Convocado_Deve_Ser_O_Nome_Do_Conselheiro()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            var conselheiro = Conselheiro();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(conselheiro.Profissional.Nome, convocacao.ConvocadosAtivos.First(c => c.Conselheiro != null).Nome);
        }

        [Test]
        public void Dado_Alterar_Convocação_Realizada_Em_Que_O_Convocado_Seja_Conselheiro_O_Email_Do_Convocado_Deve_Ser_O_Email_Do_Conselheiro()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            var conselheiro = Conselheiro();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(conselheiro.Profissional.Email, convocacao.ConvocadosAtivos.First(c => c.Conselheiro != null).Email);
        }

        [Test]
        public void Dado_Alterar_Convocação_Realizada_Em_Que_O_Convocado_Seja_Conselheiro_O_Cargo_Do_Convocado_Deve_Ser_O_Cargo_Do_Conselheiro()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            var conselheiro = Conselheiro();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(conselheiro.Profissional.ColaboradoresAtivos.Last().EnquadramentoFuncional.Cargo, convocacao.ConvocadosAtivos.First(c => c.Conselheiro != null).Cargo);
        }

        [Test]
        public void Dado_Alterar_Convocação_Realizada_Em_Que_O_Convocado_Seja_Pessoa_Física_O_Nome_Do_Convocado_Deve_Ser_O_Nome_Da_Pessoa()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            var pessoaFisica = PessoaFisicaConvidada();
            convocacaoTela.Convocados.ToList().ForEach(convocado => convocado.PessoaFisicaID = 10);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(pessoaFisica.Nome, convocacao.ConvocadosAtivos.First(c => c.PessoaFisicaID.HasValue && c.Conselheiro == null).Nome);
        }

        [Test]
        public void Dado_Alterar_Convocação_Realizada_Em_Que_O_Convocado_Seja_Pessoa_Física_O_Email_Do_Convocado_Deve_Ser_O_Email_Da_Pessoa()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            convocacaoTela.Convocados.ToList().ForEach(convocado => convocado.PessoaFisicaID = 10);
            var pessoaFisica = PessoaFisicaConvidada();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(pessoaFisica.Email, convocacao.ConvocadosAtivos.First(c => c.PessoaFisicaID.HasValue && c.Conselheiro == null).Email);
        }

        [Test]
        public void Dado_Alterar_Convocação_Realizada_Em_Que_O_Convocado_Seja_Pessoa_Física_E_Possua_Usuário_Do_Sistema_O_Convocado_Deve_Possuir_Usuário_Preenchido()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            convocacaoTela.Convocados.ToList().ForEach(convocado => convocado.PessoaFisicaID = 10);
            var pessoaFisica = PessoaFisicaConvidada();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacao.ConvocadosAtivos.First(c => c.PessoaFisicaID.HasValue && c.Conselheiro == null).UsuarioID.HasValue);
        }

        [Test]
        public void Dado_Alterar_Convocação_Realizada_Os_Campos_De_Cadastro_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoConvocacao.ATIVA, convocacao.SituacaoValorID);
            Assert.AreEqual(Today, convocacao.DataCadastro.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, convocacao.UsuarioCadastroID);
        }

        [Test]
        public void Dado_Alterar_Convocação_Realizada_Os_Campos_De_Cadastro_Dos_Convocados_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var convocacaoTela = ConvocacaoAlteracaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAlterar());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Alterar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacao.ConvocadosAtivos.All(c => c.SituacaoValorID == ESituacaoReuniaoConvocado.ATIVO && c.DataCadastro.Date == Today && c.UsuarioCadastroID == _usuarioLogado.UsuarioID));
        }

        private ReuniaoConvocacao ConvocacaoAlteracaoTela()
        {
            var convocadoConvidado = ReuniaoConvocadoBuilder
                .CriarUmNovoConvocado()
                .ComNome("Nome Convidado")
                .ComEmail("email_convidado@gmail.com")
                .ComDescricao("Descrição Convidado")
                .Criar();

            return ReuniaoConvocacaoBuilder
                .CriarUmaNovaConvocacao()
                .ComReuniaoConvocacaoID(10)
                .ComTexto("Texto")
                .AdicionarConvocado(convocadoConvidado)
                .Criar();
        }
        private ReuniaoConvocacao ConvocacaoValidaParaAlterar()
        {
            var agenda = AgendaReuniaoBuilder
                .CriarUmaNovaAgendaReuniao()
                .ComSituacaoValorID(ESituacaoAgendaReuniao.ATIVO)
                .ComAgendaReuniaoID(5)
                .ComFinalidadeValorID(EFinalidadeReuniao.Câmara_especializada)
                .ComAreaID((int)EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA)
                .ComTipoReuniaoValorID(ETipoReuniao.Ordinária)
                .ComDataHoraInicio(Today.AddDays(1))
                .ComDataHoraPrevisaoFim(Today.AddDays(2))
                .Criar();
            var pauta = ReuniaoPautaBuilder
                .CriarUmaNovaPauta()
                .ComReuniaoPautaID(10)
                .ComSituacao(ESituacaoReuniaoPauta.ATIVA)
                .ComAgendaReuniao(agenda)
                .Criar();
            var convocacao = ReuniaoConvocacaoBuilder
                .CriarUmaNovaConvocacao()
                .ComPauta(pauta)
                .ComReuniaoConvocacaoID(100)
                .ComSituacao(ESituacaoReuniaoConvocacao.ATIVA)
                .Criar();

            pauta.Convocacoes.Add(convocacao);
            pauta.ConvocacaoValida = convocacao;
            return convocacao;
        }
    }
}