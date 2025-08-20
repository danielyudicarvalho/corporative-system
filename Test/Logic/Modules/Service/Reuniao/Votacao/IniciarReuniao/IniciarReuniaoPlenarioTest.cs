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
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.Reuniao.Pauta;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using static System.DateTime;

    public partial class ReuniaoServiceTest
    {
        [Test]
        public void Dado_Iniciar_Reunião_Sessão_Plenária_Em_Que_Não_Seja_Possível_Obter_O_Plenário_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoSessaoPlenaria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>()));
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_Sessão_Plenária_Em_Que_O_Plenário_Não_Possua_Pessoas_Área_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var area = AreaPlenario();
            area.PessoasAreas.ToList().ForEach(pessoaArea => pessoaArea.DataFinal = Today);
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoSessaoPlenaria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(area);
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_Sessão_Plenária_Em_Que_O_Plenário_Não_Possua_Pessoas_Área_Conselheiro_Com_Situação_Válida_Deve_Retornar_Quebra_De_Regra()
        {
            var area = AreaPlenario();
            area.PessoasAreas.ToList().ForEach(pessoaArea => ((ProfissionalSistema)pessoaArea.Pessoa).Conselheiros.ToList().ForEach(conselheiro => conselheiro.SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.CANCELADO));
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoSessaoPlenaria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(area);
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_Sessão_Plenária_Em_Que_O_Plenário_Possua_Somente_Pessoas_Área_Conselheiro_Não_Vigentes_Deve_Retornar_Quebra_De_Regra()
        {
            var area = AreaPlenario();
            area.PessoasAreas.ToList().ForEach(pessoaArea => ((ProfissionalSistema)pessoaArea.Pessoa).Conselheiros.ToList().ForEach(conselheiro => conselheiro.CalendarioRenovacaoTerco.DataInicioMandato = Today.AddDays(1)));
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoSessaoPlenaria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(area);
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_Sessão_Plenária_Em_Que_Não_Seja_Possível_Obter_O_Presidente_Ou_Vice_Presidente_Em_Exercício_Deve_Retornar_Quebra_De_Regra()
        {
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoSessaoPlenaria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(AreaPlenario());
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_Sessão_Plenária_Que_Satisfaça_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoSessaoPlenaria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(AreaPlenario());
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_Sessão_Plenária_Realizada_Em_Que_A_Pauta_Possua_Conselheiro_Convocado_A_Reunião_Deve_Possuir_Participante_Com_Convocado()
        {
            var area = AreaPlenario();
            var pauta = PautaValidaParaIniciarReuniaoSessaoPlenaria();
            pauta.ConvocacaoValida.ConvocadosAtivos.First().PessoaFisica = area.PessoasAreasAtivas.First().Pessoa;
            pauta.ConvocacaoValida.ConvocadosAtivos.First().PessoaFisicaID = pauta.ConvocacaoValida.ConvocadosAtivos.First().PessoaFisica.PessoaID;
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pauta);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(AreaPlenario());
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(pauta.ReuniaoPautaID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.ParticipantesAtivos.Any(p => p.Convocado != null));
        }

        [Test]
        public void Dado_Iniciar_Reunião_Sessão_Plenária_Realizada_Os_Participantes_Que_Não_Possuem_O_Campo_ReuniaoParticipanteEfetivoID_Preenchido_Devem_Estar_Como_Efetivos()
        {
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoSessaoPlenaria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(AreaPlenario());
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Participantes.Where(p => !p.ReuniaoParticipanteEfetivoID.HasValue).All(p => p.EhEfetivo));
        }

        [Test]
        public void Dado_Iniciar_Reunião_Sessão_Plenária_Realizada_Os_Participantes_Que_Possuem_O_Campo_ReuniaoParticipanteEfetivoID_Preenchido_Não_Devem_Estar_Como_Efetivos()
        {
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoSessaoPlenaria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(AreaPlenario());
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Participantes.Where(p => p.ReuniaoParticipanteEfetivoID.HasValue).All(p => !p.EhEfetivo));
        }

        [Test]
        public void Dado_Iniciar_Reunião_Sessão_Plenária_Realizada_O_Total_De_Participantes_Deve_Ser_O_Presidente_Mais_O_Total_De_Conselheiros_Ativos_Mais_O_Total_De_Suplentes_Ativos_Dos_Conselehrios_Licenciados()
        {
            var area = AreaPlenario();
            var totalConselheirosAtivos = area.PessoasAreasAtivas.Count(pessoaArea => pessoaArea.Pessoa is ProfissionalSistema profissional && profissional.Conselheiros.Any(c => ESituacaoProfissionalSistemaConselheiro.ATIVO == c.SituacaoValorID));
            var totalConselheirosSuplentes = area.PessoasAreasAtivas.Count(pessoaArea => pessoaArea.Pessoa is ProfissionalSistema profissional && profissional.Conselheiros.Any(c => ESituacaoProfissionalSistemaConselheiro.LICENCIADO == c.SituacaoValorID && c.SuplentesAtivos.Any()));
            var total = 1 + totalConselheirosAtivos + totalConselheirosSuplentes;

            var suplentes = new List<ProfissionalSistemaConselheiro>();

            foreach (var item in area.PessoasAreas)
            {
                if(item.Pessoa  is ProfissionalSistema p && p.Conselheiros.Any(x=>x.SituacaoValorID == ESituacaoProfissionalSistemaConselheiro.LICENCIADO))                    
                {
                    suplentes.Add(p.Conselheiros.First().SuplentesAtivos.First());                   
                }
            }
            conselheiroRepository.Setup(c => c.ObterSuplentesDosLicenciados(It.IsAny<int>())).Returns(suplentes.AsQueryable());

            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoSessaoPlenaria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(AreaPlenario());
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(total, reuniao.ParticipantesAtivos.Count());
        }

        [Test]
        public void Dado_Iniciar_Reunião_Sessão_Plenária_Realizada_A_Quantidade_De_Quórum_Deve_Ser_O_Total_De_Participantes_Ativos_Efetivos_Que_Não_Presida_A_Reunião_Dividido_Por_2_Mais_1()
        {
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoSessaoPlenaria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(AreaPlenario());
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniao.ParticipantesAtivos.Count(p => p.EhEfetivo && p.AcaoValorID != EAcaoParticipanteReuniao.Preside) / 2 + 1, reuniao.QuantidadeQuorum);
        }

        private ReuniaoPauta PautaValidaParaIniciarReuniaoSessaoPlenaria()
        {
            var pauta = PautaValidaParaIniciarReuniao(EFinalidadeReuniao.Plenária,EArea.PLENÁRIO);
            
            return pauta;
        }
        private Area AreaPlenario()
        {
            var calendario = CalendarioRenovacaoTercoBuilder
                .CriarUmNovoCalendario()
                .ComCalendarioRenovacaoTercoID(100)
                .ComDataInicioMandato(Today.AddDays(-10))
                .ComDataFimMandato(Today.AddDays(100))
                .Criar();
            var pessoaFisicaConselheiro = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .AdicionarPessoaArea(PessoaAreaBuilder
                    .CriarUmaNovaPessoaArea()
                    .ComAreaID(EArea.PLENÁRIO.ToInt32())
                    .ComPessoaAreaID(61)
                    .ComCargoID(ECargo.CONSELHEIRO.ToInt16())
                    .ComDataInicio(calendario.DataInicio)
                    .Criar())
                .ComUsuario()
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
            profissionalConselheiro.Conselheiros.Add(conselheiro);
            var pessoaAreaProfissionalConselheiro = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(profissionalConselheiro)
                .Criar();
            var pessoaFisicaConselheiroSuplente = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                 .AdicionarPessoaArea(PessoaAreaBuilder
                    .CriarUmaNovaPessoaArea()
                    .ComAreaID(EArea.PLENÁRIO.ToInt32())
                    .ComPessoaAreaID(62)
                    .ComCargoID(ECargo.CONSELHEIRO_SUPLENTE.ToInt16())
                    .ComDataInicio(calendario.DataInicio)
                    .Criar())
                .ComUsuario()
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
                    .ComAreaID(EArea.PLENÁRIO.ToInt32())
                    .ComPessoaAreaID(63)
                    .ComCargoID(ECargo.CONSELHEIRO.ToInt16())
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
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                .ComProfissional(profissionalConselheiroComSuplente)
                .AdicionarSuplente(conselheiroSuplente)
                .ComCalendarioRenovacaoTerco(calendario)
                .Criar();
            profissionalConselheiroComSuplente.Conselheiros.Add(conselheiroComSuplente);
            var pessoaAreaProfissionalConselheiroComSuplente = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(profissionalConselheiroComSuplente)
                .Criar();
            var pessoaFisicaConselheiroLicenciadoSuplente = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                 .AdicionarPessoaArea(PessoaAreaBuilder
                    .CriarUmaNovaPessoaArea()
                    .ComAreaID(EArea.PLENÁRIO.ToInt32())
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
                    .ComAreaID(EArea.PLENÁRIO.ToInt32())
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
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.LICENCIADO)
                .ComProfissional(profissionalConselheiroLicenciadoComSuplente)
                .AdicionarSuplente(conselheiroLicenciadoSuplente)
                .ComCalendarioRenovacaoTerco(calendario)
                .Criar();
            profissionalConselheiroLicenciadoComSuplente.Conselheiros.Add(conselheiroLicenciadoComSuplente);
            var pessoaAreaProfissionalConselheiroLicenciado = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(profissionalConselheiroLicenciadoComSuplente)
                .Criar();
            return AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(EArea.PLENÁRIO.ToInt32())    
                .AdicionarPessoaArea(pessoaAreaProfissionalConselheiro)
                .AdicionarPessoaArea(pessoaAreaProfissionalConselheiroComSuplente)
                .AdicionarPessoaArea(pessoaAreaProfissionalConselheiroLicenciado)
                .Criar();
        }       

        private ProfissionalSistema Presidente()
        {
            var cargo = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.PRESIDENTE)
                .ComNome(ECargo.PRESIDENTE.Descricao())
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComCargo(cargo)
                .ComDataInicio(Today.AddDays(-5))
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComUsuario()
                .AdicionarPessoaArea(pessoaArea)
                .Criar();
            pessoaArea.Pessoa = pessoaFisica;
            pessoaArea.PessoaID = pessoaFisica.PessoaID;

            return ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(500)
                .AdicionarPessoaFisica(pessoaFisica)
                .Criar();
        }
    }
}