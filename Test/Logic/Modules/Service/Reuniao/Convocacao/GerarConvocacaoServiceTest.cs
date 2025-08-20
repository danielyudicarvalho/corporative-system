namespace Test.Logic.Modules.Service.Reuniao.Convocacao
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Reuniao.Agenda;
    using Builders.Reuniao.Convocacao;
    using Builders.Reuniao.Pauta;
    using Builders.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Cadastro.PF;
    using global::Domain.Logic.Entities.Reuniao.Convocacao;
    using global::Domain.Logic.Entities.Reuniao.Pauta;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ReuniaoConvocacaoServiceTest
    {
        [Test]
        public void Dado_Gerar_Convocação_Em_Que_A_Pauta_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoTela();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Convocação_Em_Que_A_Pauta_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaGerarConvocacao();
            pauta.SituacaoValorID = ESituacaoReuniaoPauta.CANCELADA;
            var convocacaoTela = ConvocacaoTela();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Convocação_Em_Que_A_Pauta_Possua_Reunião_Valida_Diferente_De_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.INICIADA)
                .ComReuniaoID(10)
                .Criar();
            var pauta = PautaValidaParaGerarConvocacao();
            pauta.ReuniaoValida = reuniao;
            pauta.ReuniaoValidaID = reuniao.ReuniaoID;
            var convocacaoTela = ConvocacaoTela();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Convocação_Em_Que_A_Pauta_Já_Possua_Convocação_Ativa_Gerada_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaGerarConvocacao();
            var convocacaoGerada = ReuniaoConvocacaoBuilder
                .CriarUmaNovaConvocacao()
                .ComReuniaoConvocacaoID(10)
                .ComSituacao(ESituacaoReuniaoConvocacao.ATIVA)
                .Criar();
            pauta.Convocacoes.Add(convocacaoGerada);
            var convocacaoTela = ConvocacaoTela();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Convocação_Em_Que_O_Texto_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoTela();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, null, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Convocação_Em_Que_O_Número_Da_Mensagem_Eletrônica_No_Texto_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoTela();
            convocacaoTela.Texto += $" {ReuniaoConvocacao.TextoNumeroMensagemEletronica}";
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Convocação_Em_O_Convocado_Seja_Convidado_E_Não_Tenha_Seu_Nome_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoTela();
            convocacaoTela.Convocados.Where(c => !c.PessoaFisicaID.HasValue).ToList().ForEach(convocado => convocado.Nome = null);
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Convocação_Em_O_Convocado_Seja_Convidado_E_Não_Tenha_Seu_Email_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoTela();
            convocacaoTela.Convocados.Where(c => !c.PessoaFisicaID.HasValue).ToList().ForEach(convocado => convocado.Email = null);
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Convocação_Em_O_Convocado_Seja_Convidado_E_O_Email_Informado_Seja_Invalido_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoTela();
            convocacaoTela.Convocados.Where(c => !c.PessoaFisicaID.HasValue).ToList().ForEach(convocado => convocado.Email = "email");
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Convocação_Em_Que_O_Convocado_Seja_Pessoa_Física_E_A_Mesma_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoTela();
            convocacaoTela.Convocados.ToList().ForEach(convocado => convocado.PessoaFisicaID = 10);
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Convocação_Realizada_A_Pauta_Deve_Possuir_Convocação_Valida()
        {
            var convocacaoTela = ConvocacaoTela();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, convocacao.Pauta.ConvocacaoValida);
        }

        [Test]
        public void Dado_Gerar_Convocação_Realizada_A_Convocação_Deve_Possuir_Convocados_Ativos()
        {
            var convocacaoTela = ConvocacaoTela();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacao.ConvocadosAtivos.Any());
        }

        [Test]
        public void Dado_Gerar_Convocação_Realizada_A_Convocação_Deve_Possuir_Convocados_Ativos_Com_Histórico_Valido()
        {
            var convocacaoTela = ConvocacaoTela();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacao.ConvocadosAtivos.Any(convocado => convocado.Historicos.Any(historico => historico.Email == convocado.Email && historico.UsuarioID == convocado.UsuarioID)));
        }

        [Test]
        public void Dado_Gerar_Convocação_Realizada_A_Convocação_Deve_Possuir_O_Total_De_Convocados_Ativos_Informado_Pelo_Usuário()
        {
            var convocacaoTela = ConvocacaoTela();
            var totalConvocados = convocacaoTela.Convocados.Count + 1;
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(totalConvocados, convocacao.ConvocadosAtivos.Count());
        }

        [Test]
        public void Dado_Gerar_Convocação_Realizada_A_Descrição_Do_Convocado_Deve_Corresponder_A_Informada_Pelo_Usuário()
        {
            var convocacaoTela = ConvocacaoTela();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacaoTela.Convocados.All(c => convocacao.ConvocadosAtivos.Any(convocado => convocado.Descricao == c.Descricao)));
        }

        [Test]
        public void Dado_Gerar_Convocação_Realizada_Em_Que_Possua_Convocados_Que_Não_Sejam_Cadastrados_No_Sistema_Os_Campos_Nome_E_Email_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var convocacaoTela = ConvocacaoTela();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(convocacaoTela.Convocados.First(c => !c.PessoaFisicaID.HasValue).Nome, convocacao.ConvocadosAtivos.First(c => !c.PessoaFisicaID.HasValue).Nome);
            Assert.AreEqual(convocacaoTela.Convocados.First(c => !c.PessoaFisicaID.HasValue).Email, convocacao.ConvocadosAtivos.First(c => !c.PessoaFisicaID.HasValue).Email);
        }

        [Test]
        public void Dado_Gerar_Convocação_Realizada_Em_Que_O_Convocado_Seja_Pessoa_Física_O_Nome_Do_Convocado_Deve_Ser_O_Nome_Da_Pessoa()
        {
            var convocacaoTela = ConvocacaoTela();
            var pessoaFisica = PessoaFisicaConvidada();
            convocacaoTela.Convocados.ToList().ForEach(convocado => convocado.PessoaFisicaID = 10);
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(pessoaFisica.Nome, convocacao.ConvocadosAtivos.First(c => c.PessoaFisicaID.HasValue && c.Conselheiro == null).Nome);
        }

        [Test]
        public void Dado_Gerar_Convocação_Realizada_Em_Que_O_Convocado_Seja_Pessoa_Física_O_Email_Do_Convocado_Deve_Ser_O_Email_Da_Pessoa()
        {
            var convocacaoTela = ConvocacaoTela();
            convocacaoTela.Convocados.ToList().ForEach(convocado => convocado.PessoaFisicaID = 10);
            var pessoaFisica = PessoaFisicaConvidada();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(pessoaFisica.Email, convocacao.ConvocadosAtivos.First(c => c.PessoaFisicaID.HasValue && c.Conselheiro == null).Email);
        }

        [Test]
        public void Dado_Gerar_Convocação_Realizada_Em_Que_O_Convocado_Seja_Pessoa_Física_E_Possua_Usuário_Do_Sistema_O_Convocado_Deve_Possuir_Usuário_Preenchido()
        {
            var convocacaoTela = ConvocacaoTela();
            convocacaoTela.Convocados.ToList().ForEach(convocado => convocado.PessoaFisicaID = 10);
            var pessoaFisica = PessoaFisicaConvidada();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacao.ConvocadosAtivos.First(c => c.PessoaFisicaID.HasValue && c.Conselheiro == null).UsuarioID.HasValue);
        }

        [Test]
        public void Dado_Gerar_Convocação_Realizada_Os_Campos_De_Cadastro_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var convocacaoTela = ConvocacaoTela();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoConvocacao.ATIVA, convocacao.SituacaoValorID);
            Assert.AreEqual(Today, convocacao.DataCadastro.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, convocacao.UsuarioCadastroID);
        }

        [Test]
        public void Dado_Gerar_Convocação_Realizada_Os_Campos_De_Cadastro_Dos_Convocados_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var convocacaoTela = ConvocacaoTela();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacao.ConvocadosAtivos.All(c => c.SituacaoValorID == ESituacaoReuniaoConvocado.ATIVO && c.DataCadastro.Date == Today && c.UsuarioCadastroID == _usuarioLogado.UsuarioID));
        }

        private ReuniaoConvocacao ConvocacaoTela()
        {
            var convocadoConvidado = ReuniaoConvocadoBuilder
                .CriarUmNovoConvocado()
                .ComNome("Nome")
                .ComEmail("email@gmail.com")
                .ComDescricao("Descrição")
                .Criar();

            return ReuniaoConvocacaoBuilder
                .CriarUmaNovaConvocacao()
                .ComReuniaoConvocacaoID(10)
                .ComTexto("Texto")
                .AdicionarConvocado(convocadoConvidado)
                .Criar();
        }
        private ReuniaoPauta PautaValidaParaGerarConvocacao()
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
            return ReuniaoPautaBuilder
                .CriarUmaNovaPauta()
                .ComReuniaoPautaID(10)
                .ComSituacao(ESituacaoReuniaoPauta.ATIVA)
                .ComAgendaReuniao(agenda)
                .Criar();
        }
        private PessoaFisica PessoaFisicaConvidada()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComNome("Nome Pessoa")
                .ComEmail("email_pessoa@gmail.com")
                .ComPessoaID(10)
                .Criar();
            return PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .ComUsuario()
                .Criar();
        }
    }
}