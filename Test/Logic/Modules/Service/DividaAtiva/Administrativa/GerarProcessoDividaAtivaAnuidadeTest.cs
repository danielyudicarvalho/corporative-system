namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa
{
    using Builders.Financeiro;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Anuidade.Cobranca;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.DividaAtiva.Administrativa;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using Test.Logic.Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using static System.DateTime;

    [TestFixture]
    public partial class GerarProcessoDividaAtivaAnuidadeTest : BaseServiceTest
    {
        private readonly IGerarProcessoDividaAtivaAnuidadeService _service;
        private readonly Mock<IAnuidadeCobrancaRepository> _anuidadeCobrancaRepository;

        public GerarProcessoDividaAtivaAnuidadeTest()
        {
            var receberProcessoAdmService = new Mock<IReceberProcessoAdministrativoService>();
            var criterioRepository = new Mock<ICriterioCobrancaRepository>();
            var inpcService = new Mock<IINPCService>();
            var repository = new Mock<IDividaAtivaRepository>();
            var configuracaoModuloRepository = new Mock<IConfiguracaoModuloRepository>();
            _anuidadeCobrancaRepository = new Mock<IAnuidadeCobrancaRepository>();

            receberProcessoAdmService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo());
            inpcService.Setup(x => x.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(0);
            criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaTeste());
            repository.Setup(_ => _.Inserir(It.IsAny<DividaAtiva>())).Returns(true);

            _service = new GerarProcessoDividaAtivaAnuidadeService(repository.Object, _anuidadeCobrancaRepository.Object, receberProcessoAdmService.Object, criterioRepository.Object, inpcService.Object,
                configuracaoModuloRepository.Object);
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_E_Não_Encontrar_A_Cobranca_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var dividaAtiva = _service.Gerar(0, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_E_A_Cobranca_Não_Estiver_Com_A_Situação_ENCAMINHAR_PARA_DÍVIDA_ATIVA_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            cobranca.SituacaoValorID = ESituacaoAnuidadeCobranca.AGUARDANDO_NOTIFICAÇÂO_DE_LANÇAMENTO;
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_Eo_Processo_Adm_Não_Esta_Ativo_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            cobranca.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_Eo_Interessado_Não_E_O_Mesmo_Da_Anuidade_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            cobranca.ProcessoAdministrativo.InteressadosAtivos.First().CpfCnpj = "78578336496";
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_Eo_UsuarioLogado_Não_Esta_Na_Area_Atual_Do_Processo_ADM_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            cobranca.ProcessoAdministrativo.AreaAtualID = (int)EArea.COMISSÃO__ESPECIALIZADA_DO_MEIO_AMBIENTE;
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_E_A_Cobranca_E_O_ProcessoAdministrativoID_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            cobranca.ProcessoAdministrativoID = 0;
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_E_A_Cobranca_E_O_Exercício_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            cobranca.ExerciciosAtivos.First().Exercicio = 0;
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_Que_Satisfacam_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            foreach (var anuidade in cobranca.ProfissionalSistema.AnuidadesProfissional)
            {
                anuidade.Titulo.Valor = 500;
                anuidade.Titulo.Saldo = 500;
            }
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_A_Situação_Deve_Ser_GERADO()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            foreach (var anuidade in cobranca.ProfissionalSistema.AnuidadesProfissional)
            {
                anuidade.Titulo.Valor = 500;
                anuidade.Titulo.Saldo = 500;
            }
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.GERADO, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_O_Valor_Original_Deve_Ser_Maior_Que_Zero()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            foreach (var anuidade in cobranca.ProfissionalSistema.AnuidadesProfissional)
            {
                anuidade.Titulo.Valor = 500;
                anuidade.Titulo.Saldo = 500;
            }
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.AnuidadesAtivas.All(x => x.ValorOriginal > 0));
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_O_Valor_Corrigido_Deve_Ser_Maior_Que_Zero()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            foreach (var anuidade in cobranca.ProfissionalSistema.AnuidadesProfissional)
            {
                anuidade.Titulo.Valor = 500;
                anuidade.Titulo.Saldo = 500;
            }
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.AnuidadesAtivas.All(x => x.ValorDevido > 0));
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_A_Fase_Deve_Ser_Administrativa()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            foreach (var anuidade in cobranca.ProfissionalSistema.AnuidadesProfissional)
            {
                anuidade.Titulo.Valor = 500;
                anuidade.Titulo.Saldo = 500;
            }
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(EFaseDividaAtiva.Administrativa, dividaAtiva.FaseValorID);
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_O_TipoProcessoValorID_Deve_Ser_Anuidade()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            foreach (var anuidade in cobranca.ProfissionalSistema.AnuidadesProfissional)
            {
                anuidade.Titulo.Valor = 500;
                anuidade.Titulo.Saldo = 500;
            }
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoProcessoDividaAtiva.Anuidade, dividaAtiva.TipoProcessoValorID);
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_O_ProcessoAdministrativoID_Deve_Ser_O_Mesmo_Da_Cobranca()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            foreach (var anuidade in cobranca.ProfissionalSistema.AnuidadesProfissional)
            {
                anuidade.Titulo.Valor = 500;
                anuidade.Titulo.Saldo = 500;
            }
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(cobranca.ProcessoAdministrativoID, dividaAtiva.ProcessoAdministrativoID);
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_O_Historico_Deve_Possuir_A_Acao_Gerado()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            foreach (var anuidade in cobranca.ProfissionalSistema.AnuidadesProfissional)
            {
                anuidade.Titulo.Valor = 500;
                anuidade.Titulo.Saldo = 500;
            }
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Historicos.All(x => x.AcaoValorID == EAcaoDividaAtiva.Gerado));
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_O_E_Tipo_Da_Anuidade_For_Integral_A_Data_Do_Termo_Inicial_Deve_Ser_Primeiro_De_Abril_Do_Exercicio_Da_Anuidade()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Historicos.All(x => x.SituacaoValorID == ESituacaoDividaAtiva.GERADO));


            var anuidade1 = new DateTime(dividaAtiva.AnuidadesAtivas.First().Exercicio,EMes.ABRIL.ToInt16(),1);

            var anuidade2 = new DateTime(dividaAtiva.AnuidadesAtivas.Last().Exercicio, EMes.ABRIL.ToInt16(), 1);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(anuidade1, dividaAtiva.AnuidadesAtivas.First().DataTermoInicial);
            Assert.AreEqual(anuidade2, dividaAtiva.AnuidadesAtivas.Last().DataTermoInicial);
        }


        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_O_E_Tipo_Da_Anuidade_For_Integral_A_Data_De_Prescricao_Deve_Ser_Primeiro_De_Abril_Do_Exercicio_Da_Anuidade_Acrescida_De_Cinco_Anos()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();

            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Historicos.All(x => x.SituacaoValorID == ESituacaoDividaAtiva.GERADO));


            var anuidade1 = new DateTime(dividaAtiva.AnuidadesAtivas.First().Exercicio, EMes.ABRIL.ToInt16(), 1).AddYears(5);

            var anuidade2 = new DateTime(dividaAtiva.AnuidadesAtivas.Last().Exercicio, EMes.ABRIL.ToInt16(), 1).AddYears(5);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(anuidade1, dividaAtiva.AnuidadesAtivas.First().DataPrescricao);
            Assert.AreEqual(anuidade2, dividaAtiva.AnuidadesAtivas.Last().DataPrescricao);
        }


        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_O_E_Tipo_Da_Anuidade_For_Interrupcao_A_Data_Do_Termo_Inicial_Deve_Ser_Igual_A_Primeiro_De_Abril_Do_Exercicio_Da_Anuidade()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();

            var anuidade = cobranca.ProfissionalSistema.AnuidadesProfissionalValidas.First();
            anuidade.Titulo.GuiasAtivas.ToList().ForEach(g => g.Valor = 560);

            anuidade.TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Interrupção;
            anuidade.DataSolicitacao = new DateTime(anuidade.Ano, 1, 1);

            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Historicos.All(x => x.SituacaoValorID == ESituacaoDividaAtiva.GERADO));


            var anuidadeDivida = dividaAtiva.AnuidadesAtivas.First(x => x.Exercicio == anuidade.Ano);
            

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(new DateTime(anuidadeDivida.Exercicio, EMes.ABRIL.ToInt32(), 1), anuidadeDivida.DataTermoInicial);
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_O_E_Tipo_Da_Anuidade_For_Complementar_A_Data_Do_Termo_Inicial_Deve_Ser_Igual_A_Primeiro_De_Abril_Do_Exercicio_Da_Anuidade()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();

            var anuidade = cobranca.ProfissionalSistema.AnuidadesProfissionalValidas.First();
            anuidade.Titulo.GuiasAtivas.ToList().ForEach(g => g.Valor = 560);

            anuidade.TipoAnuidadeValorID = ETipoAnuidade.Complementar;
            anuidade.DataSolicitacao = new DateTime(anuidade.Ano, 1, 1);

            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Historicos.All(x => x.SituacaoValorID == ESituacaoDividaAtiva.GERADO));


            var anuidadeDivida = dividaAtiva.AnuidadesAtivas.First(x => x.Exercicio == anuidade.Ano);


            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(new DateTime(anuidadeDivida.Exercicio, EMes.ABRIL.ToInt32(), 1), anuidadeDivida.DataTermoInicial);
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_O_E_Tipo_Da_Anuidade_For_Proporcional_de_Reabilitação_A_Data_Do_Termo_Inicial_Deve_Ser_Igual_A_Data_Solicitacao_Da_Anuidade()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();

            var anuidade = cobranca.ProfissionalSistema.AnuidadesProfissionalValidas.First();
            anuidade.Titulo.GuiasAtivas.ToList().ForEach(g => g.Valor = 560);

            anuidade.TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            anuidade.DataSolicitacao = new DateTime(anuidade.Ano, 1, 1);

            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Historicos.All(x => x.SituacaoValorID == ESituacaoDividaAtiva.GERADO));


            var anuidadeDivida = dividaAtiva.AnuidadesAtivas.First(x => x.Exercicio == anuidade.Ano);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(anuidade.DataSolicitacao, anuidadeDivida.DataTermoInicial);
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_O_E_Tipo_Da_Anuidade_For_Primeira_Anuidade_A_Data_Do_Termo_Inicial_Deve_Ser_Igual_A_Data_Solicitacao_Da_Anuidade()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();

            var anuidade = cobranca.ProfissionalSistema.AnuidadesProfissionalValidas.First();
            anuidade.Titulo.GuiasAtivas.ToList().ForEach(g => g.Valor = 560);            

            anuidade.TipoAnuidadeValorID = ETipoAnuidade.Primeira_Anuidade;
            anuidade.DataSolicitacao = new DateTime(anuidade.Ano, 1, 1);

            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Historicos.All(x => x.SituacaoValorID == ESituacaoDividaAtiva.GERADO));


            var anuidadeDivida = dividaAtiva.AnuidadesAtivas.First(x=>x.Exercicio == anuidade.Ano);           

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(anuidade.DataSolicitacao, anuidadeDivida.DataTermoInicial);            
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_O_E_Tipo_Da_Anuidade_For_Diferente_De_Integral_A_Data_Do_Termo_Prescricao_Deve_Ser_Igual_A_Data_Solicitacao_Da_Anuidade_Acrescida_De_Cinco_Anos()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();

            var anuidade = cobranca.ProfissionalSistema.AnuidadesProfissionalValidas.First();
            anuidade.Titulo.GuiasAtivas.ToList().ForEach(g => g.Valor = 560);

            anuidade.TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            anuidade.DataSolicitacao = new DateTime(anuidade.Ano, 1, 1);

            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Historicos.All(x => x.SituacaoValorID == ESituacaoDividaAtiva.GERADO));


            var anuidadeDivida = dividaAtiva.AnuidadesAtivas.First(x => x.Exercicio == anuidade.Ano);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(anuidade.DataSolicitacao.Value.AddYears(5), anuidadeDivida.DataPrescricao);
        }


        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_O_Historico_Deve_Possuir_A_Situação_Gerado()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            foreach (var anuidade in cobranca.ProfissionalSistema.AnuidadesProfissional)
            {
                anuidade.Titulo.Valor = 500;
                anuidade.Titulo.Saldo = 500;
            }
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Historicos.All(x => x.SituacaoValorID == ESituacaoDividaAtiva.GERADO));
        }



        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_E_O_Profissional_Possuir_Mais_De_Uma_Anuidae_Para_O_Exercicio_O_Vinculo_Deve_Ser_Com_A_Anuidade_Em_Aberto()
        {
            var cobranca = AnuidadeCobrancaProfissionalValida();
            foreach (var anuidade in cobranca.ProfissionalSistema.AnuidadesProfissional)
            {
                anuidade.Titulo.Valor = 500;
                anuidade.Titulo.Saldo = 500;          
            }

          var anuidadeQuite =  AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(cobranca.Exercicios.First().Exercicio)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Quite(500, cobranca.Exercicios.First().Exercicio)
                .Criar();

            cobranca.Exercicios.First().AnuidadeCobranca.ProfissionalSistema.AnuidadesProfissional.Add(anuidadeQuite);

            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Historicos.All(x => x.SituacaoValorID == ESituacaoDividaAtiva.GERADO));
            Assert.False(dividaAtiva.AnuidadesAtivas.Any(a => a.AnuidadeProfissional == anuidadeQuite));
            Assert.False(dividaAtiva.AnuidadesAtivas.Any(a => a.AnuidadeProfissional.AnuidadeProfissionalID == anuidadeQuite.AnuidadeProfissionalID));
        }




        private CriterioCobranca CriterioCobrancaTeste()
        {
            var acrescimoDecrescimoINPC = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(new DateTime(Today.Year, 1, 1))
                .ComDataInicio(new DateTime(Today.Year, 12, 31))
                .ComPorcentagem(0)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                .Criar();
            var acrescimoDecrescimoAtualizacaoMonetaria = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(2)
                .ComDataFim(new DateTime(Today.Year, 1, 1))
                .ComDataInicio(new DateTime(Today.Year, 12, 31))
                .ComPorcentagem(0)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Atualização_monetária)
                .Criar();
            var acrescimoDecrescimoMulta = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(new DateTime(Today.Year, 1, 1))
                .ComDataInicio(new DateTime(Today.Year, 12, 31))
                .ComPorcentagem(2)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa)
                .Criar();
            var acrescimoDecrescimoJuros = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(new DateTime(Today.Year, 1, 1))
                .ComDataInicio(new DateTime(Today.Year, 12, 31))
                .ComPorcentagem(1)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________)
                .ComDescricao(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________.Descricao())
                .Criar();
            var faixa1 = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComInicio(0.00)
                .ComFim(50000.00)
                .ComValor(100)
                .Criar();
            var faixa2 = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComInicio(50000.01)
                .ComFim(200000.00)
                .ComValor(200)
                .Criar();
            var faixa3 = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComInicio(200000.01)
                .ComFim(500000.00)
                .ComValor(300)
                .Criar();
            var faixa4 = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComInicio(500000.01)
                .ComFim(1000000.00)
                .ComValor(400)
                .Criar();
            var faixa5 = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComInicio(1000000.01)
                .ComFim(2000000.00)
                .ComValor(500)
                .Criar();
            var faixa6 = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComInicio(2000000.01)
                .ComFim(10000000.00)
                .ComValor(600)
                .Criar();
            var faixa7 = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComInicio(10000000.01)
                .ComValor(700)
                .Criar();

            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComQuantidadeDiasAVencer(15)
                .ComValor(500)
                .ComQuantidadeMaximaParcelamento(12)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoINPC)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoAtualizacaoMonetaria)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoMulta)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoJuros)
                .AdicionarFaixa(faixa1)
                .AdicionarFaixa(faixa2)
                .AdicionarFaixa(faixa3)
                .AdicionarFaixa(faixa4)
                .AdicionarFaixa(faixa5)
                .AdicionarFaixa(faixa6)
                .AdicionarFaixa(faixa7)
                .Criar();
            return criterioCobranca;
        }
    }
}