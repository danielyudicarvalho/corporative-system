using System;

namespace Test.Logic.Modules.Service.Processo.AutoInfracao.Distribuir
{
    using Builders.Administracao;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using Builders.Processo.AutoInfracao.Distribuir;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.AutoInfracao;
    using global::Domain.Logic.Services.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;

    [TestFixture]
    public class DistribuirEmLoteProcessoAITest : BaseServiceTest
    {
        private IDistribuirEmLoteProcessoAIService service;
        private readonly Mock<IProcessoAIDistribuicaoLoteRepository> repository;
        private readonly Mock<IProcessoAutoInfracaoRepository> processoAutoInfracaoRepository;
        private readonly Mock<IProfissionalSistemaRepository> profissionalSistemaRepository;
        private readonly Mock<IProcessoAIInstanciaJulgadoraRepository> instanciaJulgadoraRepository;
        private readonly Mock<IProcessoAutoInfracaoService> processoaIAService;

        public DistribuirEmLoteProcessoAITest()
        {
            repository = new Mock<IProcessoAIDistribuicaoLoteRepository>();

            processoAutoInfracaoRepository = new Mock<IProcessoAutoInfracaoRepository>();
            profissionalSistemaRepository = new Mock<IProfissionalSistemaRepository>();
            instanciaJulgadoraRepository = new Mock<IProcessoAIInstanciaJulgadoraRepository>();
            processoaIAService = new Mock<IProcessoAutoInfracaoService>();

            processoaIAService.Setup(x => x.Distribuir(It.IsAny<int>(), It.IsAny<ProcessoAIJulgamentoRelator>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAutoInfracaoBuilder.CriarUmNovoProcessoAutoInfracao().Criar);
            processoaIAService.Setup(x => x.DistribuirInstrucaoTecnica(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAutoInfracaoBuilder.CriarUmNovoProcessoAutoInfracao().Criar);
            repository.Setup(x => x.Inserir(It.IsAny<ProcessoAIDistribuicaoLote>())).Returns(true);
            repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAIDistribuicaoLote>())).Returns(true);

            service = new DistribuirEmLoteProcessoAIService(repository.Object, processoAutoInfracaoRepository.Object, profissionalSistemaRepository.Object, instanciaJulgadoraRepository.Object, processoaIAService.Object);
        }

        [Test]
        public void Ao_Gerar_O_Lote_Para_Distribuicao_E_Não_For_Possível_Obter_A_Instancia_Julgadora_Retornar_Quebra_De_Regra()
        {
            instanciaJulgadoraRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));
            repository.Setup(x => x.ExisteDistribuicaoAguardandoProcessamento(It.IsAny<ETipoDistribuicao>(), It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<int?>(), It.IsAny<int>())).Returns(true);

            var lote = service.GerarLote(ObterParametrosTela(), _usuarioLogado);

            Assert.False(lote.EhValido, lote.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_O_Lote_Para_Distribuicao_E_A_Instancia_Julgadora_For_CONFEA_Retornar_Quebra_De_Regra()
        {
            instanciaJulgadoraRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAIInstanciaJulgadoraBuilder.CriarUmNovoProcessoAIInstanciaJulgadora().ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA).Criar());
            repository.Setup(x => x.ExisteDistribuicaoAguardandoProcessamento(It.IsAny<ETipoDistribuicao>(), It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<int?>(), It.IsAny<int>())).Returns(true);

            var lote = service.GerarLote(ObterParametrosTela(), _usuarioLogado);

            Assert.False(lote.EhValido, lote.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_O_Lote_Para_Distribuicao_E_Existir_Um_Lote_Aguardando_Processamento_Com_Os_Mesmos_Parametros_Para_Outro_Usuario_Retornar_Quebra_De_Regra()
        {
            instanciaJulgadoraRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));
            repository.Setup(x => x.ExisteDistribuicaoAguardandoProcessamento(It.IsAny<ETipoDistribuicao>(), It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<int?>(), It.IsAny<int>())).Returns(true);

            var lote = service.GerarLote(ObterParametrosTela(), _usuarioLogado);

