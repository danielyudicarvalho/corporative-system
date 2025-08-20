namespace Test.Logic.Modules.Service.Anuidade.Cobranca
{
    using Builders.Anuidade.Cobranca;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using Test.Logic.Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using static System.DateTime;

    [TestFixture]
    public partial class GerarCobrancaAnuidadeIndividualTest
    {
        const string _cpfProfissional = "50887815391";

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Profissional_Em_Que_O_Usuário_Logado_Não_Pertença_A_Área_De_Registro_E_Cadastro_Deve_Retornar_Quebra_De_Regra()
        {
            var _usuarioLogado = new UsuarioLogado { CPF = "31061756211", Email = "teste@teste.com.br", Nome = "Teste", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 33, PessoaID = 36 };
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistemaValidoParaGerarCobrancaDeAnuidade());

            var profissionalSistema = _service.GerarCobrancaIndividualProfissional(_cpfProfissional, _usuarioLogado);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Profissional_Em_Que_O_CPF_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistemaValidoParaGerarCobrancaDeAnuidade());

            var profissionalSistema = _service.GerarCobrancaIndividualProfissional(null, _usuarioLogado);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Profissional_Em_Que_O_CPF_Informado_Não_Seja_Valido_Deve_Retornar_Quebra_De_Regra()
        {
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistemaValidoParaGerarCobrancaDeAnuidade());

            var profissionalSistema = _service.GerarCobrancaIndividualProfissional("99999999999", _usuarioLogado);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Profissional_Em_Que_O_Profissional_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>()));

            var profissionalSistema = _service.GerarCobrancaIndividualProfissional(_cpfProfissional, _usuarioLogado);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Profissional_Em_Que_O_Profissional_Seja_Visto_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaGerarCobrancaDeAnuidade();
            profissionalSistema.UFRegistroID = EUF.PR;
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(profissionalSistema);

            profissionalSistema = _service.GerarCobrancaIndividualProfissional(_cpfProfissional, _usuarioLogado);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Profissional_Em_Que_O_Profissional_Não_Esteja_Ativo_Deve_Gerar()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaGerarCobrancaDeAnuidade();
            profissionalSistema.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(profissionalSistema);

            profissionalSistema = _service.GerarCobrancaIndividualProfissional(_cpfProfissional, _usuarioLogado);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Profissional_Em_Que_O_Profissional_Possua_Somente_Anuidade_Quitada_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaGerarCobrancaDeAnuidade();
            profissionalSistema.AnuidadesProfissional.ToList().ForEach(anuidade => anuidade.TotalParcelasPagas = anuidade.TotalParcelas);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(profissionalSistema);

            profissionalSistema = _service.GerarCobrancaIndividualProfissional(_cpfProfissional, _usuarioLogado);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gerar_Cobrança_De_Anuidade_Profissional_Em_Que_O_Profissional_Possua_Uma_Anuidade_Quitada_E_Outra_Em_Aberto_Para_O_Mesmo_Exercicio_Deve_Gerar()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaGerarCobrancaDeAnuidade();
            profissionalSistema.AnuidadesProfissional.ToList().ForEach(anuidade => anuidade.TotalParcelasPagas = anuidade.TotalParcelas);
            var anos = profissionalSistema.AnuidadesProfissional.ToList().Select(c => c.Ano);
            foreach (var item in anos)
            {
                profissionalSistema.AnuidadesProfissional.Add(AnuidadeProfissionalBuilder
                    .CriarUmaNovaAnuidadeProfissional()
                    .ComSituacao(ESituacaoAnuidade.ATIVA)
                    .ComTipoAnuidade(ETipoAnuidade.Complementar)
                    .EmAberto(500, item)
                    .ComAno(item)
                    .Criar());                 
            }

            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(profissionalSistema);

            profissionalSistema = _service.GerarCobrancaIndividualProfissional(_cpfProfissional, _usuarioLogado);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }


        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Profissional_Em_Que_O_Profissional_Possua_Somente_Anuidade_Recebida_Do_CONFEA_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaGerarCobrancaDeAnuidade();
            profissionalSistema.AnuidadesProfissional.ToList().ForEach(anuidade => anuidade.SituacaoEnvioRecebimentoValorID = ESituacaoEnvioRecebimento.Recebida);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(profissionalSistema);

            profissionalSistema = _service.GerarCobrancaIndividualProfissional(_cpfProfissional, _usuarioLogado);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Profissional_Em_Que_O_Profissional_Possua_Somente_Anuidade_Recebida_Por_Solicitação_de_Baixa_De_Anuidade_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaGerarCobrancaDeAnuidade();
            profissionalSistema.AnuidadesProfissional.ToList().ForEach(anuidade => anuidade.SituacaoEnvioRecebimentoValorID = ESituacaoEnvioRecebimento.Recebida_por_Solicitação_de_Baixa_de_Anuidade);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(profissionalSistema);

            profissionalSistema = _service.GerarCobrancaIndividualProfissional(_cpfProfissional, _usuarioLogado);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Profissional_Em_Que_O_Profissional_Possua_Somente_Anuidade_Não_Atrasada_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaGerarCobrancaDeAnuidade();
            profissionalSistema.AnuidadesProfissional.ToList().ForEach(anuidade => anuidade.Parcelas.ToList().ForEach(parcela => parcela.DataVencimento = Today.AddDays(1)));
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(profissionalSistema);

            profissionalSistema = _service.GerarCobrancaIndividualProfissional(_cpfProfissional, _usuarioLogado);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Profissional_Em_Que_O_Profissional_Possua_Somente_Anuidade_Que_Já_Estão_Sendo_Cobradas_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaGerarCobrancaDeAnuidade();
            profissionalSistema.AnuidadesProfissional.ToList().ForEach(anuidade =>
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
                profissionalSistema.AnuidadeCobrancas.Add(anudiadeCobranca);
            });
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(profissionalSistema);

            profissionalSistema = _service.GerarCobrancaIndividualProfissional(_cpfProfissional, _usuarioLogado);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Profissional_Em_Que_O_Profissional_Possua_Somente_Anuidade_Que_Já_Estejam_Prescritas_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaGerarCobrancaDeAnuidade();
            profissionalSistema.AnuidadesProfissional.ToList().ForEach(anuidade => anuidade.Ano += -10);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(profissionalSistema);

            profissionalSistema = _service.GerarCobrancaIndividualProfissional(_cpfProfissional, _usuarioLogado);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Profissional_Realizada_O_Profissional_Deve_Possuir_Cobranças_Geradas_De_Todos_Os_Exercícios_Validos_Para_Geração()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaGerarCobrancaDeAnuidade();
            var exerciciosCobrados = profissionalSistema.AnuidadesProfissionalValidasParaGerarCobranca.Select(a => a.Ano).Distinct();
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(profissionalSistema);

            profissionalSistema = _service.GerarCobrancaIndividualProfissional(_cpfProfissional, _usuarioLogado);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
            Assert.True(exerciciosCobrados.All(exercicio => profissionalSistema.AnuidadeCobrancas.Any(c => c.SituacaoValorID == ESituacaoAnuidadeCobranca.GERADA && c.ExerciciosAtivos.Any(e => e.Exercicio == exercicio))));
        }

        [Test]
        public void Dado_Gerar_Cobrança_De_Anuidade_Profissional_Realizada_As_Cobranças_Geradas_Devem_Possuir_Somente_Um_Exercício()
        {
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistemaValidoParaGerarCobrancaDeAnuidade());

            var profissionalSistema = _service.GerarCobrancaIndividualProfissional(_cpfProfissional, _usuarioLogado);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
            Assert.True(profissionalSistema.AnuidadeCobrancas.Where(c => c.SituacaoValorID == ESituacaoAnuidadeCobranca.GERADA).All(c => c.ExerciciosAtivos.Count() == 1));
        }

        private ProfissionalSistema ProfissionalSistemaValidoParaGerarCobrancaDeAnuidade()
        {
            return ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComNome("Prof 1")
                .ComNumeroDeRegistro("12648645")
                .ComUfRegistro(EUF.MS)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTituloSuperiorDefinitivoValido()
                .ComPessoaID(1)
                .ComAnuidadeDoExercicioEmAberto(500, Today.AddYears(-2).Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComAnuidadeDoExercicioEmAberto(500, Today.AddYears(-1).Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComAnuidadeDoExercicioEmAberto(500, Today.Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
        }
    }
}