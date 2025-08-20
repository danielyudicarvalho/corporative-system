namespace Test.Logic.Modules.Service.Processo.AutoInfracao.AtualizarSituacao
{
    using Builders.DividaAtiva;
    using Builders.Processo.AutoInfracao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Poco.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class AtualizarSituacaoProcessoAutoInfracaoTest
    {
        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Encaminhar_Para_Dívida_Ativa_E_O_Último_Julagemtno_Ativo_Não_Possua_Data_De_Recebimento_Do_AR_Ou_Publicação_Em_Diário_Oficial_E_O_Processo_Não_Teve_Passagem_Pela_Dìvida_Ativa_Anteriormente_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().Postagem.UltimoControlePostagem.DataRecebimento = null;
            processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().Postagem.DataPublicacao = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA.Descricao()));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));
            _calculoDataTermoInicialDividaAtivaAIService.Setup(_ => _.CalcularDataTermoInicialDividaAtivaAI(It.IsAny<DateTime>()));

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoEncaminharParaDividaAtivaTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Encaminhar_Para_Dívida_Ativa_E_O_Último_Julagemtno_Ativo_Possua_Data_De_Recebimento_Do_AR_Menor_Que_A_Quantidade_De_Dias_Necessários_E_O_Processo_Não_Teve_Passagem_Pela_Dìvida_Ativa_Anteriormente_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().Postagem.UltimoControlePostagem.DataRecebimento = Today.AddDays(-(DividaAtivaAI.QtdDiasDataTermoInicial - 10));
            processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().Postagem.DataPublicacao = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA.Descricao()));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));
            _calculoDataTermoInicialDividaAtivaAIService.Setup(_ => _.CalcularDataTermoInicialDividaAtivaAI(It.IsAny<DateTime>())).Returns(processoAutoInfracao.ProcessoAIJulgamentoValido.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial().AddDays(DividaAtivaAI.QtdDiasDataTermoInicial));

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoEncaminharParaDividaAtivaTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Encaminhar_Para_Dívida_Ativa_E_O_Último_Julagemtno_Ativo_Possua_Data_Da_Publicação_Em_Diário_Oficial_Menor_Que_A_Quantidade_De_Dias_Necessários_E_O_Processo_Não_Teve_Passagem_Pela_Dìvida_Ativa_Anteriormente_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().Postagem.UltimoControlePostagem.DataRecebimento = null;
            processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().Postagem.DataPublicacao = Today.AddDays(-(DividaAtivaAI.QtdDiasDataTermoInicial - 10));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA.Descricao()));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));
            _calculoDataTermoInicialDividaAtivaAIService.Setup(_ => _.CalcularDataTermoInicialDividaAtivaAI(It.IsAny<DateTime>())).Returns(processoAutoInfracao.ProcessoAIJulgamentoValido.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial().AddDays(DividaAtivaAI.QtdDiasDataTermoInicial));

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoEncaminharParaDividaAtivaTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Encaminhar_Para_Dívida_Ativa_E_O_Último_Julagemtno_Ativo_Não_Possua_Título_Financeiro_Ou_Termo_De_Confissão_De_Dívida_E_O_Processo_Não_Teve_Passagem_Pela_Dìvida_Ativa_Anteriormente_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().Titulo = null;
            processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().TituloID = null;
            processoAutoInfracao.ConfissoesDeDivida.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA.Descricao()));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));
            _calculoDataTermoInicialDividaAtivaAIService.Setup(_ => _.CalcularDataTermoInicialDividaAtivaAI(It.IsAny<DateTime>())).Returns(processoAutoInfracao.ProcessoAIJulgamentoValido.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial().AddDays(DividaAtivaAI.QtdDiasDataTermoInicial));

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoEncaminharParaDividaAtivaTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Encaminhar_Para_Dívida_Ativa_E_O_Último_Julagemtno_Ativo_Não_Possua_Título_Financeiro_Ativo_E_O_Processo_Não_Teve_Passagem_Pela_Dìvida_Ativa_Anteriormente_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAIJulgamentoValido.Titulo.SituacaoValorID = ESituacaoTitulo.CANCELADO;
            processoAutoInfracao.ConfissoesDeDivida.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA.Descricao()));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));
            _calculoDataTermoInicialDividaAtivaAIService.Setup(_ => _.CalcularDataTermoInicialDividaAtivaAI(It.IsAny<DateTime>())).Returns(processoAutoInfracao.ProcessoAIJulgamentoValido.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial().AddDays(DividaAtivaAI.QtdDiasDataTermoInicial));

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoEncaminharParaDividaAtivaTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Encaminhar_Para_Dívida_Ativa_E_O_Último_Julagemtno_Ativo_Não_Possua_Data_De_Recebimento_Do_AR_Ou_Publicação_Em_Diário_Oficial_E_O_Processo_Teve_Passagem_Pela_Dìvida_Ativa_Anteriormente_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .Criar();
            processoAutoInfracao.DividasAtiva.Add(dividaAtiva);
            processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().Postagem.UltimoControlePostagem.DataRecebimento = null;
            processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().Postagem.DataPublicacao = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA.Descricao()));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));
            _calculoDataTermoInicialDividaAtivaAIService.Setup(_ => _.CalcularDataTermoInicialDividaAtivaAI(It.IsAny<DateTime>())).Returns(processoAutoInfracao.ProcessoAIJulgamentoValido.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial().AddDays(DividaAtivaAI.QtdDiasDataTermoInicial));

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoEncaminharParaDividaAtivaTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Encaminhar_Para_Dívida_Ativa_E_O_Último_Julagemtno_Ativo_Possua_Data_De_Recebimento_Do_AR_Menor_Que_A_Quantidade_De_Dias_Necessários_E_O_Processo_Teve_Passagem_Pela_Dìvida_Ativa_Anteriormente_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .Criar();
            processoAutoInfracao.DividasAtiva.Add(dividaAtiva);
            processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().Postagem.UltimoControlePostagem.DataRecebimento = Today.AddDays(-(DividaAtivaAI.QtdDiasDataTermoInicial - 10));
            processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().Postagem.DataPublicacao = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA.Descricao()));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));
            _calculoDataTermoInicialDividaAtivaAIService.Setup(_ => _.CalcularDataTermoInicialDividaAtivaAI(It.IsAny<DateTime>())).Returns(processoAutoInfracao.ProcessoAIJulgamentoValido.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial().AddDays(DividaAtivaAI.QtdDiasDataTermoInicial));

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoEncaminharParaDividaAtivaTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Encaminhar_Para_Dívida_Ativa_E_O_Último_Julagemtno_Ativo_Possua_Data_Da_Publicação_Em_Diário_Oficial_Menor_Que_A_Quantidade_De_Dias_Necessários_E_O_Processo_Teve_Passagem_Pela_Dìvida_Ativa_Anteriormente_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .Criar();
            processoAutoInfracao.DividasAtiva.Add(dividaAtiva);
            processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().Postagem.UltimoControlePostagem.DataRecebimento = null;
            processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().Postagem.DataPublicacao = Today.AddDays(-(DividaAtivaAI.QtdDiasDataTermoInicial - 10));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA.Descricao()));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));
            _calculoDataTermoInicialDividaAtivaAIService.Setup(_ => _.CalcularDataTermoInicialDividaAtivaAI(It.IsAny<DateTime>())).Returns(processoAutoInfracao.ProcessoAIJulgamentoValido.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial().AddDays(DividaAtivaAI.QtdDiasDataTermoInicial));

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoEncaminharParaDividaAtivaTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Encaminhar_Para_Dívida_Ativa_E_O_Último_Julagemtno_Ativo_Não_Possua_Título_Financeiro_Ou_Termo_De_Confissão_De_Dívida_E_O_Processo_Teve_Passagem_Pela_Dìvida_Ativa_Anteriormente_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .Criar();
            processoAutoInfracao.DividasAtiva.Add(dividaAtiva);
            processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().Titulo = null;
            processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().TituloID = null;
            processoAutoInfracao.ConfissoesDeDivida.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA.Descricao()));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));
            _calculoDataTermoInicialDividaAtivaAIService.Setup(_ => _.CalcularDataTermoInicialDividaAtivaAI(It.IsAny<DateTime>())).Returns(processoAutoInfracao.ProcessoAIJulgamentoValido.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial().AddDays(DividaAtivaAI.QtdDiasDataTermoInicial));

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoEncaminharParaDividaAtivaTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Encaminhar_Para_Dívida_Ativa_E_O_Processo_Teve_Passagem_Pela_Dìvida_Ativa_Anteriormente_A_Nova_Situação_Do_Processo_De_AI_Deve_Ser_Dívida_Ativa()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .Criar();
            processoAutoInfracao.DividasAtiva.Add(dividaAtiva);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA.Descricao()));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));
            _calculoDataTermoInicialDividaAtivaAIService.Setup(_ => _.CalcularDataTermoInicialDividaAtivaAI(It.IsAny<DateTime>())).Returns(processoAutoInfracao.ProcessoAIJulgamentoValido.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial().AddDays(DividaAtivaAI.QtdDiasDataTermoInicial));

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoEncaminharParaDividaAtivaTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.DÍVIDA_ATIVA, processoAutoInfracao.SituacaoValorID);
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Encaminhar_Para_Dívida_Ativa_E_O_Processo_Teve_Passagem_Pela_Dìvida_Ativa_Anteriormente_A_Nova_Situação_Da_Dívida_Ativa_Deve_Ser_Reanálise_Realizada()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComSituacao(ESituacaoDividaAtiva.DEVOLVIDO_PELA_DÍVIDA_ATIVA)
                .Criar();
            processoAutoInfracao.DividasAtiva.Add(dividaAtiva);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA.Descricao()));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));
            _calculoDataTermoInicialDividaAtivaAIService.Setup(_ => _.CalcularDataTermoInicialDividaAtivaAI(It.IsAny<DateTime>())).Returns(processoAutoInfracao.ProcessoAIJulgamentoValido.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial().AddDays(DividaAtivaAI.QtdDiasDataTermoInicial));

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoEncaminharParaDividaAtivaTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.REANÁLISE_REALIZADA, processoAutoInfracao.DividasAtiva.First().SituacaoValorID);
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Encaminhar_Para_Dívida_Ativa_E_O_Último_Julagemtno_Ativo_Não_Possua_Título_Financeiro_Ativo_E_O_Processo_Teve_Passagem_Pela_Dìvida_Ativa_Anteriormente_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .Criar();
            processoAutoInfracao.DividasAtiva.Add(dividaAtiva);
            processoAutoInfracao.ProcessoAIJulgamentoValido.Titulo.SituacaoValorID = ESituacaoTitulo.CANCELADO;
            processoAutoInfracao.ConfissoesDeDivida.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA.Descricao()));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));
            _calculoDataTermoInicialDividaAtivaAIService.Setup(_ => _.CalcularDataTermoInicialDividaAtivaAI(It.IsAny<DateTime>())).Returns(processoAutoInfracao.ProcessoAIJulgamentoValido.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial().AddDays(DividaAtivaAI.QtdDiasDataTermoInicial));

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoEncaminharParaDividaAtivaTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Encaminhar_Para_Dívida_Ativa_E_Possua_Termo_De_Confissão_De_Dívida_Sem_Parcela_Paga_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().Titulo = null;
            processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().TituloID = null;
            processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().TotalParcelaPaga = 0;
            processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.ToList().ForEach(p =>
            {
                p.ValorPago = 0;
                p.DataPagamento = null;
            });
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA.Descricao()));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));
            _calculoDataTermoInicialDividaAtivaAIService.Setup(_ => _.CalcularDataTermoInicialDividaAtivaAI(It.IsAny<DateTime>())).Returns(processoAutoInfracao.ProcessoAIJulgamentoValido.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial().AddDays(DividaAtivaAI.QtdDiasDataTermoInicial));

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoEncaminharParaDividaAtivaTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Encaminhar_Para_Dívida_Ativa_E_Possua_Termo_De_Confissão_De_Dívida_Com_Parcela_Paga_E_Sem_Parcela_Vencida_À_Mais_De_Um_Dia_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().Titulo = null;
            processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().TituloID = null;
            processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().TotalParcelaPaga = 1;
            processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Where(p => p.Numero > 1).ToList().ForEach(p => p.DataVencimento = Today.AddDays(-1));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA.Descricao()));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));
            _calculoDataTermoInicialDividaAtivaAIService.Setup(_ => _.CalcularDataTermoInicialDividaAtivaAI(It.IsAny<DateTime>())).Returns(processoAutoInfracao.ProcessoAIJulgamentoValido.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial().AddDays(DividaAtivaAI.QtdDiasDataTermoInicial));

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoEncaminharParaDividaAtivaTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Encaminhar_Para_Dívida_Ativa_O_Campo_AcaoValorID_Do_Último_Histórico_Do_ProcessoAdm_Deve_Ser_Tramitado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA.Descricao()));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));
            _calculoDataTermoInicialDividaAtivaAIService.Setup(_ => _.CalcularDataTermoInicialDividaAtivaAI(It.IsAny<DateTime>())).Returns(processoAutoInfracao.ProcessoAIJulgamentoValido.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial().AddDays(DividaAtivaAI.QtdDiasDataTermoInicial));

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoEncaminharParaDividaAtivaTela(), _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.ProcessoAdministrativo.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.AcaoValorID, EAcaoProcessoAdministrativo.Tramitar);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Encaminhar_Para_Dívida_Ativa_A_Última_Ação_Do_Processo_Administrativo_Deve_Ser_Tramitado_E_A_Área_Atual_Deve_Ser_O_Setor_Da_Dívida_Ativa()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA.Descricao()));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitado(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.ÁREA_DE_DÍVIDA_ATIVA));
            _calculoDataTermoInicialDividaAtivaAIService.Setup(_ => _.CalcularDataTermoInicialDividaAtivaAI(It.IsAny<DateTime>())).Returns(processoAutoInfracao.ProcessoAIJulgamentoValido.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial().AddDays(DividaAtivaAI.QtdDiasDataTermoInicial));

            processoAutoInfracao = _service.AtualizarSituacao(ProcessoAutoInfracaoEncaminharParaDividaAtivaTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoProcessoAdministrativo.Tramitar, processoAutoInfracao.ProcessoAdministrativo.UltimaAcaoValorID);
            Assert.AreEqual(EArea.ÁREA_DE_DÍVIDA_ATIVA, (EArea)processoAutoInfracao.ProcessoAdministrativo.AreaAtualID);
        }

        private ProcessoAutoInfracao ProcessoAutoInfracaoEncaminharParaDividaAtivaTela()
        {
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .Criar();
        }
    }
}