namespace Domain.Logic.Interfaces.Service.Modules.Diaria
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.Diaria.Solicitacao;
    using System;
    using System.Collections.Generic;

    public interface IDiariaSolicitacaoService : IBaseService<DiariaSolicitacao>
    {
        DiariaSolicitacao InformarDadosBeneficiario(DiariaSolicitacao solicitacao, UsuarioLogado usuarioLogado);
        DiariaSolicitacao InformarTipoParticipacao(DiariaSolicitacao solicitacao, UsuarioLogado usuarioLogado);
        DiariaSolicitacao ObterParaAlterar(int diariaSolicitacaoID);
        DiariaSolicitacao InformarRoteiro(int diariaSolicitacaoID, UsuarioLogado usuarioLogado);
        DiariaSolicitacao AdicionarRoteiro(DiariaSolicitacaoRoteiro roteiro, UsuarioLogado usuarioLogado);
        DiariaSolicitacao AlterarRoteiro(DiariaSolicitacaoRoteiro roteiro, UsuarioLogado usuarioLogado);
        DiariaSolicitacaoRoteiro ObterRoteiroParaAlterar(int diariaSolicitacaoID, int numero);
        DiariaSolicitacao MarcarRoteiroParaSerCancelado(int diariaSolicitacaoID, int numero, UsuarioLogado usuarioLogado);
        bool DeveInformarJustificativaComplemento(int diariaSolicitacaoID);
        DiariaSolicitacao InformarComplemento(DiariaSolicitacao solicitacaoTela, UsuarioLogado usuarioLogado);
        DiariaSolicitacao AdicionarAnexoComplemento(int diariaSolicitacaoID, Anexo anexo, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        DiariaSolicitacao MarcarAnexoParaSerCancelado(int diariaSolicitacaoID, Guid arquivoID, UsuarioLogado usuarioLogado);
        DiariaSolicitacao GerarCalculoRoteiro(int diariaSolicitacaoID, UsuarioLogado usuarioLogado);
        DiariaSolicitacao InformarAlcadaDeAprovacao(DiariaSolicitacao solicitacao, UsuarioLogado usuarioLogado);
        DiariaSolicitacao InformarDemonstrativoDespesa(int diariaSolicitacaoID, UsuarioLogado usuarioLogado);
        List<DiariaSolicitacao> Aprovar(List<string> solicitacoesAprovacao, UsuarioLogado usuarioLogado);
        DiariaSolicitacao Copiar(int diariaSolicitacaoID, UsuarioLogado usuarioLogado);
        DiariaSolicitacao Rejeitar(DiariaSolicitacaoAprovacao rejeicao, UsuarioLogado usuarioLogado);
        DiariaSolicitacao SolicitarCorrecao(DiariaSolicitacaoAprovacao correcao, UsuarioLogado usuarioLogado);
        DiariaSolicitacao ObterParaEnviarDisponibilidadeOrcamentaria(int diariaSolicitacaoID);
        DiariaSolicitacao EnviarDisponibilidadeOrcamentaria(DiariaSolicitacaoDisponibilidadeOrcamentaria disponibilidadeOrcamentaria, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        DiariaSolicitacao Autorizar(List<DiariaSolicitacao> diarias, string nomeBanco, UsuarioLogado usuarioLogado);
        DiariaSolicitacao Autorizar(DiariaSolicitacao diaria, string nomeBanco, UsuarioLogado usuarioLogado);
        DiariaSolicitacao Indeferir(DiariaSolicitacao solicitacao, UsuarioLogado usuarioLogado);
        DiariaSolicitacao SubstituirParaCorrigir(int diariaSolicitacaoID, UsuarioLogado usuarioLogado);
        DiariaSolicitacao InformarPagamento(DiariaSolicitacao informarPagamento, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        DiariaSolicitacao AlterarSituacao(DiariaSolicitacao solicitacaoTela, UsuarioLogado usuarioLogado);
        DiariaSolicitacao BloquearBeneficiarioPorDevolucaoValor(List<Guid> solicitacoesBloqueio, UsuarioLogado usuarioLogado);
        DiariaSolicitacao DesbloquearBeneficiarioPorDevolucaoValor(Guid codigo, UsuarioLogado usuarioLogado);
        DiariaSolicitacao Cancelar(Guid codigo, string justificativaRejeicaoCorrecao, UsuarioLogado usuarioLogado);
    }
}