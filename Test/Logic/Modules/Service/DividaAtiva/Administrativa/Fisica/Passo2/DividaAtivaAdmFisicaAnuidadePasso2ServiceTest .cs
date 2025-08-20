namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Fisica.Passo2
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.DividaAtiva;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.DividaAtiva;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaAdmFisicaPasso2ServiceTest
    {
        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Anuidade_Que_Não_Tenha_Informado_Nenhuma_Anuidade_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAnuidade = DividaAtivaAnuidadePasso2();
            dividaAtivaAnuidade.Anuidades.Clear();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAnuidade);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>()));
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>()));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAnuidade, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Anuidade_Que_Tenha_Informado_Anuidade_Com_Exercício_Menor_Que_2000_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAnuidade = DividaAtivaAnuidadePasso2();
            dividaAtivaAnuidade.Anuidades.First().Exercicio = 1998;
            dividaAtivaAnuidade.Anuidades.Last().Exercicio = 1999;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAnuidade);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>()));
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>()));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAnuidade, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Anuidade_Que_Tenha_Informado_Anuidade_Sem_Valor_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAnuidade = DividaAtivaAnuidadePasso2();
            dividaAtivaAnuidade.Anuidades.ToList().ForEach(a => a.ValorDevido = 0);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAnuidade);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>()));
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>()));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAnuidade, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Anuidade_Que_Tenha_Informado_O_Total_De_Anuidade_Diferente_De_2_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAnuidade = DividaAtivaAnuidadePasso2();
            dividaAtivaAnuidade.Anuidades.Add(new DividaAtivaAnuidade { Exercicio = dividaAtivaAnuidade.Anuidades.Min(x => x.Exercicio) - 1, ValorOriginal = 500 });
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAnuidade);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>()));
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>()));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAnuidade, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Anuidade_Que_Tenha_Informado_Anuidade_Do_Exercício_Atual_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAnuidade = DividaAtivaAnuidadePasso2();
            dividaAtivaAnuidade.Anuidades.First(a => a.Exercicio == dividaAtivaAnuidade.Anuidades.Max(x => x.Exercicio)).Exercicio = Today.Year;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAnuidade);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>()));
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>()));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAnuidade, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Anuidade_Que_Tenha_Informado_Anuidade_Do_Exercício_Maior_Que_O_Exercício_Da_Data_Do_Recebimento_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAnuidade = DividaAtivaAnuidadePasso2();
            dividaAtivaAnuidade.Anuidades.Clear();
            var anuidade1 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComExercicio(dividaAtivaAnuidade.DataRecebimento.Year + 1)
                .ComValorOriginal(1001)
                .ComValorDevido(500)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComDataPrescricao(new DateTime(dividaAtivaAnuidade.DataRecebimento.Year + 1, 4, 1).AddYears(5))
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(5)
                .Criar();
            var anuidade2 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComExercicio(dividaAtivaAnuidade.DataRecebimento.Year + 2)
                .ComDataPrescricao(new DateTime(dividaAtivaAnuidade.DataRecebimento.Year + 2, 4, 1).AddYears(5))
                .ComValorOriginal(2000)
                .ComValorDevido(1000)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtivaAnuidade.Anuidades.Add(anuidade1);
            dividaAtivaAnuidade.Anuidades.Add(anuidade2);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAnuidade);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>()));
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>()));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAnuidade, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Anuidade_Que_Tenha_Informado_Anuidade_Do_Exercício_Igual_O_Exercício_Da_Data_Do_Recebimento_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAnuidade = DividaAtivaAnuidadePasso2();
            dividaAtivaAnuidade.Anuidades.Clear();
            var anuidade1 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComExercicio(dividaAtivaAnuidade.DataRecebimento.Year - 1)
                .ComValorOriginal(1000)
                .ComValorDevido(700)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComDataPrescricao(new DateTime(dividaAtivaAnuidade.DataRecebimento.Year - 1, 4, 1).AddYears(5))
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(5)
                .Criar();
            var anuidade2 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComExercicio(dividaAtivaAnuidade.DataRecebimento.Year)
                .ComDataPrescricao(new DateTime(dividaAtivaAnuidade.DataRecebimento.Year, 4, 1).AddYears(5))
                .ComValorOriginal(2000)
                .ComValorDevido(1200)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(5)
                .Criar();
            dividaAtivaAnuidade.Anuidades.Add(anuidade1);
            dividaAtivaAnuidade.Anuidades.Add(anuidade2);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAnuidade);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>()));
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>()));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAnuidade, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Anuidade_Que_Tenha_Informado_Anuidades_Com_Exercícios_Com_Intervalo_Diferente_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAnuidade = DividaAtivaAnuidadePasso2();
            dividaAtivaAnuidade.Anuidades.First(a => a.Exercicio == dividaAtivaAnuidade.Anuidades.Min(x => x.Exercicio)).Exercicio--;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAnuidade);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>()));
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>()));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAnuidade, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Anuidade_De_Profissional_Que_Tenha_Informado_Anuidades_Que_Estejam_Quites_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAnuidade = DividaAtivaAnuidadePasso2();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAnuidade);
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComAnuidadeDoExercicioQuitada(dividaAtivaAnuidade.Anuidades.Max(a => a.Exercicio), 500, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(profissionalSistema);
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>()));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAnuidade, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Anuidade_De_Empresa_Que_Tenha_Informado_Anuidades_Que_Estejam_Quites_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAnuidade = DividaAtivaAnuidadePasso2();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAnuidade);
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComAnuidadeDoExercicioQuitada(dividaAtivaAnuidade.Anuidades.Max(a => a.Exercicio), 500)
                .Criar();
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>()));
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>())).Returns(empresaSistema);

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAnuidade, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo2_Anuidade_Realizado_A_Dívida_Deve_Possuir_Duas_Anuidades_Ativas()
        {
            var dividaAtivaAnuidade = DividaAtivaAnuidadePasso2();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAnuidade);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>()));
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>()));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAnuidade, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(2, dividaAtiva.AnuidadesAtivas.Count());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo2_Anuidade_Realizado_Em_Uma_Edição_Em_Que_Os_Valores_Sejam_Alterados_O_Valor_Das_Anuidades_Devem_Corresponder_Aos_Novos_Valores()
        {
            var dividaAtivaAnuidade = DividaAtivaAnuidadePasso2();
            var dividaAtivaAnuidadeAlterar = DividaAtivaAnuidadeAlterar();
            dividaAtivaAnuidade.Anuidades.First().Exercicio = dividaAtivaAnuidadeAlterar.AnuidadesAtivas.First().Exercicio;
            dividaAtivaAnuidade.Anuidades.Last().Exercicio = dividaAtivaAnuidadeAlterar.AnuidadesAtivas.Last().Exercicio;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtivaAnuidadeAlterar);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>()));
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>()));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAnuidade, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtivaAnuidade.Anuidades.First().ValorDevido, dividaAtiva.AnuidadesAtivas.First(a => a.Exercicio == dividaAtivaAnuidade.Anuidades.First().Exercicio).ValorDevido);
            Assert.AreEqual(dividaAtivaAnuidade.Anuidades.Last().ValorOriginal, dividaAtiva.AnuidadesAtivas.First(a => a.Exercicio == dividaAtivaAnuidade.Anuidades.Last().Exercicio).ValorDevido);
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo2_Anuidade_Realizado_Em_Uma_Edição_Em_Que_As_Anuidades_Informadas_Sejam_Diferentes_Das_Cadastradas_As_Anuidades_Anteriores_Devem_Ser_Canceladas()
        {
            var dividaAtivaAnuidade = DividaAtivaAnuidadePasso2();
            var dividaAtivaAnuidadeAlterar = DividaAtivaAnuidadeAlterar();
            var exerciciosCancelar = dividaAtivaAnuidadeAlterar.AnuidadesAtivas.Where(a => dividaAtivaAnuidade.Anuidades.All(x => x.Exercicio != a.Exercicio)).Select(a => a.Exercicio);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtivaAnuidadeAlterar);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>()));
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>()));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAnuidade, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.False(dividaAtiva.AnuidadesAtivas.Any(a => exerciciosCancelar.Any(x => x == a.Exercicio)));
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo2_Anuidade_Realizado_A_Data_Da_Prescrição_Da_Anuidade_Deve_Ser_Primeiro_De_Abril_Do_Exercício_Da_Anuidade_Acrescida_De_5_Anos()
        {
            var dividaAtivaAnuidade = DividaAtivaAnuidadePasso2();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAnuidadeAlterar);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>()));
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>()));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAnuidade, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(DataPrescricaoAnuidadePasso2(dividaAtiva.AnuidadesAtivas.First().Exercicio), dividaAtiva.AnuidadesAtivas.First().DataPrescricao);
            Assert.AreEqual(DataPrescricaoAnuidadePasso2(dividaAtiva.AnuidadesAtivas.Last().Exercicio), dividaAtiva.AnuidadesAtivas.Last().DataPrescricao);
        }

        private DividaAtiva DividaAtivaAnuidadePasso2()
        {
            var dataRecebimento = Today.AddYears(-2);
            var anuidade1 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComExercicio(dataRecebimento.Year - 2)
                .ComValorOriginal(1000)
                .ComValorDevido(700)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComDataPrescricao(new DateTime(dataRecebimento.Year - 2, 4, 1).AddYears(5))
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(5)
                .Criar();
            var anuidade2 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComExercicio(dataRecebimento.Year - 1)
                .ComDataPrescricao(new DateTime(dataRecebimento.Year - 1, 4, 1).AddYears(5))
                .ComValorOriginal(2000)
                .ComValorDevido(2000)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(5)
                .Criar();
            var divida = DividaAtivaBuilder
               .CriarUmaNovaDividaAtiva()
               .ComDividaAtivaID(1)
               .AdicionarAnuidade(anuidade1)
               .AdicionarAnuidade(anuidade2)
                .ComDataRecebimento(dataRecebimento)
               .Criar();
            anuidade1.DividaAtiva = divida;
            anuidade2.DividaAtiva = divida;
            return divida;
        }
        private DividaAtiva DividaAtivaAnuidade()
        {
            var ultimoPasso = DividaAtivaAtualizacaoPassoBuilder
                .CriarUmaNovaDividaAtivaAtualizacaoPasso()
                .ComDividaAtivaAtualizacaoPassoID(1)
                .ComPasso(EPassoDividaAtiva.Passo_1________Dados_Cadastrais)
                .ComData(Today)
                .Criar();
            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(1)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                .ComDataRecebimento(Today.AddYears(-2))
                .ComProcessoAdministrativo(ProcessoAdministrativo())
                .ComSituacao(ESituacaoDividaAtiva.PRÉ_CADASTRO)
                .ComUltimoPasso(ultimoPasso)
                .AdicionarPasso(ultimoPasso)
                .Criar();
        }
        private DividaAtiva DividaAtivaAnuidadeAlterar()
        {
            var dataRecebimento = Today.AddYears(-2);
            var ultimoPasso = DividaAtivaAtualizacaoPassoBuilder
                .CriarUmaNovaDividaAtivaAtualizacaoPasso()
                .ComDividaAtivaAtualizacaoPassoID(1)
                .ComPasso(EPassoDividaAtiva.Passo_2________Informações_sobre_o_Processo)
                .ComData(Today)
                .Criar();
            var anuidade1 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(10)
                .ComExercicio(dataRecebimento.Year - 2)
                .ComValorOriginal(500)
                .ComValorDevido(450)
                .ComDataPrescricao(DataPrescricaoAnuidadePasso2(dataRecebimento.Year - 2))
                .ComAnuidadeProfissionalID(50)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .Criar();
            var anuidade2 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(20)
                .ComExercicio(dataRecebimento.Year - 1)
                .ComDataPrescricao(DataPrescricaoAnuidadePasso2(dataRecebimento.Year - 1))
                .ComAnuidadeProfissionalID(60)
                .ComValorOriginal(600)
                .ComValorDevido(500)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(1)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                .ComDataRecebimento(dataRecebimento)
                .ComProcessoAdministrativo(ProcessoAdministrativo())
                .AdicionarAnuidade(anuidade1)
                .AdicionarAnuidade(anuidade2)
                .ComSituacao(ESituacaoDividaAtiva.PRÉ_CADASTRO)
                .ComUltimoPasso(ultimoPasso)
                .AdicionarPasso(ultimoPasso)
                .Criar();

            anuidade1.DividaAtiva = dividaAtiva;
            anuidade2.DividaAtiva = dividaAtiva;
            return dividaAtiva;
        }
    }
}