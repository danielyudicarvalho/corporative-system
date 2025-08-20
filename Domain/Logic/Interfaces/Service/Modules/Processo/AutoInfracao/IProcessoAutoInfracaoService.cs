namespace Domain.Logic.Interfaces.Service.Modules.Processo.AutoInfracao
{
    using Architecture;
    using Commons.Util.PDF;
    using ConstantTypes.Processo.AutoInfracao;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.Financeiro.Boleto;
    using Entities.Fiscalizacao.DefesaRecurso;
    using Entities.Postagem;
    using Entities.Processo;
    using Entities.Processo.AutoInfracao;
    using Entities.Processo.AutoInfracao.Confissao;
    using Entities.Processo.AutoInfracao.Julgamento;
    using System;
    using System.Collections.Generic;
    public interface IProcessoAutoInfracaoService : IBaseService<ProcessoAutoInfracao>
    {
        ProcessoAutoInfracao ObterPorID(int processoAutoInfracaoID);
        ProcessoAutoInfracao Novo(ProcessoAutoInfracao processo, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao Distribuir(int processoAutoInfracaoID, ProcessoAIJulgamentoRelator relator, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao DistribuirInstrucaoTecnica(int processoAutoInfracaoID, int processoAIJulgamentoID, int analistaTecnicoPessoaID, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao InformarDecisaoInstancia(int processoAutoInfracaoID, ProcessoAIJulgamento decisaoInstancia, int usuarioAssinadorID, string nomeBanco, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao ObterParaVisualizar(int processoAutoInfracaoID);
        ProcessoAutoInfracao ObterParaVisualizarPorAutuado(int processoAutoInfracaoID, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao AtualizarSituacao(ProcessoAutoInfracao processoAutoInfracao, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao ObterParaInformarJulgamento(int processoAutoInfracaoID);
        ProcessoAutoInfracao InformarJulgamento(ProcessoAIJulgamento processoAIJulgamento, ControlePostagem controlePostagem, DocumentoPdf documentoRecurso, string nomeBanco, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao ObterParaInformarConfissaoDivida(int processoAutoInfracaoID);
        ProcessoAutoInfracao ObterParaSolicitarAssinaturaConfissaoDivida(int processoAutoInfracaoID);
        ProcessoAutoInfracao NovaConfissao(ProcessoAIConfissaoDivida confissaoDivida, string nomeBanco, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao GerarTermoConfissao(ProcessoAIConfissaoDivida confissaoDivida, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao SolicitarAssinaturaConfissao(int processoAutoInfracaoID, int usuarioRepresentanteCreaID, int? pessoaRepresentanteAutuadoID, Anexo anexo, string nomeBanco, UsuarioLogado usuarioLogado);
        ProcessoAIConfissaoDivida CalcularParcelamentoConfissaoDivida(int processoAutoInfracaoID, int quantidadeDeParcelas, UsuarioLogado usuarioLogado);
        decimal ObterValorTituloFinanceiroJulgamentoProcessoAI(int processoAutoInfracaoID, UsuarioLogado usuarioLogado);
        Boleto ObterBoletoAutuadoPorNossoNumeroParaVincularAConfissaoDivida(int numeroParcela, string nossoNumero, ProcessoAutoInfracao processoAutoInfracao);
        ProcessoAutoInfracao AlterarNossoNumeroParcelaConfissaoDivida(int processoAutoInfracaoID, ProcessoAIConfissaoDividaParcela processoAIConfissaoDividaParcelaTela, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao InformarQuitacaoParcelaConfissaoDivida(int processoAutoInfracaoID, ProcessoAIConfissaoDividaParcela processoAIConfissaoDividaParcela, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao GerarSegundaViaBoletoParcelaConfissaoDivida(int processoAutoInfracaoID, ProcessoAIConfissaoDividaParcela processoAIConfissaoDividaParcelaTela, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao ObterParaApresentarRecurso(string numeroProtocolo, string cpfCnpj, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao ApresentarRecurso(int processoAutoInfracaoID, DefesaRecurso defesaRecurso, string nomeDoBancoArquivoAtivo, string enderecoDaAplicacao, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao GerarProcessoAutoInfracao(ProcessoAutoInfracao processoAutoInfracao, DocumentoPdf relatorioFichaVisita, List<DocumentoPdf> instrucoesAutoInfracao, List<DocumentoPdf> relatoriosRecursos, DocumentoPdf relatorioBoletoQuite, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao ObterParaEnviarParaJulgamento(int processoAutoInfracaoID);
        ProcessoAutoInfracao EnviarParaJulgamento(ProcessoAIJulgamento processoAIJulgamento, DocumentoPdf documentoRecurso, string justificativa, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao Relatar(int processoAutoInfracaoID, ProcessoAIJulgamentoRelator processoAIJulgamentoRelator, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao RelatarEnviandoParaJulgamento(int processoAutoInfracaoID, ProcessoAIJulgamentoRelator processoAIJulgamentoRelator, UsuarioLogado usuarioLogado);
        ProcessoAIJulgamentoOficio CarregarTextoPadraoGerarOficioJulgamento(int processoAutoInfracaoID, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao SalvarOficio(int processoAutoInfracaoID, ProcessoAIJulgamentoOficio processoAIJulgamentoOficio, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao SalvarEmitindoOficio(int processoAutoInfracaoID, ProcessoAIJulgamentoOficio processoAIJulgamentoOficio, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao GerarTituloFinanceiro(int processoAutoInfracaoID, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao AlterarTipoProcesso(int processoAutoInfracaoID, ETipoProcessoAutoInfracao tipoProcessoAI, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao GerarSegundaViaBoleto(int processoAutoInfracaoID, DateTime dataValidade, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao CancelarConfissao(int processoAutoInfracaoID, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao BloquearDesbloquearEmissaoDeCertidao(int processoAutoInfracaoID, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao DevolverParaInstrucao(ProcessoAutoInfracao processoAutoInfracaoTela, UsuarioLogado usuarioLogado);
        ProcessoMotivo ObterProcessoMotivoNulidadeUltimoJulgamento(int processoAutoInfracaoID);
        ProcessoAutoInfracao ObterParaTransferirJulgamento(int processoAutoInfracaoID);
        ProcessoAutoInfracao TransferirJulgamento(ProcessoAutoInfracao processoAutoInfracaoTransferenciaJulgamento, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao AlterarModalidade(ProcessoAutoInfracao processoAutoInfracaoTela, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao AlterarSituacaoRelato(int processoAutoInfracaoID, ProcessoAIJulgamentoRelator relatoTela, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao AlterarSituacaoPenalidadeJulgamento(ProcessoAIJulgamento julgamentoTela, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao InstruirRelato(int processoAutoInfracaoID, ProcessoAIJulgamentoInstrucaoTecnica instrucaoTecnicaTela, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao InstruirEnviandoParaRelato(int processoAutoInfracaoID, ProcessoAIJulgamentoInstrucaoTecnica instrucaoTecnicaTela, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao ObterParaInstruir(int processoAutoInfracaoID, UsuarioLogado usuarioLogado);
        ProcessoAIJulgamentoRelator ObterParaRelatar(int processoAutoInfracaoID, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao Interromper(int processoAutoInfracaoID, UsuarioLogado usuarioLogado);
        ProcessoAutoInfracao RemoverImpedimento(int processoAutoInfracaoID, UsuarioLogado usuarioLogado);
    }
}