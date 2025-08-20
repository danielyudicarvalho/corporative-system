namespace Test.Logic.Modules.Service.Reuniao.Votacao
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Cadastro.Estrutura;
    using Builders.Cadastro.PessoaFisica;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Reuniao.Pauta;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    public partial class ReuniaoServiceTest
    {
        [Test]
        public void Dado_Iniciar_Reunião_De_Diretoria_Em_Que_Não_Seja_Possível_Obter_A_Diretoria_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoDiretoria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>()));
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_De_Diretoria_Em_Que_A_Diretoria_Não_Possua_Estrutura_Básica_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var area = AreaDiretoria();
            area.EstruturasBasicas.ToList().ForEach(estruturaBasica => estruturaBasica.SituacaoValorID = ESituacaoEstruturaBasica.CANCELADA);
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoDiretoria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(area);
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_De_Diretoria_Em_Que_A_Estrutura_Básica_Ativa_Da_Diretoria_Esteja_Com_Calendário_Não_Vigente_Deve_Retornar_Quebra_De_Regra()
        {
            var area = AreaDiretoria();
            area.EstruturasBasicasAtivas.ToList().ForEach(estruraBasica => estruraBasica.Calendario.DataInicio = Today.AddDays(1));
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoDiretoria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(area);
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_De_Diretoria_Em_Que_Não_Exista_Pessoa_Área_Ativa_Na_Estrutura_Básica_Ativa_Da_Diretoria_Deve_Retornar_Quebra_De_Regra()
        {
            var area = AreaDiretoria();
            area.EstruturasBasicasAtivas.ToList().ForEach(estruturaBasica => estruturaBasica.Integrantes.ToList().ForEach(pessoaArea => pessoaArea.PessoaArea.DataFinal = Today));
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoDiretoria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(area);
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_De_Diretoria_Em_Que_Não_Exista_Pessoa_Área_Com_Cargo_Que_Pertença_A_Estrutura_Básica_Na_Estrutura_Básica_Ativa_Da_Diretoria_Deve_Retornar_Quebra_De_Regra()
        {
            var area = AreaDiretoria();
            area.EstruturasBasicasAtivas.ToList().ForEach(estruturaBasica => estruturaBasica.Integrantes.ToList().ForEach(pessoaArea => pessoaArea.PessoaArea.Cargo.PertenceEstruturaBasica = false));
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoDiretoria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(area);
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_De_Diretoria_Em_Que_Não_Exista_Pessoa_Área_Com_Cargo_Do_Tipo_Beneficiário_Como_Conselheiro_Ou_Presidente_Na_Estrutura_Básica_Ativa_Da_Diretoria_Deve_Retornar_Quebra_De_Regra()
        {
            var area = AreaDiretoria();
            area.EstruturasBasicasAtivas.ToList().ForEach(estruturaBasica => estruturaBasica.Integrantes.ToList().ForEach(pessoaArea => pessoaArea.PessoaArea.Cargo.TipoBeneficiarioDiariaValorID = ETipoBeneficiario.Inspetor));
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoDiretoria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(area);
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_De_Diretoria_Em_Que_Não_Seja_Possível_Obter_O_Presidente_Ou_Vice_Presidente_Em_Exercício_Deve_Retornar_Quebra_De_Regra()
        {
            var area = AreaDiretoria();
            area.EstruturasBasicasAtivas.ToList().ForEach(estruturaBasica => estruturaBasica.Integrantes.ToList().ForEach(pessoaArea => pessoaArea.PessoaArea.DataFinal = Today));
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoDiretoria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(area);
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_De_Diretoria_Que_Satisfaça_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoDiretoria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(AreaDiretoria());
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_De_Diretoria_Realizada_Em_Que_A_Pauta_Possua_Conselheiro_Convocado_A_Reunião_Deve_Possuir_Participante_Com_Convocado()
        {
            var pauta = PautaValidaParaIniciarReuniaoDiretoria();
            var area = AreaDiretoria();
            pauta.ConvocacaoValida.ConvocadosAtivos.First().PessoaFisica = area.EstruturasBasicasAtivas.LastOrDefault(estrutura => estrutura.Calendario.EstaVigente()).PessoasAreasAtivas.First().Pessoa;
            pauta.ConvocacaoValida.ConvocadosAtivos.First().PessoaFisicaID = pauta.ConvocacaoValida.ConvocadosAtivos.First().PessoaFisica.PessoaID;
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pauta);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(area);
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(pauta.ReuniaoPautaID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.ParticipantesAtivos.Any(p => p.Convocado != null));
        }

        [Test]
        public void Dado_Iniciar_Reunião_De_Diretoria_Realizada_O_Total_De_Participantes_Deve_Ser_O_Presidente_Mais_O_Total_De_PessoasAreasAtivas_Da_Estrura_Básica_Ativa_Da_Diretoria_Com_Cargo_Que_Pertença_A_Estrura_Báscia_E_Que_O_Tipo_Do_Beneficiário_Seja_Presidente_Ou_Conselheiro()
        {
            var area = AreaDiretoria();
            var total = 1 + area.EstruturasBasicasAtivas.LastOrDefault(estrutura => estrutura.Calendario.EstaVigente()).PessoasAreasAtivas.Count(x => x.Cargo.PertenceEstruturaBasica && new[] { ETipoBeneficiario.Conselheiro, ETipoBeneficiario.Presidente }.Contains(x.Cargo.TipoBeneficiarioDiariaValorID));
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoDiretoria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(area);
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(total, reuniao.ParticipantesAtivos.Count());
            Assert.True(area.EstruturasBasicasAtivas.LastOrDefault(estrutura => estrutura.Calendario.EstaVigente()).PessoasAreasAtivasParaParticiparDaReuniao.All(pessoaArea => reuniao.ParticipantesAtivos.Any(participante => participante.PessoaArea == pessoaArea)));
        }

        [Test]
        public void Dado_Iniciar_Reunião_De_Diretoria_Realizada_Todos_Os_Participantes_Devem_Ser_Efetivos()
        {
            var area = AreaDiretoria();
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoDiretoria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(area);
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.ParticipantesAtivos.All(p => p.EhEfetivo));
        }

        [Test]
        public void Dado_Iniciar_Reunião_De_Diretoria_Realizada_A_Quantidade_De_Quórum_Deve_Ser_O_Total_De_Participantes_Ativos_Que_Não_Presida_A_Reunião_Dividido_Por_2_Mais_1()
        {
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoDiretoria());
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(AreaDiretoria());
            _profissionalSistemaRepository.Setup(_ => _.ObterPresidenteOuVicePresidenteEmExercicio()).Returns(Presidente());

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniao.ParticipantesAtivos.Count(p => p.AcaoValorID != EAcaoParticipanteReuniao.Preside) / 2 + 1, reuniao.QuantidadeQuorum);
        }

        private ReuniaoPauta PautaValidaParaIniciarReuniaoDiretoria()
        {
            var pauta = PautaValidaParaIniciarReuniao(EFinalidadeReuniao.Diretoria, EArea.DIRETORIA);
            pauta.Agenda.FinalidadeValorID = EFinalidadeReuniao.Diretoria;
            return pauta;
        }
        private Area AreaDiretoria()
        {
            var cargo = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComNome(ECargo.CONSELHEIRO.Descricao())
                .ComTipoBeneficiarioDiaria(ETipoBeneficiario.Conselheiro)
                .PertenceEstruturaBasica()
                .Criar();
            var pessoaFisica1 = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComUsuario()
                .Criar();
            var pessoaArea1 = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComCargo(cargo)
                .ComDataInicio(Today.AddDays(-10))
                .ComPessoa(pessoaFisica1)
                .Criar();
            var pessoaFisica2 = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComUsuario()
                .Criar();
            var cargoSuplente = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.CONSELHEIRO_SUPLENTE)
                .ComNome(ECargo.CONSELHEIRO_SUPLENTE.Descricao())
                .ComTipoBeneficiarioDiaria(ETipoBeneficiario.Conselheiro)
                .PertenceEstruturaBasica()
                .Criar();
            var pessoaArea2 = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComCargo(cargoSuplente)
                .ComDataInicio(Today.AddDays(-10))
                .ComPessoa(pessoaFisica2)
                .Criar();
            var pessoaFisica3 = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComUsuario()
                .Criar();
            var cargoFuncionario = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.ANALISTA_TÉCNICO)
                .ComNome(ECargo.ANALISTA_TÉCNICO.Descricao())
                .PertenceEstruturaBasica()
                .ComTipoBeneficiarioDiaria(ETipoBeneficiario.Empregado)
                .Criar();
            var pessoaArea3 = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComCargo(cargoFuncionario)
                .ComDataInicio(Today.AddDays(-10))
                .ComPessoa(pessoaFisica3)
                .Criar();
            var calendario = CalendarioBuilder
                .CriarUmNovoCalendario()
                .ComCalendarioID(100)
                .ComDataInicio(Today.AddDays(-10))
                .ComDataFim(Today.AddDays(100))
                .Criar();
            var estruturaBasica = EstruturaBasicaBuilder
                .CriarUmaNovaEstruturaBasica()
                .ComEstruturaBasicaID(10)
                .ComSituacaoValorID(ESituacaoEstruturaBasica.ATIVO)
                .ComCalendario(calendario)
                .AdicionarPessoa(EstruturaBasicaPessoaBuilder.CriarUmNovoIntegrante()
                    .ComSituacaoValorID(ESituacaoEstruturaBasicaPessoa.ATIVO)
                    .ComPessoaArea(pessoaArea1)
                    .Criar())
                .AdicionarPessoa(EstruturaBasicaPessoaBuilder.CriarUmNovoIntegrante()
                    .ComSituacaoValorID(ESituacaoEstruturaBasicaPessoa.ATIVO)
                    .ComPessoaArea(pessoaArea2)
                    .Criar())
                .AdicionarPessoa(EstruturaBasicaPessoaBuilder.CriarUmNovoIntegrante()
                    .ComSituacaoValorID(ESituacaoEstruturaBasicaPessoa.ATIVO)
                    .ComPessoaArea(pessoaArea3)
                    .Criar())
                .Criar();
            return AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.DIRETORIA)
                .ComDescricao(EArea.DIRETORIA.Descricao())
                .AdicionarEstruturaBasica(estruturaBasica)
                .Criar();
        }
    }
}