namespace Test.Logic.Modules.Domain.Processo.AutoInfracao.Distribuir
{
    using System;
    using System.Linq;
    using NUnit.Framework;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao;
    using Builders.Administracao;
    using Test.Logic.Builders.Processo.Administrativo;
    using Test.Logic.Builders.Processo.AutoInfracao;
    using Test.Logic.Builders.Processo.AutoInfracao.Distribuir;

    [TestFixture]
    public partial class ProcessoAIDistribuicaoLoteConselheiroTest
    {
        [Test]
        public void Ao_AtribuirProcesso_E_O_Processoa_Ja_Estiver_Atribuido_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ObterConselheiroValido();

            var processo = ObterProcessoValido();
            processo.ProcessoAIDistribuicaoLoteProfissionalID = 5;

            conselheiro.AtribuirProcesso(processo);
            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_AtribuirProcesso_Para_Relato_E_Mesmo_Estiver_Na_Segunda_Instancio_E_O_Conselheior_Eh_Da_Camara_Da_Primeira_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ObterConselheiroValido();

            var processo = ObterProcessoValido();

            var processoSegundaInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Segunda Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                .ComProcessoAIInstanciaJulgadoraID(10)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            var processoAIJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Segunda_Instância)
                .ComProcessoAIInstanciaJulgadora(processoSegundaInstancia)
                .ComProcessoAIJulgamentoID(10)
                .ComProcessoAutoInfracao(processo.ProcessoAutoInfracao)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();

            processo.ProcessoAutoInfracao.Julgamentos.Add(processoAIJulgamento);
            processo.ProcessoAutoInfracao.ProcessoAIJulgamentoValido = processoAIJulgamento;
            processo.ProcessoAutoInfracao.ProcessoAIJulgamentoValidoID = processoAIJulgamento.ProcessoAIJulgamentoID;

            conselheiro.AtribuirProcesso(processo);
            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_AtribuirProcesso_Para_Analise_Tecnica_E_O_Mesmo_Estiver_Na_Segunda_Instancio_E_O_Analista_Emitiu_O_Parecer_Na_Primeira_Instrancia_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ObterConselheiroValido();

            var processo = ObterProcessoValido();
            processo.DistribuicaoEmLote.TipoDistribuicaoValorID = ETipoDistribuicao.Instrução_técnica;

            processo.ProcessoAutoInfracao.Julgamentos.First().InstrucaoTecnica =
                ProcessoAIJulgamentoInstrucaoTecnicaBuilder.CriarUmaNovaInstrucaoTecnica()
                    .ComAnalistaTecnico(conselheiro.Conselheiro)
                    .ComDocumento(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                        .ComTexto("texto")
                        .Criar())
                    .ComDataConclusao(DateTime.Now)
                    .Criar();

            var processoSegundaInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Segunda Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                .ComProcessoAIInstanciaJulgadoraID(10)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            var processoAIJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Segunda_Instância)
                .ComProcessoAIInstanciaJulgadora(processoSegundaInstancia)
                .ComProcessoAIJulgamentoID(10)
                .ComProcessoAutoInfracao(processo.ProcessoAutoInfracao)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();

            processo.ProcessoAutoInfracao.Julgamentos.Add(processoAIJulgamento);
            processo.ProcessoAutoInfracao.ProcessoAIJulgamentoValido = processoAIJulgamento;
            processo.ProcessoAutoInfracao.ProcessoAIJulgamentoValidoID = processoAIJulgamento.ProcessoAIJulgamentoID;

            conselheiro.AtribuirProcesso(processo);
            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_AtribuirProcesso_Para_Relato_E_O_ProcessoAI_Esteja_IMPEDIMENTO_OU_SUSPEIÇÃO_Pelo_Proprio_Conselheiro_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ObterConselheiroValido();

            var processo = ObterProcessoValido();

            processo.ProcessoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.IMPEDIMENTO_OU_SUSPEIÇÃO;

            processo.ProcessoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator =
                ProcessoAIJulgamentoRelatorBuilder.CriarUmNovoProcessoAIJulgamentoRelator()
                    .ComRelatorPessoaID(conselheiro.ConselheiroPessoaID).Criar();
            conselheiro.AtribuirProcesso(processo);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_AtribuirProcesso_Para_Analise_Tecnica_E_O_ProcessoAI_Esteja_IMPEDIMENTO_OU_SUSPEIÇÃO_Pelo_Proprio_Analista_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ObterConselheiroValido();

            var processo = ObterProcessoValido();

            processo.DistribuicaoEmLote.TipoDistribuicaoValorID = ETipoDistribuicao.Instrução_técnica;

            processo.ProcessoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica =
                ProcessoAIJulgamentoInstrucaoTecnicaBuilder.CriarUmaNovaInstrucaoTecnica()
                    .ComAnalistaTecnico(conselheiro.Conselheiro)
                    
                    .Criar();

            processo.ProcessoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.IMPEDIMENTO_OU_SUSPEIÇÃO;

            conselheiro.AtribuirProcesso(processo);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_AtribuirProcesso_E_O_Processo_Que_Satisfaca_Todas_Regras_Do_Negocioa_Retornar_Sucesso()
        {
            var conselheiro = ObterConselheiroValido();

            var processo = ObterProcessoValido();
            conselheiro.AtribuirProcesso(processo);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.ProcessosDistribuicao.Any());
            Assert.AreEqual(conselheiro,processo.ProfissionalDistribuicao);
        }
        private ProcessoAIDistribuicaoLoteProcesso ObterProcessoValido()
        {
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.Descricao())
                .ComAreaID((int)EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA)
                .Criar();

            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(9)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Interessado")
                .ComCpfCnpj("09874081511")
                .ComEmail("interessado@gmail.com")
                .ComPessoaID(9)
                .Criar();

            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(9)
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
                .ComProcessoAIInstanciaJulgadoraID(9)
                .ComArea(areaAtual)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            var processoAutoInfracao = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(9)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.JULGADO)
                .Criar();

            var processoAIJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComProcessoAIInstanciaJulgadora(processoPrimeiraInstancia)
                .ComProcessoAIJulgamentoID(9)
                .ComProcessoAutoInfracao(processoAutoInfracao)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();

            processoAutoInfracao.Julgamentos.Add(processoAIJulgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = processoAIJulgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = processoAIJulgamento.ProcessoAIJulgamentoID;
            var processo =ProcessoAIDistribuicaoLoteProcessoBuilder.CriarUmNovoProcesso()
                .ComSituacaoValorID(ESituacaoProcessoAIDistribuicaoLoteProcesso.ATIVO)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro()
                .ComProcessoAutoInfracao(processoAutoInfracao)
                .Criar();

            processo.DistribuicaoEmLote = ProcessoAIDistribuicaoLoteBuilder.CriarUmaNovaDistribuicaoLote()
                .ComTipoDistribuicao(ETipoDistribuicao.Relato).Criar();

            return processo;
        }
    }
}
