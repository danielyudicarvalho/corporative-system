namespace Test.Logic.Modules.Service.Financeiro.DividaAtiva.TermoConfissao
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Financeiro;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.Services.Financeiro.DividaAtiva.TermoConfissao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    [TestFixture]
    public class GerarTituloDividaAtivaTermoConfissaoTest
    {
        private readonly Mock<ITituloFinanceiroRepository> _repository;
        private readonly IGerarTituloDividaAtivaTermoConfissaoService _service;
        private readonly Mock<ICriterioCobrancaRepository> _criterioRepository;
        private readonly Mock<IFeriadoRepository> _feriadoRepository;
        private decimal _valorInicial = 1500;
        private int _quantidaeParcelas = 3;
        private readonly UsuarioLogado _usuarioLogado;

        public GerarTituloDividaAtivaTermoConfissaoTest()
        {
            _usuarioLogado = new UsuarioLogado
            {
                CPF = "31061756211",
                Email = "teste@teste.com.br",
                Nome = "João",
                GrupoAcessoID = (int)EGrupoAcesso.CREA,
                UsuarioID = 33,
                PessoaID = 36,
                PessoaAreas = new List<PessoaArea>
                {
                    new PessoaArea
                    {
                        AreaID = 10,
                        PessoaID = 36
                    }
                }
            };
            _feriadoRepository = new Mock<IFeriadoRepository>();
            _feriadoRepository.Setup(x => x.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(DateTime.Today.AddMonths(1));
            _feriadoRepository.Setup(x => x.ObterDiaUtilAnterior(It.IsAny<DateTime>())).Returns(DateTime.Today.AddMonths(1).AddDays(-1));
            _criterioRepository = new Mock<ICriterioCobrancaRepository>();
            _repository = new Mock<ITituloFinanceiroRepository>();
            _service = new GerarTituloDividaAtivaTermoConfissaoService(_repository.Object, _criterioRepository.Object, _feriadoRepository.Object);
        }

        [Test]
        public void Ao_Gerar_Titulo_Do_Termo_Confissao_Da_Dívida_Ativa_E_Não_For_Possível_Obter_O_Critério_Cobranca_Retornar_Quebra_De_Regra()
        {
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()));

            var titulo = _service.Gerar(_valorInicial, _quantidaeParcelas,DateTime.Today, EFaseDividaAtiva.Administrativa, ETipoProcessoDividaAtiva.Anuidade, PessoaTeste(), _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Titulo_Do_Termo_Confissao_Da_Dívida_Ativa_E_O_Critério_Não_Possuir_Acrescimo_DeJuros_Retornar_Quebra_De_Regra()
        {
            var criterio = CriterioTeste(ETipoPessoa.FÍSICA);
            criterio.AcrescimosDecrescimos.Remove(criterio.AcrescimosDecrescimos.First(x => x.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Juros));
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterio);

            var titulo = _service.Gerar(_valorInicial, _quantidaeParcelas,DateTime.Today, EFaseDividaAtiva.Administrativa, ETipoProcessoDividaAtiva.Anuidade, PessoaTeste(), _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Titulo_Do_Termo_Confissao_Da_Dívida_Ativa_E_O_Critério_Não_Possuir_Acrescimo_Multa_Retornar_Quebra_De_Regra()
        {
            var criterio = CriterioTeste(ETipoPessoa.FÍSICA);
            criterio.AcrescimosDecrescimos.Remove(criterio.AcrescimosDecrescimos.First(x => x.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Multa));
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterio);

            var titulo = _service.Gerar(_valorInicial, _quantidaeParcelas,DateTime.Today, EFaseDividaAtiva.Administrativa, ETipoProcessoDividaAtiva.Anuidade, PessoaTeste(), _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Titulo_Do_Termo_Confissao_Da_Dívida_Ativa_E_A_Quantidade_De_Paracelas_For_Inferior_Ao_Minimo_Retornar_Quebra_De_Regra()
        {
            var criterio = CriterioTeste(ETipoPessoa.FÍSICA);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterio);
            var qtd = (int)ELimiteParcelaConfissaoDivida.Mínimo - 1;

            var titulo = _service.Gerar(_valorInicial, qtd,DateTime.Today, EFaseDividaAtiva.Administrativa, ETipoProcessoDividaAtiva.Anuidade, PessoaTeste(), _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Titulo_Do_Termo_Confissao_Da_Dívida_Ativa_E_A_Quantidade_De_Paracelas_For_Maior_Que_O_Maximo_Do_Critério_Retornar_Quebra_De_Regra()
        {
            var criterio = CriterioTeste(ETipoPessoa.FÍSICA);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterio);
            var qtd = criterio.QuantidadeMaximaParcelamento + 1;

            var titulo = _service.Gerar(_valorInicial, qtd,DateTime.Today, EFaseDividaAtiva.Administrativa, ETipoProcessoDividaAtiva.Anuidade, PessoaTeste(), _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Titulo_Do_Termo_Confissao_Da_Dívida_Ativa_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var criterio = CriterioTeste(ETipoPessoa.FÍSICA);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterio);

            var titulo = _service.Gerar(_valorInicial, _quantidaeParcelas,DateTime.Today, EFaseDividaAtiva.Administrativa, ETipoProcessoDividaAtiva.Anuidade, PessoaTeste(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Titulo_Do_Termo_Confissao_Da_Dívida_Ativa_O_Valor_Do_Titulo_Deve_Ser_Igual_A_Somatorioa_Das_Guias()
        {
            var criterio = CriterioTeste(ETipoPessoa.FÍSICA);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterio);

            var titulo = _service.Gerar(_valorInicial, _quantidaeParcelas,DateTime.Today, EFaseDividaAtiva.Administrativa, ETipoProcessoDividaAtiva.Anuidade, PessoaTeste(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(titulo.Valor, titulo.Guias.Sum(x => x.Valor));
        }

        [Test]
        public void Ao_Gerar_Titulo_Do_Termo_Confissao_Da_Dívida_Ativa_Todas_As_Guias_Devem_Estar_Ativas()
        {
            var criterio = CriterioTeste(ETipoPessoa.FÍSICA);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterio);

            var titulo = _service.Gerar(_valorInicial, _quantidaeParcelas,DateTime.Today, EFaseDividaAtiva.Administrativa, ETipoProcessoDividaAtiva.Anuidade, PessoaTeste(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(x => x.SituacaoValorID == ESituacaoGuia.ATIVO));
        }

        [Test]
        public void Ao_Gerar_Titulo_Do_Termo_Confissao_Da_Dívida_Ativa_Para_Cada_Parcela_As_Mesmas_Devem_Possuir_Apenas_Uma_Guia_Ativa()
        {
            var criterio = CriterioTeste(ETipoPessoa.FÍSICA);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterio);

            var titulo = _service.Gerar(_valorInicial, _quantidaeParcelas,DateTime.Today, EFaseDividaAtiva.Administrativa, ETipoProcessoDividaAtiva.Anuidade, PessoaTeste(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(x => x.SituacaoValorID == ESituacaoGuia.ATIVO));

            for (var i = 2; i <= titulo.Guias.Max(x => x.NumeroParcela); i++)
            {
                Assert.AreEqual(1, titulo.Guias.Count(x => x.NumeroParcela == i));
            }
        }


        [Test]
        public void Ao_Gerar_Titulo_Do_Termo_Confissao_Da_Dívida_Ativa_A_Somatoria_Des_Guias_Deve_Corresponder_Ao_Valor_Informado()
        {
            var criterio = CriterioTeste(ETipoPessoa.FÍSICA);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterio);

            var titulo = _service.Gerar(_valorInicial, _quantidaeParcelas,DateTime.Today, EFaseDividaAtiva.Administrativa, ETipoProcessoDividaAtiva.Anuidade, PessoaTeste(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(x => x.SituacaoValorID == ESituacaoGuia.ATIVO));

            Assert.AreEqual(_valorInicial,titulo.GuiasAtivas.Sum(x=>x.Valor));

           
        }


        private CriterioCobranca CriterioTeste(ETipoPessoa tipoPessoa)
        {
            var ano = DateTime.Today.Year;
            var dataInicial = new DateTime(ano, 1, 1);
            var dataFinal = new DateTime(ano, 12, 31);

            var contaCredito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("123456")
                .ComPlanoContasContabilID(1)
                .ComCodigoResumido("123")
                .ComNomeConta("Conta Crédito")
                .Criar();
            var contaDebito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("12345678")
                .ComPlanoContasContabilID(10)
                .ComCodigoResumido("1234")
                .ComNomeConta("Conta Débito")
                .Criar();
            var grupoParticionamento = GrupoParticionamentoBuilder
                .CriarUmNovoGrupoParticionamento()
                .ComNome("Grupo Particionamento")
                .ComGrupoParticionamentoID(1)
                .Criar();
            var naturezaFinanceira = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(1)
                .ComCreditoPlanoContasContabil(contaCredito)
                .ComDebitoPlanoContasContabil(contaDebito)
                .ComCreditoPlanoContasContabilOrcamentario(contaCredito)
                .ComDebitoPlanoContasContabilOrcamentario(contaDebito)
                .ComSituacao(ESituacao.ATIVO)
                .ComNaturezaFinanceira(ENaturezaFinanceiraValor.Receita)
                .ComGrupoParticionamento(grupoParticionamento)
                .Criar();
            var criterioMulta = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(4)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(ano)
                .ComTipoCriterioCobranca(tipoPessoa == ETipoPessoa.FÍSICA ? ETipoCriterioCobranca.MULTA_DE_2_____MULTA_p___termo_de_confissão_de_dívida______PF_____tributária_________ : ETipoCriterioCobranca.MULTA_DE_2_____MULTA_p___termo_de_confissão_de_dívida______PJ_____tributária_________)
                .Criar();
            var criterioJurus = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(6)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(ano)
                .ComTipoCriterioCobranca(tipoPessoa == ETipoPessoa.FÍSICA ? ETipoCriterioCobranca.Juros_De_Mora_Sobre_Multas_De_Infrações_PF : ETipoCriterioCobranca.Juros_De_Mora_Sobre_Multas_De_Infrações_PJ)
                .Criar();
            var acrescimoDecrescimoMulta = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(dataFinal)
                .ComDataInicio(dataInicial)
                .ComPorcentagem(2)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComCriterio(criterioMulta)
                .Criar();
            var acrescimoDecrescimoJuros = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(dataFinal)
                .ComDataInicio(dataInicial)
                .ComPorcentagem(1)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComCriterio(criterioJurus)
                .Criar();

            var tipoCriterio = tipoPessoa == ETipoPessoa.FÍSICA
                ? ETipoCriterioCobrancaDividaAtivaFaseAdministrativa
                    .Termo_de_Confissão_Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________
                : ETipoCriterioCobrancaDividaAtivaFaseAdministrativa
                    .Termo_de_Confissão_Dívida_Ativa_em_Fase_Administrativa_PJ_Tributária_____Anuidades_________;

            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)tipoCriterio)
                .ComDescricao(tipoCriterio.Descricao())
                .ComTipoPessoa(tipoPessoa)
                .Criar();

            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(ano)
                .ComQuantidadeDiasAVencer(15)
                .ComQuantidadeMaximaParcelamento(12)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoMulta)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoJuros)
                .Criar();

            acrescimoDecrescimoJuros.CriterioCobranca = criterioCobranca;
            acrescimoDecrescimoJuros.CriterioCobrancaID = criterioCobranca.CriterioCobrancaID;
            acrescimoDecrescimoMulta.CriterioCobranca = criterioCobranca;
            acrescimoDecrescimoMulta.CriterioCobrancaID = criterioCobranca.CriterioCobrancaID;
            return criterioCobranca;
        }
        private Pessoa PessoaTeste()
        {
            var pessoa = PessoaBuilder.CriarUmaNovaPessoa()
                .ComCpfCnpj("71537484150")
                .ComNome("Teste")
                .ComPessoaID(5)
                .Criar();

            return PessoaFisicaBuilder.CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
        }
    }
}