            Assert.False(lote.EhValido, lote.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_O_Lote_Para_Distribuicao_Do_Tipo_Relato_E_Não_Existir_Processos_Para_O_Filtro_Retornar_Quebra_De_Regra()
        {
            instanciaJulgadoraRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));
            repository.Setup(x => x.ExisteDistribuicaoAguardandoProcessamento(It.IsAny<ETipoDistribuicao>(), It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<int?>(), It.IsAny<int>())).Returns(false);
            processoAutoInfracaoRepository.Setup(x => x.ObterProcessosParaDistribuicaoEmLote(It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<EBoleano>(), It.IsAny<ETipoProcessoAutoInfracao?>(), It.IsAny<int?>())).Returns(Enumerable.Empty<ProcessoAutoInfracao>().AsQueryable);

            var lote = service.GerarLote(ObterParametrosTela(), _usuarioLogado);

            Assert.False(lote.EhValido, lote.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_O_Lote_Para_Distribuicao_Do_Tipo_Analise_Tecnica_E_Não_Existir_Processos_Para_O_Filtro_Retornar_Quebra_De_Regra()
        {
            instanciaJulgadoraRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));
            repository.Setup(x => x.ExisteDistribuicaoAguardandoProcessamento(It.IsAny<ETipoDistribuicao>(), It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<int?>(), It.IsAny<int>())).Returns(false);
            processoAutoInfracaoRepository.Setup(x => x.ObterProcessosParaInstrucaoTecnicaEmLote(It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<ETipoProcessoAutoInfracao?>(), It.IsAny<int?>())).Returns(Enumerable.Empty<ProcessoAutoInfracao>().AsQueryable);
            var parametros = ObterParametrosTela();
            parametros.TipoDistribuicaoValorID = ETipoDistribuicao.Instrução_técnica;

            var lote = service.GerarLote(parametros, _usuarioLogado);

            Assert.False(lote.EhValido, lote.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_O_Lote_Para_Distribuicao_De_Relato_E_Não_Existir_Conselheiro_Para_A_Instancia_Julgadora_Retornar_Quebra_De_Regra()
        {
            instanciaJulgadoraRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));
            repository.Setup(x => x.ExisteDistribuicaoAguardandoProcessamento(It.IsAny<ETipoDistribuicao>(), It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<int?>(), It.IsAny<int>())).Returns(false);
            processoAutoInfracaoRepository.Setup(x => x.ObterProcessosParaDistribuicaoEmLote(It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<EBoleano>(), It.IsAny<ETipoProcessoAutoInfracao?>(), It.IsAny<int?>())).Returns(ObterProcessosParaDistribuicao().AsQueryable);
            profissionalSistemaRepository.Setup(x => x.ObterProfissionaisQuePodemRelatarPelaInstanciaJulgadoraExcetoProfissionalPessoaID(It.IsAny<int>(), It.IsAny<int>())).Returns(Enumerable.Empty<ProfissionalSistema>().AsQueryable);

            var lote = service.GerarLote(ObterParametrosTela(), _usuarioLogado);

            Assert.False(lote.EhValido, lote.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_O_Lote_Para_Distribuicao_De_Analise_Tecnica_E_Não_Existir_Analista_Para_A_Instancia_Julgadora_Retornar_Quebra_De_Regra()
        {
            instanciaJulgadoraRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));
            repository.Setup(x => x.ExisteDistribuicaoAguardandoProcessamento(It.IsAny<ETipoDistribuicao>(), It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<int?>(), It.IsAny<int>())).Returns(false);
            processoAutoInfracaoRepository.Setup(x => x.ObterProcessosParaDistribuicaoEmLote(It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<EBoleano>(), It.IsAny<ETipoProcessoAutoInfracao?>(), It.IsAny<int?>())).Returns(ObterProcessosParaDistribuicao().AsQueryable);
            profissionalSistemaRepository.Setup(x => x.ObterAnalistasTecnicosQuePodemRelatarInstrucaoTecnicaPelaInstanciaJulgadoraExcetoProfissionalPessoaID(It.IsAny<int>(), It.IsAny<int>())).Returns(Enumerable.Empty<ProfissionalSistema>().AsQueryable);
            var parametros = ObterParametrosTela();
            parametros.TipoDistribuicaoValorID = ETipoDistribuicao.Instrução_técnica;

