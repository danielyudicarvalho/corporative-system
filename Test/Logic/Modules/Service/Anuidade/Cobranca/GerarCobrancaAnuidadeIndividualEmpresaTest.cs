namespace Test.Logic.Modules.Service.Anuidade.Cobranca
{
    using Builders.Anuidade.Cobranca;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Anuidade.Cobranca;
    using global::Domain.Logic.Entities.Poco.Processo.Administrativo;
    using Test.Logic.Builders.Administracao;
    using Test.Logic.Builders.Autenticacao.Usuario;
    using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Test.Logic.Builders.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GerarCobrancaAnuidadeIndividualTest : BaseAnuidadeCobrancaTest
    {
        const string _cnpjEmpresa = "15825183000151";


        public GerarCobrancaAnuidadeIndividualTest()
        {
            _repository.SetupSequence(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(AnuidadeCobrancaValida())
                .Returns(AnuidadeCobrancaValida())
                .Returns(AnuidadeCobrancaValida())
                .Returns(AnuidadeCobrancaValida())
                .Returns(AnuidadeCobrancaValida())
                .Returns(AnuidadeCobrancaValida())
                .Returns(AnuidadeCobrancaValida())
                .Returns(AnuidadeCobrancaValida())
                .Returns(AnuidadeCobrancaValida())
                .Returns(AnuidadeCobrancaValida())
                .Returns(AnuidadeCobrancaValida())
                .Returns(AnuidadeCobrancaValida())
                .Returns(AnuidadeCobrancaValida());

            _tramitarProcessoAdmService
                .Setup(x => x.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo().Criar());
        }


        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Empresa_Em_Que_O_Usuário_Logado_Não_Pertença_A_Área_De_Registro_E_Cadastro_Deve_Retornar_Quebra_De_Regra()
        {
            var _usuarioLogado = new UsuarioLogado { CPF = "31061756211", Email = "teste@teste.com.br", Nome = "Teste", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 33, PessoaID = 36 };
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>())).Returns(EmpresaSistemaValidaParaGerarCobrancaDeAnuidade());

            var empresaSistema = _service.GerarCobrancaIndividualEmpresa(_cnpjEmpresa, _usuarioLogado);

            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Empresa_Em_Que_O_CNPJ_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>())).Returns(EmpresaSistemaValidaParaGerarCobrancaDeAnuidade());

            var empresaSistema = _service.GerarCobrancaIndividualEmpresa(null, _usuarioLogado);

            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Empresa_Em_Que_O_CNPJ_Informado_Não_Seja_Valido_Deve_Retornar_Quebra_De_Regra()
        {
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>())).Returns(EmpresaSistemaValidaParaGerarCobrancaDeAnuidade());

            var empresaSistema = _service.GerarCobrancaIndividualEmpresa("99999999999999", _usuarioLogado);

            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Empresa_Em_Que_A_Empresa_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>()));

            var empresaSistema = _service.GerarCobrancaIndividualEmpresa(_cnpjEmpresa, _usuarioLogado);

            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Empresa_Em_Que_A_Empresa_Seja_Visto_De_Licitação_Deve_Retornar_Quebra_De_Regra()
        {
            var empresaSistema = EmpresaSistemaValidaParaGerarCobrancaDeAnuidade();
            empresaSistema.TipoEmpresaSistemaValorID = ETipoEmpresaSistema.VISTO_LICITAÇÃO;
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>())).Returns(empresaSistema);

            empresaSistema = _service.GerarCobrancaIndividualEmpresa(_cnpjEmpresa, _usuarioLogado);

            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Empresa_Em_Que_A_Empresa_Seja_Visto_De_Obra_Serviço_Deve_Retornar_Quebra_De_Regra()
        {
            var empresaSistema = EmpresaSistemaValidaParaGerarCobrancaDeAnuidade();
            empresaSistema.TipoEmpresaSistemaValorID = ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO;
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>())).Returns(empresaSistema);

            empresaSistema = _service.GerarCobrancaIndividualEmpresa(_cnpjEmpresa, _usuarioLogado);

            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Empresa_Em_Que_A_Empresa_Não_Esteja_Ativa_Deve_Gerar()
        {
            var empresaSistema = EmpresaSistemaValidaParaGerarCobrancaDeAnuidade();
            empresaSistema.SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.INATIVA;
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>())).Returns(empresaSistema);

            empresaSistema = _service.GerarCobrancaIndividualEmpresa(_cnpjEmpresa, _usuarioLogado);

            Assert.True(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Empresa_Em_Que_A_Empresa_Possua_Somente_Anuidade_Quitada_Deve_Retornar_Quebra_De_Regra()
        {
            var empresaSistema = EmpresaSistemaValidaParaGerarCobrancaDeAnuidade();
            empresaSistema.AnuidadesEmpresa.ToList().ForEach(anuidade => anuidade.TotalParcelasPagas = anuidade.TotalParcelas);
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>())).Returns(empresaSistema);

            empresaSistema = _service.GerarCobrancaIndividualEmpresa(_cnpjEmpresa, _usuarioLogado);

            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Empresa_Em_Que_A_Empresa_Possua_Somente_Anuidade_Não_Atrasada_Deve_Retornar_Quebra_De_Regra()
        {
            var empresaSistema = EmpresaSistemaValidaParaGerarCobrancaDeAnuidade();
            empresaSistema.AnuidadesEmpresa.ToList().ForEach(anuidade => anuidade.Parcelas.ToList().ForEach(parcela => parcela.DataVencimento = Today.AddDays(1)));
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>())).Returns(empresaSistema);

            empresaSistema = _service.GerarCobrancaIndividualEmpresa(_cnpjEmpresa, _usuarioLogado);

            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Empresa_Em_Que_A_Empresa_Possua_Somente_Anuidade_Que_Já_Estão_Sendo_Cobradas_Deve_Retornar_Quebra_De_Regra()
        {
            var empresaSistema = EmpresaSistemaValidaParaGerarCobrancaDeAnuidade();
            empresaSistema.AnuidadesEmpresa.ToList().ForEach(anuidade =>
            {
                var anuidadeCobrancaExercicio = AnuidadeCobrancaExercicioBuilder
                    .CriarUmaNovaAnuidadeCobrancaExercicio()
                    .ComExercicio(anuidade.Ano)
                    .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                    .Criar();
                var anudiadeCobranca = AnuidadeCobrancaBuilder
                    .CriarUmaNovaAnuidadeCobranca()
                    .ComSituacaoValorID(ESituacaoAnuidadeCobranca.GERADA)
                    .AdicionarExercicio(anuidadeCobrancaExercicio)
                    .Criar();
                empresaSistema.AnuidadeCobrancas.Add(anudiadeCobranca);
            });
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>())).Returns(empresaSistema);

            empresaSistema = _service.GerarCobrancaIndividualEmpresa(_cnpjEmpresa, _usuarioLogado);

            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Empresa_Em_Que_A_Empresa_Possua_Somente_Anuidade_Que_Já_Estejam_Prescritas_Deve_Retornar_Quebra_De_Regra()
        {
            var empresaSistema = EmpresaSistemaValidaParaGerarCobrancaDeAnuidade();
            empresaSistema.AnuidadesEmpresa.ToList().ForEach(anuidade => anuidade.Ano += -10);
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>())).Returns(empresaSistema);

            empresaSistema = _service.GerarCobrancaIndividualEmpresa(_cnpjEmpresa, _usuarioLogado);

            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        }

        //[Test]
        //public void Dado_Gerar_Cobrança_De_Anuidade_Empresa_Realizada_A_Empresa_Deve_Possuir_Cobranças_Geradas_De_Todos_Os_Exercícios_Validos_Para_Geração()
        //{
        //    var empresaSistema = EmpresaSistemaValidaParaGerarCobrancaDeAnuidade();
        //    var exerciciosCobrados = empresaSistema.AnuidadesEmpresaValidasParaGerarCobranca.Select(a => a.Ano).Distinct().ToList();
        //    _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>())).Returns(empresaSistema);

        //    empresaSistema = _service.GerarCobrancaIndividualEmpresa(_cnpjEmpresa, _usuarioLogado);

        //    Assert.True(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        //    Assert.True(exerciciosCobrados.All(exercicio => empresaSistema.AnuidadeCobrancas.Any(c => c.SituacaoValorID == ESituacaoAnuidadeCobranca.GERADA && c.ExerciciosAtivos.Any(e => e.Exercicio == exercicio))));
        //}

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Empresa_Realizada_As_Cobranças_Geradas_Devem_Possuir_Somente_Um_Exercício()
        {
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>())).Returns(EmpresaSistemaValidaParaGerarCobrancaDeAnuidade());

            var empresaSistema = _service.GerarCobrancaIndividualEmpresa(_cnpjEmpresa, _usuarioLogado);

            Assert.True(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
            Assert.True(empresaSistema.AnuidadeCobrancas.Where(c => c.SituacaoValorID == ESituacaoAnuidadeCobranca.GERADA).All(c => c.ExerciciosAtivos.Count() == 1));
        }

        private EmpresaSistema EmpresaSistemaValidaParaGerarCobrancaDeAnuidade()
        {
            return EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComNome("Empresa 3")
                .ComNumeroRegistro("985475")
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPessoaID(1)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComAnuidadeDoExercicioEmAberto(500, Today.AddYears(-2).Year)
                .ComAnuidadeDoExercicioEmAberto(500, Today.AddYears(-1).Year)
                .ComAnuidadeDoExercicioEmAberto(500, Today.Year)
                .Criar();
        }

        private AnuidadeCobranca AnuidadeCobrancaValida()
        {
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Profissional")
                .ComCpf(_usuarioLogado.CPF)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComDuasAnuidadesEmAberto(500, Today.Year - 1, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComAnuidadeDoExercicioEmAberto(500, Today.Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var atribuidoAoUsuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome(_usuarioLogado.Nome)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico
                { ServicoID = (int)EServico.Processo_de_Cobrança_de_Anuidade, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                .ComAreaAtual(areaAtual)
                .ComAreaOrigem(areaAtual)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .ComAtribuidoAoUsuario(atribuidoAoUsuario)
                .ComUsuarioRecebimentoAtual(atribuidoAoUsuario)
                .AdicionarInteressado(ProcessoAdmInteressadoBuilder
                    .CriarUmNovoProcessoAdmInteressado()
                    .ComSituacao(ESituacao.ATIVO)
                    .ComCpfCnpj(profissionalSistema.Cpf)
                    .ComNome(profissionalSistema.Nome)
                    .ComEmail(profissionalSistema.Email)
                    .ComPessoaID(profissionalSistema.PessoaID)
                    .Criar())
                .Criar();
            var anuidadeCobrancaExercicio1 = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComAnuidadeCobrancaExercicioID(147)
                .ComAnuidadeCobrancaID(10)
                .ComExercicio(Today.Year - 2)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .Criar();
            var anuidadeCobrancaExercicio2 = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComAnuidadeCobrancaExercicioID(148)
                .ComAnuidadeCobrancaID(10)
                .ComExercicio(Today.Year - 1)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .Criar();
            var anuidadeCobranca = AnuidadeCobrancaBuilder
                .CriarUmaNovaAnuidadeCobranca()
                .ComAnuidadeCobrancaID(10)
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.GERADA)
                .ComProfissionalSistema(profissionalSistema)
                .ComProcessoAdministrativo(processoAdministrativo)
                .AdicionarExercicio(anuidadeCobrancaExercicio1)
                .AdicionarExercicio(anuidadeCobrancaExercicio2)
                .Criar();
            anuidadeCobrancaExercicio1.AnuidadeCobranca = anuidadeCobranca;
            anuidadeCobrancaExercicio2.AnuidadeCobranca = anuidadeCobranca;
            return anuidadeCobranca;
        }

    }
}