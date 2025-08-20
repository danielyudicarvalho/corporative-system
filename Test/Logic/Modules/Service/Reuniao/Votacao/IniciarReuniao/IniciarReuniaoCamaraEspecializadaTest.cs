namespace Test.Logic.Modules.Service.Reuniao.Votacao
{
    using Builders.Administracao;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.RenovacaoTerco;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using global::Domain.Logic.Entities.Reuniao.Pauta;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    public partial class ReuniaoServiceTest
    {
        [Test]
        public void Dado_Iniciar_Reunião_De_Câmara_Especializada_Em_Que_A_Câmara_Não_Possua_Conselheiro_Com_Situação_Válida_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaIniciarReuniaoCamaraEspecializada();
            pauta.Agenda.Area.Conselheiros.ToList().ForEach(conselheiro => conselheiro.SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.CANCELADO);
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pauta);

            var reuniao = _service.IniciarReuniao(pauta.ReuniaoPautaID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_De_Câmara_Especializada_Em_Que_A_Câmara_Possua_Somente_Conselheiros_Não_Vigentes_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaIniciarReuniaoCamaraEspecializada();
            pauta.Agenda.Area.Conselheiros.ToList().ForEach(conselheiro => conselheiro.CalendarioRenovacaoTerco.DataInicioMandato = Today.AddDays(1));
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pauta);

            var reuniao = _service.IniciarReuniao(pauta.ReuniaoPautaID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_De_Câmara_Especializada_Que_Satisfaça_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoCamaraEspecializada());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_De_Câmara_Especializada_Realizada_Em_Que_A_Pauta_Possua_Conselheiro_Convocado_A_Reunião_Deve_Possuir_Participante_Com_Convocado()
        {
            var pauta = PautaValidaParaIniciarReuniaoCamaraEspecializada();
            pauta.ConvocacaoValida.ConvocadosAtivos.First().PessoaFisica = pauta.Agenda.Area.Conselheiros.First(c => c.SituacaoValorID == ESituacaoProfissionalSistemaConselheiro.ATIVO).Profissional;
            pauta.ConvocacaoValida.ConvocadosAtivos.First().PessoaFisicaID = pauta.ConvocacaoValida.ConvocadosAtivos.First().PessoaFisica.PessoaID;
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pauta);

            var reuniao = _service.IniciarReuniao(pauta.ReuniaoPautaID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.ParticipantesAtivos.Any(p => p.Convocado != null));
        }

        [Test]
        public void Dado_Iniciar_Reunião_De_Câmara_Especializada_Realizada_Os_Participantes_Que_Não_Possuem_O_Campo_ReuniaoParticipanteEfetivoID_Preenchido_Devem_Estar_Como_Efetivos()
        {
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoCamaraEspecializada());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Participantes.Where(p => !p.ReuniaoParticipanteEfetivoID.HasValue).All(p => p.EhEfetivo));
        }

        [Test]
        public void Dado_Iniciar_Reunião_De_Câmara_Especializada_Realizada_Os_Participantes_Que_Possuem_O_Campo_ReuniaoParticipanteEfetivoID_Preenchido_Não_Devem_Estar_Como_Efetivos()
        {
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoCamaraEspecializada());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Participantes.Where(p => p.ReuniaoParticipanteEfetivoID.HasValue).All(p => !p.EhEfetivo));
        }

        [Test]
        public void Dado_Iniciar_Reunião_De_Câmara_Especializada_Realizada_O_Total_De_Participantes_Deve_Ser_O_Total_De_Conselheiros_Ativos_Mais_O_Total_De_Suplentes_Ativos_Dos_Conselehrios_Licenciados()
        {
            var pauta = PautaValidaParaIniciarReuniaoCamaraEspecializada();
            var totalConselheirosAtivos = pauta.Agenda.Area.Conselheiros.Count(c => ESituacaoProfissionalSistemaConselheiro.ATIVO == c.SituacaoValorID && !c.ProfissionalSistemaConselheiroEfetivoID.HasValue);
            var totalConselheirosSuplentes = pauta.Agenda.Area.Conselheiros.Count(c => ESituacaoProfissionalSistemaConselheiro.LICENCIADO == c.SituacaoValorID && c.SuplentesAtivos.Any());
            var total = totalConselheirosAtivos + totalConselheirosSuplentes;
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pauta);

            var reuniao = _service.IniciarReuniao(pauta.ReuniaoPautaID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(total, reuniao.ParticipantesAtivos.Count());
        }

        [Test]
        public void Dado_Iniciar_Reunião_De_Câmara_Especializada_Realizada_A_Quantidade_De_Quórum_Deve_Ser_O_Total_De_Participantes_Ativos_Efetivos_Que_Não_Presida_A_Reunião_Dividido_Por_2_Mais_1()
        {
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoCamaraEspecializada());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniao.ParticipantesAtivos.Count(p => p.EhEfetivo && p.AcaoValorID != EAcaoParticipanteReuniao.Preside) / 2 + 1, reuniao.QuantidadeQuorum);
        }

        private ReuniaoPauta PautaValidaParaIniciarReuniaoCamaraEspecializada()
        {
            var pauta = PautaValidaParaIniciarReuniao(EFinalidadeReuniao.Câmara_especializada,EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA);
            
            var calendario = CalendarioRenovacaoTercoBuilder
                .CriarUmNovoCalendario()
                .ComCalendarioRenovacaoTercoID(100)
                .ComDataInicioMandato(Today.AddDays(-10))
                .ComDataFimMandato(Today.AddDays(100))
                .Criar();
            var pessoaFisicaConselheiro = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComUsuario()
                .AdicionarPessoaArea(PessoaAreaBuilder
                    .CriarUmaNovaPessoaArea()
                    .ComArea(pauta.Agenda.Area)
                    .ComPessoaAreaID(61)
                    .ComCargoID(ECargo.CONSELHEIRO.ToInt16())
                    .ComDataInicio(calendario.DataInicio)
                    .Criar())
                .Criar();
            var profissionalConselheiro = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisicaConselheiro)
                .ComPessoaID(100)
                .Criar();
            var conselheiro = ProfissionalSistemaConselheiroBuilder
                .CriarUmNovoConselheiro()
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                .ComProfissional(profissionalConselheiro)
                .ComCalendarioRenovacaoTerco(calendario)
                .Criar();
            var pessoaFisicaConselheiroSuplente = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComUsuario()
                .AdicionarPessoaArea(PessoaAreaBuilder
                    .CriarUmaNovaPessoaArea()
                    .ComArea(pauta.Agenda.Area)
                    .ComPessoaAreaID(62)
                    .ComCargoID(ECargo.CONSELHEIRO_SUPLENTE.ToInt16())
                    .ComDataInicio(calendario.DataInicio)
                    .Criar())
                .Criar();
            var profissionalConselheiroSuplente = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisicaConselheiroSuplente)
                .ComPessoaID(300)
                .Criar();
            var conselheiroSuplente = ProfissionalSistemaConselheiroBuilder
                .CriarUmNovoConselheiro()
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                .ComProfissional(profissionalConselheiroSuplente)
                .ComCalendarioRenovacaoTerco(calendario)
                .Criar();
            var pessoaFisicaConselheiroComSuplente = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .AdicionarPessoaArea(PessoaAreaBuilder
                    .CriarUmaNovaPessoaArea()
                    .ComArea(pauta.Agenda.Area)
                    .ComPessoaAreaID(63)
                    .ComCargoID(ECargo.CONSELHEIRO_SUPLENTE.ToInt16())
                    .ComDataInicio(calendario.DataInicio)
                    .Criar())
                .ComUsuario()
                .Criar();
            var profissionalConselheiroComSuplente = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisicaConselheiroComSuplente)
                .ComPessoaID(200)
                .Criar();
            var conselheiroComSuplente = ProfissionalSistemaConselheiroBuilder
                .CriarUmNovoConselheiro()
                .ComProfissionalSistemaConselheiroID(200)
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.LICENCIADO)
                .ComProfissional(profissionalConselheiroComSuplente)
                .AdicionarSuplente(conselheiroSuplente)
                .ComCalendarioRenovacaoTerco(calendario)
                .Criar();


            conselheiroSuplente.ConselheiroEfetivo = conselheiroComSuplente;
            conselheiroSuplente.ProfissionalSistemaConselheiroEfetivoID = conselheiroComSuplente.ProfissionalSistemaConselheiroID;


            var pessoaFisicaConselheiroLicenciadoSuplente = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .AdicionarPessoaArea(PessoaAreaBuilder
                    .CriarUmaNovaPessoaArea()
                    .ComArea(pauta.Agenda.Area)
                    .ComPessoaAreaID(64)
                    .ComCargoID(ECargo.CONSELHEIRO_SUPLENTE.ToInt16())
                    .ComDataInicio(calendario.DataInicio)
                    .Criar())
                .ComUsuario()
                .Criar();
            var profissionalConselheiroLicenciadoSuplente = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisicaConselheiroLicenciadoSuplente)
                .ComPessoaID(400)
                .Criar();
            var conselheiroLicenciadoSuplente = ProfissionalSistemaConselheiroBuilder
                .CriarUmNovoConselheiro()
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                .ComProfissional(profissionalConselheiroLicenciadoSuplente)
                .ComCalendarioRenovacaoTerco(calendario)
                .Criar();
            var pessoaFisicaConselheiroLicenciadoComSuplente = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .AdicionarPessoaArea(PessoaAreaBuilder
                    .CriarUmaNovaPessoaArea()
                    .ComArea(pauta.Agenda.Area)
                    .ComPessoaAreaID(65)
                    .ComCargoID(ECargo.CONSELHEIRO.ToInt16())
                    .ComDataInicio(calendario.DataInicio)
                    .Criar())
                .ComUsuario()
                .Criar();
            var profissionalConselheiroLicenciadoComSuplente = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisicaConselheiroLicenciadoComSuplente)
                .ComPessoaID(500)
                .Criar();
            var conselheiroLicenciadoComSuplente = ProfissionalSistemaConselheiroBuilder
                .CriarUmNovoConselheiro()
                .ComProfissionalSistemaConselheiroID(500)
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.LICENCIADO)
                .ComProfissional(profissionalConselheiroLicenciadoComSuplente)
                .AdicionarSuplente(conselheiroLicenciadoSuplente)
                .ComCalendarioRenovacaoTerco(calendario)
                .Criar();

            conselheiroLicenciadoSuplente.ConselheiroEfetivo = conselheiroLicenciadoComSuplente;
            conselheiroLicenciadoSuplente.ProfissionalSistemaConselheiroEfetivoID = conselheiroLicenciadoComSuplente.ProfissionalSistemaConselheiroID;

            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA)
                .ComDescricao(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.Descricao())
                .AdicionarConselheiro(conselheiro)
                .AdicionarConselheiro(conselheiroComSuplente)
                .AdicionarConselheiro(conselheiroSuplente)
                .AdicionarConselheiro(conselheiroLicenciadoComSuplente)
                .AdicionarConselheiro(conselheiroLicenciadoSuplente)
                .Criar();
            pauta.Agenda.Area = area;

            return pauta;
        }
    }
}