            var lote = service.GerarLote(parametros, _usuarioLogado);

            Assert.False(lote.EhValido, lote.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_O_Lote_Para_Distribuicao_Do_Tipo_Relato_Que_Satisfaca_Todas_As_Regras_Do_Negocio()
        {
            instanciaJulgadoraRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));
            repository.Setup(x => x.ExisteDistribuicaoAguardandoProcessamento(It.IsAny<ETipoDistribuicao>(), It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<int?>(), It.IsAny<int>())).Returns(false);
            processoAutoInfracaoRepository.Setup(x => x.ObterProcessosParaDistribuicaoEmLote(It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<EBoleano>(), It.IsAny<ETipoProcessoAutoInfracao?>(), It.IsAny<int?>())).Returns(ObterProcessosParaDistribuicao().AsQueryable);
            profissionalSistemaRepository.Setup(x => x.ObterProfissionaisQuePodemRelatarPelaInstanciaJulgadoraExcetoProfissionalPessoaID(It.IsAny<int>(), It.IsAny<int>())).Returns(ObterConselheirosParaDistribuicao().AsQueryable);

            var lote = service.GerarLote(ObterParametrosTela(), _usuarioLogado);

            Assert.True(lote.EhValido, lote.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_O_Lote_Para_Distribuicao_Do_Tipo_Analise_Tecnica_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            instanciaJulgadoraRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));
            repository.Setup(x => x.ExisteDistribuicaoAguardandoProcessamento(It.IsAny<ETipoDistribuicao>(), It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<int?>(), It.IsAny<int>())).Returns(false);
            processoAutoInfracaoRepository.Setup(x => x.ObterProcessosParaInstrucaoTecnicaEmLote(It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<ETipoProcessoAutoInfracao?>(), It.IsAny<int?>())).Returns(ObterProcessosParaDistribuicao().AsQueryable);
            profissionalSistemaRepository.Setup(x => x.ObterAnalistasTecnicosQuePodemRelatarInstrucaoTecnicaPelaInstanciaJulgadoraExcetoProfissionalPessoaID(It.IsAny<int>(), It.IsAny<int>())).Returns(ObterAnalistasTecnicosParaDistribuicao().AsQueryable);
            var parametros = ObterParametrosTela();
            parametros.TipoDistribuicaoValorID = ETipoDistribuicao.Instrução_técnica;

            var lote = service.GerarLote(parametros, _usuarioLogado);

            Assert.True(lote.EhValido, lote.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_O_Lote_Para_Distribuicao_O_Mesmo_Deve_Possuir_Processo_Ativos()
        {
            instanciaJulgadoraRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));
            repository.Setup(x => x.ExisteDistribuicaoAguardandoProcessamento(It.IsAny<ETipoDistribuicao>(), It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<int?>(), It.IsAny<int>())).Returns(false);
            processoAutoInfracaoRepository.Setup(x => x.ObterProcessosParaDistribuicaoEmLote(It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<EBoleano>(), It.IsAny<ETipoProcessoAutoInfracao?>(), It.IsAny<int?>())).Returns(ObterProcessosParaDistribuicao().AsQueryable);
            profissionalSistemaRepository.Setup(x => x.ObterProfissionaisQuePodemRelatarPelaInstanciaJulgadoraExcetoProfissionalPessoaID(It.IsAny<int>(), It.IsAny<int>())).Returns(ObterConselheirosParaDistribuicao().AsQueryable);

            var lote = service.GerarLote(ObterParametrosTela(), _usuarioLogado);

            Assert.True(lote.EhValido, lote.ObterMensagensPorExtenso());
            Assert.True(lote.ProcessosAtivos.Any());
        }

        [Test]
        public void Ao_Gerar_O_Lote_Para_Distribuicao_Os_Processos_De_Auto_Devem_Estar_Bloqueados_Para_O_Usuario_Da_Geracao()
        {
            instanciaJulgadoraRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));
            repository.Setup(x => x.ExisteDistribuicaoAguardandoProcessamento(It.IsAny<ETipoDistribuicao>(), It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<int?>(), It.IsAny<int>())).Returns(false);
            processoAutoInfracaoRepository.Setup(x => x.ObterProcessosParaDistribuicaoEmLote(It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<EBoleano>(), It.IsAny<ETipoProcessoAutoInfracao?>(), It.IsAny<int?>())).Returns(ObterProcessosParaDistribuicao().AsQueryable);
            profissionalSistemaRepository.Setup(x => x.ObterProfissionaisQuePodemRelatarPelaInstanciaJulgadoraExcetoProfissionalPessoaID(It.IsAny<int>(), It.IsAny<int>())).Returns(ObterConselheirosParaDistribuicao().AsQueryable);

            var lote = service.GerarLote(ObterParametrosTela(), _usuarioLogado);

            Assert.True(lote.EhValido, lote.ObterMensagensPorExtenso());
            Assert.True(lote.ProcessosAtivos.All(x => x.ProcessoAutoInfracao.UsuarioBloqueioDistribuicaoID == _usuarioLogado.UsuarioID));
        }

        [Test]
        public void Ao_Gerar_O_Lote_Para_Distribuicao_O_Mesmo_Deve_Possuir_Conselheiros_Ativos()
        {
            instanciaJulgadoraRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));
            repository.Setup(x => x.ExisteDistribuicaoAguardandoProcessamento(It.IsAny<ETipoDistribuicao>(), It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<int?>(), It.IsAny<int>())).Returns(false);
            processoAutoInfracaoRepository.Setup(x => x.ObterProcessosParaDistribuicaoEmLote(It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<EBoleano>(), It.IsAny<ETipoProcessoAutoInfracao?>(), It.IsAny<int?>())).Returns(ObterProcessosParaDistribuicao().AsQueryable);
            profissionalSistemaRepository.Setup(x => x.ObterProfissionaisQuePodemRelatarPelaInstanciaJulgadoraExcetoProfissionalPessoaID(It.IsAny<int>(), It.IsAny<int>())).Returns(ObterConselheirosParaDistribuicao().AsQueryable);

            var lote = service.GerarLote(ObterParametrosTela(), _usuarioLogado);

            Assert.True(lote.EhValido, lote.ObterMensagensPorExtenso());
            Assert.True(lote.ProfissionaisAtivos.Any());
        }

        [Test]
        public void Ao_Gerar_O_Lote_Para_Distribuicao_A_Situação_Deve_Ser_Processada()
        {
            instanciaJulgadoraRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));
            repository.Setup(x => x.ExisteDistribuicaoAguardandoProcessamento(It.IsAny<ETipoDistribuicao>(), It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<int?>(), It.IsAny<int>())).Returns(false);
            processoAutoInfracaoRepository.Setup(x => x.ObterProcessosParaDistribuicaoEmLote(It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<EBoleano>(), It.IsAny<ETipoProcessoAutoInfracao?>(), It.IsAny<int?>())).Returns(ObterProcessosParaDistribuicao().AsQueryable);
            profissionalSistemaRepository.Setup(x => x.ObterProfissionaisQuePodemRelatarPelaInstanciaJulgadoraExcetoProfissionalPessoaID(It.IsAny<int>(), It.IsAny<int>())).Returns(ObterConselheirosParaDistribuicao().AsQueryable);

            var lote = service.GerarLote(ObterParametrosTela(), _usuarioLogado);

            Assert.True(lote.EhValido, lote.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAIDistribuicaoLote.PROCESSADA, lote.SituacaoValorID);
        }

        [Test]
        public void Ao_Gerar_O_Lote_Para_Distribuicao_Os_Processos_Do_Mesmo_Insteressado_Devem_Ser_Atribuidos_Para_O_Mesmo_Conselheiro()
        {
            instanciaJulgadoraRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));
            repository.Setup(x => x.ExisteDistribuicaoAguardandoProcessamento(It.IsAny<ETipoDistribuicao>(), It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<int?>(), It.IsAny<int>())).Returns(false);
            processoAutoInfracaoRepository.Setup(x => x.ObterProcessosParaDistribuicaoEmLote(It.IsAny<int>(), It.IsAny<ENivelInstanciaProcesso>(), It.IsAny<ESituacaoProcessoAutoInfracao>(), It.IsAny<EBoleano>(), It.IsAny<ETipoProcessoAutoInfracao?>(), It.IsAny<int?>())).Returns(ObterProcessosParaDistribuicao().AsQueryable);
            profissionalSistemaRepository.Setup(x => x.ObterProfissionaisQuePodemRelatarPelaInstanciaJulgadoraExcetoProfissionalPessoaID(It.IsAny<int>(), It.IsAny<int>())).Returns(ObterConselheirosParaDistribuicao().AsQueryable);

            var lote = service.GerarLote(ObterParametrosTela(), _usuarioLogado);

            Assert.True(lote.EhValido, lote.ObterMensagensPorExtenso());
            foreach (var grupo in lote.ProcessosAtivos.GroupBy(x => x.ProcessoAutoInfracao.ObterAutuado().CpfCnpj))
            {
                Assert.True(lote.ProfissionaisAtivos.Count(x => x.ProcessosDistribuicao.Any(pro => pro.ProcessoAutoInfracao.ProcessoAdministrativo.Interessados.Any(i => i.CpfCnpj.Equals(grupo.Key)))) == 1);
            }
        }

        private ProcessoAIDistribuicaoLote ObterParametrosTela()
        {
            return ProcessoAIDistribuicaoLoteBuilder
                .CriarUmaNovaDistribuicaoLote()
                .ComTipoDistribuicao(ETipoDistribuicao.Relato)
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComProcessoAIInstanciaJulgadoraID(15)
                .ComSituacaoProcessoAI(ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO)
                .ComTipoProcessoProcessoAI(ETipoProcessoAutoInfracao.Revel)
                .Criar();
        }
        private IList<ProcessoAutoInfracao> ObterProcessosParaDistribuicao()
        {
            return new List<ProcessoAutoInfracao>
            {
                MontarProcessoAutoInfracao("27083204000190",1),
                MontarProcessoAutoInfracao("59159522000183",2),
                MontarProcessoAutoInfracao("13522215605",3),
                MontarProcessoAutoInfracao("35143232830",4),
                MontarProcessoAutoInfracao("27083204000190",5),
                MontarProcessoAutoInfracao("35143232830",6)
            };
        }
        private ProcessoAutoInfracao MontarProcessoAutoInfracao(string cpfCnpjInterrecado, int id)
        {
            var instancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComAreaID((int)EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA)
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.Descricao())
                .ComAreaID((int)EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(id)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Interessado")
                .ComCpfCnpj(cpfCnpjInterrecado)
                .ComEmail("interessado@gmail.com")
                .ComPessoaID(id)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(id)
                .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComAreaAtual(areaAtual)
                .ComNumeroProtocolo("123456")
                .ComAreaOrigem(areaAtual)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .AdicionarInteressado(interessado)
                .Criar();
            var processoPrimeiraInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Primeira Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(id)
                .ComArea(areaAtual)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var processoAutoInfracao = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(id)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.JULGADO)
                .Criar();
            var processoAIJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComProcessoAIInstanciaJulgadora(processoPrimeiraInstancia)
                .ComProcessoAIJulgamentoID(id)
                .ComProcessoAutoInfracao(processoAutoInfracao)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();

            processoAutoInfracao.Julgamentos.Add(processoAIJulgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = processoAIJulgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = processoAIJulgamento.ProcessoAIJulgamentoID;
            return processoAutoInfracao;
        }



        private ProcessoAIInstanciaJulgadora ObterInstanciaJulgadora(ETipoInstanciaJulgadora tipo)
        {
            return ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComProcessoAIInstanciaJulgadoraID(15)
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoProcessoAIInstanciaJulgadora(tipo)
                .AdicionarCargo(CargoBuilder.CriarUmNovoCargo()
                    .ComCargoID(ECargo.CONSELHEIRO.ToInt16())
                    .Criar()
                ).Criar();
        }

        private IList<ProfissionalSistema> ObterConselheirosParaDistribuicao()
        {
            var lista = new List<ProfissionalSistema>
            {
                ProfissionalSistemaBuilder
                    .CriarUmNovoProfissional()
                    .ComPessoaID(1000 )
                    .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                    .ComNome("José")
                    .Criar(),
                ProfissionalSistemaBuilder
                    .CriarUmNovoProfissional()
                    .ComPessoaID(98)
                    .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                    .ComNome("Roberto")
                    .Criar(),
                ProfissionalSistemaBuilder
                    .CriarUmNovoProfissional()
                    .ComPessoaID(198)
                    .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                    .ComNome("Maria")
                    .Criar()
            };


            var area = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt16())
                .AdicionarCargo(CargoBuilder.CriarUmNovoCargo()
                    .ComCargoID(ECargo.CONSELHEIRO.ToInt16())
                    .Criar())
                    .AdicionarInstanciaJulgadora(ProcessoAIInstanciaJulgadoraBuilder
                        .CriarUmNovoProcessoAIInstanciaJulgadora()
                        .ComProcessoAIInstanciaJulgadoraID(15)
                        .ComSituacao(ESituacao.ATIVO)
                        .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                        .AdicionarCargo(CargoBuilder.CriarUmNovoCargo()
                            .ComCargoID(ECargo.CONSELHEIRO.ToInt16())
                            .Criar())
                    .Criar())
                .Criar();

           
            
            foreach (var profissional in lista)
            {
                profissional.PessoasAreas = new List<PessoaArea>
                {
                    PessoaAreaBuilder
                        .CriarUmaNovaPessoaArea()
                        .ComArea(area)
                        .ComCargoID((int) ECargo.CONSELHEIRO)
                        .ComPessoa(profissional)
                        .ComDataInicio(DateTime.Today.AddMonths(-8))
                        .ComDataPrevisaoTermino(DateTime.Today.AddHours(2))
                        .Criar()
                };
            }

            return lista;
        }
        private IList<ProfissionalSistema> ObterAnalistasTecnicosParaDistribuicao()
        {
            var lista = new List<ProfissionalSistema>
            {
                ProfissionalSistemaBuilder
                    .CriarUmNovoProfissional()
                    .ComPessoaID(1000 )
                    .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                    .ComNome("José")
                    .ComAutorizacaoParecerTecnico()
                    .Criar(),
                ProfissionalSistemaBuilder
                    .CriarUmNovoProfissional()
                    .ComPessoaID(98)
                    .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                    .ComNome("Roberto")
                    .ComAutorizacaoParecerTecnico()
                    .Criar(),
                ProfissionalSistemaBuilder
                    .CriarUmNovoProfissional()
                    .ComPessoaID(198)
                    .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                    .ComNome("Maria")
                    .ComAutorizacaoParecerTecnico()
                    .Criar()
            };


            var area = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt16())
                .AdicionarCargo(CargoBuilder.CriarUmNovoCargo()
                    .ComCargoID(ECargo.CONSELHEIRO.ToInt16())
                    .Criar())
                .AdicionarInstanciaJulgadora(ProcessoAIInstanciaJulgadoraBuilder
                    .CriarUmNovoProcessoAIInstanciaJulgadora()
                    .ComProcessoAIInstanciaJulgadoraID(15)
                    .ComSituacao(ESituacao.ATIVO)
                    .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                    .AdicionarCargo(CargoBuilder.CriarUmNovoCargo()
                        .ComCargoID(ECargo.CONSELHEIRO.ToInt16())
                        .Criar())
                    .Criar())
                .Criar();

            foreach (var profissional in lista)
            {
                profissional.PessoasAreas = new List<PessoaArea>
                {
                    PessoaAreaBuilder
                        .CriarUmaNovaPessoaArea()
                        .ComArea(area)
                        .ComCargoID((int) ECargo.CONSELHEIRO)
                        .ComPessoa(profissional)
                        .Criar()
                };
            }

            return lista;
        }
    }
}