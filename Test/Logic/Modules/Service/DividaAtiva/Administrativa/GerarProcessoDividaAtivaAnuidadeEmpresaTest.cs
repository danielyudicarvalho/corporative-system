namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa
{
    using Builders.Administracao;
    using Builders.Anuidade.Cobranca;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Processo.Administrativo;
    using FluentDateTime;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Anuidade.Cobranca;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using Test.Logic.Builders.Financeiro.Anuidade.Empresa;
    using Test.Logic.Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using static System.DateTime;

    [TestFixture]
    public partial class GerarProcessoDividaAtivaAnuidadeTest
    {
        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_Em_Que_A_Empresa_Tenha_Quitado_Ao_Menos_Um_Exercício_Em_Cobranca_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaEmpresaValida();
            foreach (var parcela in cobranca.EmpresaSistema.AnuidadesEmpresa.First().ParcelasAtivas)
            {
                parcela.DataPagamento = Today;
                parcela.ValorPago = 1;
            }
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_Em_Que_A_Empresa_Não_Possua_Anuidade_Ativa_Para_O_Exercício_Informado_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaEmpresaValida();
            cobranca.EmpresaSistema.AnuidadesEmpresa.First().SituacaoValorID = ESituacaoAnuidade.CANCELADA;
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_Em_Que_A_Empresa_Possua_Restrição_Decisão_Judicial_Impede_Inscrição_Cobrança_Em_Dívida_Ativa_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaEmpresaValida();
            var restricao = RestricaoBuilder
                .CriarUmaNovaRestricao()
                .ComDataFinal(Today.AddYears(1))
                .ComDataInicio(Today.AddYears(-1))
                .ComRestricaoID(10)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .ComTipoRestricao(ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa)
                .Criar();
            cobranca.EmpresaSistema.Restricoes.Add(restricao);
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_De_Empresa_A_Situação_Das_Guias_Sem_Pagamento_Deve_Ser_Cancelado()
        {
            var cobranca = AnuidadeCobrancaEmpresaValida();
            foreach (var anuidade in cobranca.EmpresaSistema.AnuidadesEmpresa)
            {
                anuidade.Titulo.Valor = 500;
                anuidade.Titulo.Saldo = 500;
            }
            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Anuidades.Any(x => x.AnuidadeEmpresa.Titulo.Guias.All(t => t.SituacaoValorID == ESituacaoGuia.CANCELADO)));
        }

        [Test]
        public void Ao_Gerar_Processo_De_Dívida_Ativa_De_Anuidade_Empresa_Parcelada_Que_Exista_Segunda_Via_Emitida_E_Nao_Pago_O_Valor_Inscrito_Nao_Deve_Contemplar_As_Guias_De_Segunda_Via()
        {
            var cobranca = AnuidadeCobrancaEmpresaValida();

            var anuidade = cobranca.EmpresaSistema.AnuidadesEmpresaValidas.First();

            anuidade.TotalParcelasPagas = 1;
            anuidade.TotalParcelas = 2;
            anuidade.Parcelas.First().DataPagamento = Today.AddHours(-5);
            anuidade.Parcelas.First().ValorPago = 300;
            anuidade.Parcelas.Add(AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComDataVencimento(new DateTime(anuidade.Ano, (int)EMes.FEVEREIRO, 1).LastDayOfMonth())
                .ComNumeroParcela(2)
                .ComAnuidadeEmpresaID(1)
                .ComAnuidadeEmpresaParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar());


            anuidade.Titulo = ObterTitulo2Via(cobranca.EmpresaSistema, anuidade.Ano);

            var valorEsperado = anuidade.Titulo.GuiasAtivas.Where(x => x.AcrescimoDecrescimo == null && !x.PossuiBaixaComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)).Sum(x => x.Valor);
            var valorTotal = anuidade.Titulo.GuiasAtivas.Where(x => x.AcrescimoDecrescimo == null).Sum(x => x.Valor);
            var valorpago = anuidade.Titulo.GuiasAtivas.Where(x => x.PossuiBaixaComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)).Sum(x => x.Valor);


            _anuidadeCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(cobranca);

            var dividaAtiva = _service.Gerar(cobranca.AnuidadeCobrancaID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Anuidades.Any(x => x.AnuidadeEmpresa.Titulo.Guias.All(t => t.SituacaoValorID == ESituacaoGuia.CANCELADO)));
            Assert.AreEqual(valorEsperado, dividaAtiva.Anuidades.First(x => x.Exercicio == anuidade.Ano).ValorDevido);
            Assert.AreEqual(valorTotal, dividaAtiva.Anuidades.First(x => x.Exercicio == anuidade.Ano).ValorOriginal);
            Assert.AreEqual(valorpago, dividaAtiva.Anuidades.First(x => x.Exercicio == anuidade.Ano).ValorPago);

        }


        private AnuidadeCobranca AnuidadeCobrancaEmpresaValida()
        {
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComCpfCnpj("57987653772")
                .ComNome("Profissional")
                .ComPessoaID(105)
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro(Today)
                .ComPessoaID(5)
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(interessado.PessoaID ?? 0)
                .ComNome(interessado.Nome)
                .ComCnpj(interessado.CpfCnpj)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComDuasAnuidadesEmAberto(500, Today.Year - 1)
                .ComCapitalSocial(1000)
                .ÉMatriz()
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
                .ComServico(new Servico { ServicoID = (int)EServico.Processo_de_Cobrança_de_Anuidade, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                .ComAreaAtual(areaAtual)
                .ComAreaOrigem(areaAtual)
                .AdicionarInteressado(interessado)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .ComAtribuidoAoUsuario(atribuidoAoUsuario)
                .ComUsuarioRecebimentoAtual(atribuidoAoUsuario)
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
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .ComEmpresaSistema(empresaSistema)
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