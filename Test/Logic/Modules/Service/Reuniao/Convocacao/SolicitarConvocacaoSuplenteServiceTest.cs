using Domain.Logic.ConstantTypes.Reuniao;

namespace Test.Logic.Modules.Service.Reuniao.Convocacao
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.GestaoPessoal.Colaborador;
    using Builders.Reuniao.Agenda;
    using Builders.Reuniao.Convocacao;
    using Builders.Reuniao.Pauta;
    using Builders.Reuniao.Votacao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.Reuniao.Convocacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ReuniaoConvocacaoServiceTest
    {
        [Test]
        public void Dado_Solicitar_Convocação_Do_Suplente_Em_Que_A_Convocação_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaSolicitarConvocacaoSuplente();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            convocacao = _service.SolicitarConvocacaoSuplente(convocacao.ReuniaoConvocacaoID, convocacao.ConvocadosAtivos.First().Id, _enderecoDaAplicacao, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Convocação_Do_Suplente_Em_Que_A_Convocação_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaSolicitarConvocacaoSuplente();
            convocacao.SituacaoValorID = ESituacaoReuniaoConvocacao.CANCELADA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.SolicitarConvocacaoSuplente(convocacao.ReuniaoConvocacaoID, convocacao.ConvocadosAtivos.First().Id, _enderecoDaAplicacao, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Convocação_Do_Suplente_Em_Que_A_Pauta_Possua_Reunião_Valida_Diferente_De_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.INICIADA)
                .ComReuniaoID(10)
                .Criar();
            var convocacao = ConvocacaoValidaParaSolicitarConvocacaoSuplente();
            convocacao.Pauta.ReuniaoValida = reuniao;
            convocacao.Pauta.ReuniaoValidaID = reuniao.ReuniaoID;
            convocacao.Pauta.Reunioes.Add(reuniao);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.SolicitarConvocacaoSuplente(convocacao.ReuniaoConvocacaoID, convocacao.ConvocadosAtivos.First().Id, _enderecoDaAplicacao, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Convocação_Do_Suplente_Em_Que_A_Pauta_Da_Convocação_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaSolicitarConvocacaoSuplente();
            convocacao.Pauta.SituacaoValorID = ESituacaoReuniaoPauta.CANCELADA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.SolicitarConvocacaoSuplente(convocacao.ReuniaoConvocacaoID, convocacao.ConvocadosAtivos.First().Id, _enderecoDaAplicacao, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Convocação_Do_Suplente_Em_Que_A_Finalidade_Da_Agenda_Da_Pauta_Da_Convocação_Não_Seja_De_Cãmara_Especializada_Ou_Plenária_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaSolicitarConvocacaoSuplente();
            convocacao.Pauta.Agenda.FinalidadeValorID = EFinalidadeReuniao.Comissão;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.SolicitarConvocacaoSuplente(convocacao.ReuniaoConvocacaoID, convocacao.ConvocadosAtivos.First().Id, _enderecoDaAplicacao, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Convocação_Do_Suplente_Em_Que_O_Convocado_Não_Exista_Na_Convocação_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaSolicitarConvocacaoSuplente();
            convocacao.Convocados.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.SolicitarConvocacaoSuplente(convocacao.ReuniaoConvocacaoID, Guid.NewGuid(), _enderecoDaAplicacao, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Convocação_Do_Suplente_Em_Que_O_Convocado_Efetivo_Já_Possua_Convocado_Suplente_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaSolicitarConvocacaoSuplente();
            var convocadoSuplente = ReuniaoConvocadoBuilder
                .CriarUmNovoConvocado()
                .ComId(Guid.NewGuid())
                .ComSituacao(ESituacaoReuniaoConvocado.ATIVO)
                .ComConvocadoEfetivo(convocacao.Convocados.First())
                .Criar();
            convocacao.Convocados.Add(convocadoSuplente);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.SolicitarConvocacaoSuplente(convocacao.ReuniaoConvocacaoID, convocacao.ConvocadosAtivos.First().Id, _enderecoDaAplicacao, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Convocação_Do_Suplente_Em_Que_O_Convocado_Não_Seja_Conselheiro_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaSolicitarConvocacaoSuplente();
            ((ProfissionalSistema)convocacao.Convocados.First().PessoaFisica).Conselheiros.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.SolicitarConvocacaoSuplente(convocacao.ReuniaoConvocacaoID, convocacao.ConvocadosAtivos.First().Id, _enderecoDaAplicacao, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Convocação_Do_Suplente_Em_Que_O_Convocado_Seja_Conselheiro_Sem_Suplente_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaSolicitarConvocacaoSuplente();
            ((ProfissionalSistema)convocacao.Convocados.First().PessoaFisica).Conselheiros.First().Suplentes.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.SolicitarConvocacaoSuplente(convocacao.ReuniaoConvocacaoID, convocacao.ConvocadosAtivos.First().Id, _enderecoDaAplicacao, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Convocação_Do_Suplente_Em_Que_O_Convocado_Seja_Conselheiro_Sem_Suplente_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaSolicitarConvocacaoSuplente();
            ((ProfissionalSistema)convocacao.Convocados.First().PessoaFisica).Conselheiros.First().Suplentes.First().SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.SolicitarConvocacaoSuplente(convocacao.ReuniaoConvocacaoID, convocacao.ConvocadosAtivos.First().Id, _enderecoDaAplicacao, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Convocação_Do_Suplente_Em_Que_Satisfaça_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacao = ConvocacaoValidaParaSolicitarConvocacaoSuplente();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.SolicitarConvocacaoSuplente(convocacao.ReuniaoConvocacaoID, convocacao.ConvocadosAtivos.First().Id, _enderecoDaAplicacao, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Convocação_Do_Suplente_Realizada_A_Convocação_Deve_Possuir_Convocado_Suplente()
        {
            var convocacao = ConvocacaoValidaParaSolicitarConvocacaoSuplente();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(convocacao);

            convocacao = _service.SolicitarConvocacaoSuplente(convocacao.ReuniaoConvocacaoID, convocacao.ConvocadosAtivos.First().Id, _enderecoDaAplicacao, _usuarioLogado);

            var convocadoEfetivo = convocacao.ConvocadosAtivos.First(c => c.Id == convocacao.ConvocadosAtivos.First().Id);
            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.True(convocacao.ConvocadosAtivos.Any(convocado => convocado.CargoID == (int)ECargo.CONSELHEIRO_SUPLENTE && convocado.ReuniaoConvocadoEfetivoID == convocadoEfetivo.ReuniaoConvocadoID));
            Assert.True(convocacao.ConvocadosAtivos.Any(convocado => convocado.CargoID == (int)ECargo.CONSELHEIRO_SUPLENTE && convocado.ReuniaoConvocadoEfetivoID == convocadoEfetivo.ReuniaoConvocadoID && convocado.Historicos.Any(h=>h.AcaoValorID == EAcaoReuniaoConvocado.Novo)));

        }

        private ReuniaoConvocacao ConvocacaoValidaParaSolicitarConvocacaoSuplente()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComEmail("email@gmail.com")
                .ComNome("Nome")
                .ComPessoaID(_usuarioLogado.PessoaID)
                .Criar();
            var cargo = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.CONSELHEIRO_SUPLENTE)
                .ComNome(ECargo.CONSELHEIRO_SUPLENTE.Descricao())
                .ComSituacao(ESituacaoCargo.ATIVO)
                .Criar();
            var enquadramento = ColaboradorEnquadramentoFuncionalBuilder
                .CriarUmNovaColaboradorEnquadramentoFuncional()
                .ComColaboradorEnquadramentoFuncionalID(1574269)
                .ComDataInicio(Today.AddMonths(-5))
                .ComCargo(cargo)
                .ComSituacao(ESituacaoColaboradorEnquadramentoFuncional.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var colaboradorSuplente = ColaboradorBuilder
                .CriarUmNovoColaborador()
                .ComColaboradorID(147)
                .ComSituacao(ESituacaoColaborador.ATIVO)
                .ComEnquadramentoFuncional(enquadramento)
                .Criar();
            var usuarioSuplente = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(123)
                .ComUsuarioGrupoAcessoPerfilConselheiro()
                .Criar();
            var lotacaoSuplente = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComCargoID((int)ECargo.CONSELHEIRO_SUPLENTE)
                .ComAreaID((int)EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA)
                .ComDataInicio(Today.AddYears(-1))
                .Criar();
            var pessoaFisicaSuplente = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .AdicionarColaborador(colaboradorSuplente)
                .AdicionarUsuario(usuarioSuplente)
                .AdicionarPessoaArea(lotacaoSuplente)
                .ComPessoa(pessoa)
                .Criar();
            colaboradorSuplente.PessoaFisica = pessoaFisicaSuplente;
            colaboradorSuplente.PessoaFisicaID = pessoaFisicaSuplente.PessoaID;
            var profissionalSuplente = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisicaSuplente)
                .ComPessoaID(153)
                .Criar();
            var suplente = ProfissionalSistemaConselheiroBuilder
                .CriarUmNovoConselheiro()
                .ComProfissionalSistemaConselheiroID(100)
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                .ComProfissional(profissionalSuplente)
                .Criar();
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
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComUsuario()
                .ComPessoa(pessoa)
                .Criar();
            var conselheiro = ProfissionalSistemaConselheiroBuilder
                .CriarUmNovoConselheiro()
                .ComProfissionalSistemaConselheiroID(200)
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                .AdicionarSuplente(suplente)
                .Criar();
            suplente.ConselheiroEfetivo = conselheiro;
            suplente.ProfissionalSistemaConselheiroEfetivoID = conselheiro.ProfissionalSistemaConselheiroID;
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisica)
                .AdicionarConselheiro(conselheiro)
                .Criar();
            conselheiro.Profissional = profissionalSistema;
            conselheiro.ProfissionalSistemaID = profissionalSistema.PessoaID;
            var convocadoConselheiro = ReuniaoConvocadoBuilder
                .CriarUmNovoConvocado()
                .ComPessoaFisica(profissionalSistema)
                .ComSituacao(ESituacaoReuniaoConvocado.ATIVO)
                .ComId(Guid.NewGuid())
                .ComSituacao(ESituacaoReuniaoConvocado.ATIVO)
                .Criar();
            var convocacao = ReuniaoConvocacaoBuilder
                .CriarUmaNovaConvocacao()
                .ComSituacao(ESituacaoReuniaoConvocacao.ATIVA)
                .ComTexto("Texto da Convocação")
                .ComPauta(pauta)
                .AdicionarConvocado(convocadoConselheiro)
                .Criar();
            convocadoConselheiro.Convocacao = convocacao;

            return convocacao;
        }
    }
}