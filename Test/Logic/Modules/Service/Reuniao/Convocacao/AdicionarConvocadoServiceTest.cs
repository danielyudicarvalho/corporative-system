using Domain.Logic.ConstantTypes.Reuniao;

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
        public void Dado_Adicionar_Convocado_Em_Que_A_Convocação_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var convocadoTela = ConvocadoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var convocacao = _service.AdicionarConvocados(convocadoTela.ReuniaoConvocacaoID, convocadoTela, new List<int>(), null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Convocado_Em_Que_A_Convocação_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaAdicionarConvocado();
            convocacao.SituacaoValorID = ESituacaoReuniaoConvocacao.CANCELADA;
            var convocadoTela = ConvocadoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            convocacao = _service.AdicionarConvocados(convocadoTela.ReuniaoConvocacaoID, convocadoTela, new List<int>(), null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Convocado_Em_Que_A_Pauta_Possua_Reunião_Valida_Diferente_De_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.INICIADA)
                .ComReuniaoID(10)
                .Criar();
            var convocacao = ConvocacaoValidaParaAdicionarConvocado();
            convocacao.Pauta.ReuniaoValida = reuniao;
            convocacao.Pauta.ReuniaoValidaID = reuniao.ReuniaoID;
            convocacao.Pauta.Reunioes.Add(reuniao);
            var convocadoTela = ConvocadoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            convocacao = _service.AdicionarConvocados(convocadoTela.ReuniaoConvocacaoID, convocadoTela, new List<int>(), null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Convocado_Em_Que_Nenhum_Convocado_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAdicionarConvocado());
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.AdicionarConvocados(1, null, new List<int>(), null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Convocado_Em_Que_A_Convocação_Já_Possua_Convocado_Ativo_Com_O_Mesmo_Email_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaAdicionarConvocado();
            var convocadoTela = ConvocadoTela();
            var convocado = ReuniaoConvocadoBuilder
                .CriarUmNovoConvocado()
                .ComReuniaoConvocadoID(10)
                .ComEmail(convocadoTela.Email)
                .ComSituacao(ESituacaoReuniaoConvocado.ATIVO)
                .Criar();
            convocacao.Convocados.Add(convocado);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            convocacao = _service.AdicionarConvocados(convocadoTela.ReuniaoConvocacaoID, convocadoTela, new List<int>(), null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Convocado_Em_O_Convocado_Seja_Convidado_E_Não_Tenha_Seu_Nome_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var convocadoTela = ConvocadoTela();
            convocadoTela.Nome = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAdicionarConvocado());
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.AdicionarConvocados(convocadoTela.ReuniaoConvocacaoID, convocadoTela, new List<int>(), null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Convocado_Em_O_Convocado_Seja_Convidado_E_Não_Tenha_Seu_Email_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var convocadoTela = ConvocadoTela();
            convocadoTela.Email = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAdicionarConvocado());
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.AdicionarConvocados(convocadoTela.ReuniaoConvocacaoID, convocadoTela, new List<int>(), null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Convocado_Em_O_Convocado_Seja_Convidado_E_O_Email_Informado_Seja_Invalido_Deve_Retornar_Quebra_De_Regra()
        {
            var convocadoTela = ConvocadoTela();
            convocadoTela.Email = "email";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAdicionarConvocado());
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.AdicionarConvocados(convocadoTela.ReuniaoConvocacaoID, convocadoTela, new List<int>(), null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Convocado_Em_Que_O_Mesmo_Seja_Pessoa_Física_E_A_Mesma_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var convocadoTela = ConvocadoTela();
            convocadoTela.PessoaFisicaID = 10;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAdicionarConvocado());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.AdicionarConvocados(convocadoTela.ReuniaoConvocacaoID, convocadoTela, new List<int>(), null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Convocado_Na_Convocação_De_Comissão_Ou_Diretoria_Em_Que_O_Integrante_Informado_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaAdicionarConvocado();
            convocacao.Pauta.Agenda.FinalidadeValorID = EFinalidadeReuniao.Diretoria;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            convocacao = _service.AdicionarConvocados(convocacao.ReuniaoConvocacaoID, null, new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Convocado_Na_Convocação_De_Comissão_Ou_Diretoria_Em_Que_O_Integrante_Informado_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaAdicionarConvocado();
            convocacao.Pauta.Agenda.FinalidadeValorID = EFinalidadeReuniao.Diretoria;
            var integrante = Integrante();
            integrante.DataFinal = Today.AddDays(-1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(integrante);
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            convocacao = _service.AdicionarConvocados(convocacao.ReuniaoConvocacaoID, null, new List<int> { integrante.PessoaID }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Convocado_Na_Convocação_De_Câmara_Especializada_Ou_Sessão_Plenária_Em_Que_O_Conselheiro_Informado_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaAdicionarConvocado();
            convocacao.Pauta.Agenda.FinalidadeValorID = EFinalidadeReuniao.Câmara_especializada;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());

            convocacao = _service.AdicionarConvocados(convocacao.ReuniaoConvocacaoID, null, new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Convocado_Na_Convocação_De_Câmara_Especializada_Ou_Sessão_Plenária_Em_Que_O_Conselheiro_Informado_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaAdicionarConvocado();
            convocacao.Pauta.Agenda.FinalidadeValorID = EFinalidadeReuniao.Plenária;
            var conselheiro = Conselheiro();
            conselheiro.SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());

            convocacao = _service.AdicionarConvocados(convocacao.ReuniaoConvocacaoID, null, new List<int> { conselheiro.ProfissionalSistemaConselheiroID }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Convocado_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var convocadoTela = ConvocadoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAdicionarConvocado());
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.AdicionarConvocados(convocadoTela.ReuniaoConvocacaoID, convocadoTela, new List<int>(), null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Convocado_Realizado_A_Convocação_Deve_Possuir_Convocados_Ativos()
        {
            var convocadoTela = ConvocadoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAdicionarConvocado());
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.AdicionarConvocados(convocadoTela.ReuniaoConvocacaoID, convocadoTela, new List<int>(), null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacao.ConvocadosAtivos.Any());
        }

        [Test]
        public void Dado_Adicionar_Convocado_Realizado_A_Convocação_Deve_Possuir_Convocados_Ativos_Com_Histórico_Valido()
        {
            var convocadoTela = ConvocadoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAdicionarConvocado());
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.AdicionarConvocados(convocadoTela.ReuniaoConvocacaoID, convocadoTela, new List<int>(), null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacao.ConvocadosAtivos.Any(convocado => convocado.Historicos.Any(historico => historico.AcaoValorID == EAcaoReuniaoConvocado.Novo  && historico.Email == convocado.Email && historico.UsuarioID == convocado.UsuarioID)));
        }

        [Test]
        public void Dado_Adicionar_Convocado_Realizado_Os_Campos_De_Cadastro_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var convocadoTela = ConvocadoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAdicionarConvocado());
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.AdicionarConvocados(convocadoTela.ReuniaoConvocacaoID, convocadoTela, new List<int>(), null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoConvocado.ATIVO, convocacao.ConvocadosAtivos.Last().SituacaoValorID);
            Assert.AreEqual(Today, convocacao.ConvocadosAtivos.Last().DataCadastro.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, convocacao.ConvocadosAtivos.Last().UsuarioCadastroID);
        }

        [Test]
        public void Dado_Adicionar_Convocado_Realizado_A_Descrição_Deve_Ser_A_Informada_Pelo_Usuário()
        {
            var convocadoTela = ConvocadoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAdicionarConvocado());
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.AdicionarConvocados(convocadoTela.ReuniaoConvocacaoID, convocadoTela, new List<int>(), null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(convocadoTela.Descricao, convocacao.ConvocadosAtivos.Last().Descricao);
        }

        [Test]
        public void Dado_Adicionar_Convocado_Realizado_Em_Que_O_Convocado_Seja_Convidado_Os_Campos_Nome_E_Email_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var convocadoTela = ConvocadoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAdicionarConvocado());
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.AdicionarConvocados(convocadoTela.ReuniaoConvocacaoID, convocadoTela, new List<int>(), null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(convocadoTela.Nome, convocacao.ConvocadosAtivos.Last().Nome);
            Assert.AreEqual(convocadoTela.Email, convocacao.ConvocadosAtivos.Last().Email);
        }

        [Test]
        public void Dado_Adicionar_Convocado_Realizado_Em_Que_O_Convocado_Seja_Pessoa_Física_O_Nome_Do_Convocado_Deve_Ser_O_Nome_Da_Pessoa_Física()
        {
            var convocadoTela = ConvocadoTela();
            var pessoaFisica = PessoaFisicaConvidada();
            convocadoTela.PessoaFisicaID = pessoaFisica.PessoaID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAdicionarConvocado());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.AdicionarConvocados(convocadoTela.ReuniaoConvocacaoID, convocadoTela, new List<int>(), null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(pessoaFisica.Nome, convocacao.ConvocadosAtivos.First(c => c.PessoaFisicaID.HasValue).Nome);
        }

        [Test]
        public void Dado_Adicionar_Convocado_Realizado_Em_Que_O_Convocado_Seja_Pessoa_Física_O_Email_Do_Convocado_Deve_Ser_O_Email_Da_Pessoa()
        {
            var convocadoTela = ConvocadoTela();
            var pessoaFisica = PessoaFisicaConvidada();
            convocadoTela.PessoaFisicaID = pessoaFisica.PessoaID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAdicionarConvocado());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());

            var convocacao = _service.AdicionarConvocados(convocadoTela.ReuniaoConvocacaoID, convocadoTela, new List<int>(), null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(pessoaFisica.Email, convocacao.ConvocadosAtivos.First(c => c.PessoaFisicaID.HasValue).Email);
        }

        [Test]
        public void Dado_Adicionar_Convocado_Realizado_Em_Que_O_Convocado_Seja_Pessoa_Física_E_Possua_Usuário_Do_Sistema_O_Convocado_Deve_Possuir_Usuário_Preenchido()
        {
            var convocadoTela = ConvocadoTela();
            var pessoaFisica = PessoaFisicaConvidada();
            convocadoTela.PessoaFisicaID = pessoaFisica.PessoaID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConvocacaoValidaParaAdicionarConvocado());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());

            var convocacao = _service.AdicionarConvocados(convocadoTela.ReuniaoConvocacaoID, convocadoTela, new List<int>(), null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacao.ConvocadosAtivos.First(c => c.PessoaFisicaID.HasValue && c.Conselheiro == null).UsuarioID.HasValue);
        }

        [Test]
        public void Dado_Adicionar_Convocado_Realizado_Na_Convocação_De_Comissão_Ou_Diretoria_Em_Que_O_Convocado_Seja_Integrante_O_Nome_Do_Convocado_Deve_Ser_O_Nome_Do_Integrante()
        {
            var convocacao = ConvocacaoValidaParaAdicionarConvocado();
            convocacao.Pauta.Agenda.FinalidadeValorID = EFinalidadeReuniao.Diretoria;
            var integrante = Integrante();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(integrante);
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            convocacao = _service.AdicionarConvocados(convocacao.ReuniaoConvocacaoID, null, new List<int> { integrante.PessoaID }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(integrante.PessoaNome, convocacao.ConvocadosAtivos.First(c => c.Integrante != null).Nome);
        }

        [Test]
        public void Dado_Adicionar_Convocado_Realizado_Na_Convocação_De_Comissão_Ou_Diretoria_Em_Que_O_Convocado_Seja_Integrante_O_Email_Do_Convocado_Deve_Ser_O_Email_Do_Integrante()
        {
            var convocacao = ConvocacaoValidaParaAdicionarConvocado();
            convocacao.Pauta.Agenda.FinalidadeValorID = EFinalidadeReuniao.Diretoria;
            var integrante = Integrante();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(integrante);
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            convocacao = _service.AdicionarConvocados(convocacao.ReuniaoConvocacaoID, null, new List<int> { integrante.PessoaID }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(integrante.Pessoa.Email, convocacao.ConvocadosAtivos.First(c => c.Integrante != null).Email);
        }

        [Test]
        public void Dado_Adicionar_Convocado_Realizado_Na_Convocação_De_Comissão_Ou_Diretoria_Em_Que_O_Convocado_Seja_Integrante_O_Cargo_Do_Convocado_Deve_Ser_O_Cargo_Do_Integrante()
        {
            var convocacao = ConvocacaoValidaParaAdicionarConvocado();
            convocacao.Pauta.Agenda.FinalidadeValorID = EFinalidadeReuniao.Diretoria;
            var integrante = Integrante();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(integrante);
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            convocacao = _service.AdicionarConvocados(convocacao.ReuniaoConvocacaoID, null, new List<int> { integrante.PessoaID }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(integrante.Cargo.CargoID, convocacao.ConvocadosAtivos.First(c => c.Integrante != null).CargoID);
        }

        [Test]
        public void Dado_Adicionar_Convocado_Realizado_Na_Convocação_De_Câmara_Especializada_Ou_Sessão_Plenária_Realizada_Em_Que_O_Convocado_Seja_Conselheiro_O_Nome_Do_Convocado_Deve_Ser_O_Nome_Do_Conselheiro()
        {
            var convocacaoTela = ConvocacaoTela();
            var conselheiro = Conselheiro();
            var convocacao = ConvocacaoValidaParaAdicionarConvocado();
            convocacao.Pauta.Agenda.FinalidadeValorID = EFinalidadeReuniao.Plenária;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());

            convocacao = _service.AdicionarConvocados(convocacao.ReuniaoConvocacaoID, null, new List<int> { conselheiro.ProfissionalSistemaConselheiroID }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(conselheiro.Profissional.Nome, convocacao.ConvocadosAtivos.First(c => c.Conselheiro != null).Nome);
        }

        [Test]
        public void Dado_Adicionar_Convocado_Realizado_Na_Convocação_De_Câmara_Especializada_Ou_Sessão_Plenária_Realizada_Em_Que_O_Convocado_Seja_Conselheiro_O_Email_Do_Convocado_Deve_Ser_O_Email_Do_Conselheiro()
        {
            var convocacaoTela = ConvocacaoTela();
            var conselheiro = Conselheiro();
            var convocacao = ConvocacaoValidaParaAdicionarConvocado();
            convocacao.Pauta.Agenda.FinalidadeValorID = EFinalidadeReuniao.Plenária;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());

            convocacao = _service.AdicionarConvocados(convocacao.ReuniaoConvocacaoID, null, new List<int> { conselheiro.ProfissionalSistemaConselheiroID }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(conselheiro.Profissional.Email, convocacao.ConvocadosAtivos.First(c => c.Conselheiro != null).Email);
        }

        [Test]
        public void Dado_Adicionar_Convocado_Realizado_Na_Convocação_De_Câmara_Especializada_Ou_Sessão_Plenária_Realizada_Em_Que_O_Convocado_Seja_Conselheiro_O_Cargo_Do_Convocado_Deve_Ser_O_Cargo_Do_Conselheiro()
        {
            var convocacaoTela = ConvocacaoTela();
            var conselheiro = Conselheiro();
            var convocacao = ConvocacaoValidaParaAdicionarConvocado();
            convocacao.Pauta.Agenda.FinalidadeValorID = EFinalidadeReuniao.Plenária;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());

            convocacao = _service.AdicionarConvocados(convocacao.ReuniaoConvocacaoID, null, new List<int> { conselheiro.ProfissionalSistemaConselheiroID }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(conselheiro.Profissional.ColaboradoresAtivos.Last().EnquadramentoFuncional.Cargo, convocacao.ConvocadosAtivos.First(c => c.Conselheiro != null).Cargo);
        }

        private ReuniaoConvocado ConvocadoTela()
        {
            return ReuniaoConvocadoBuilder
                .CriarUmNovoConvocado()
                .ComNome("Nome")
                .ComEmail("email@gmail.com")
                .ComDescricao("Descrição")
                .Criar();
        }
        private ReuniaoConvocacao ConvocacaoValidaParaAdicionarConvocado()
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
                .ComSituacao(ESituacaoReuniaoPauta.ATIVA)
                .ComAgendaReuniao(agenda)
                .Criar();
            return ReuniaoConvocacaoBuilder
                .CriarUmaNovaConvocacao()
                .ComReuniaoConvocacaoID(10)
                .ComPauta(pauta)
                .ComSituacao(ESituacaoReuniaoConvocacao.ATIVA)
                .Criar();
        }
    }
}