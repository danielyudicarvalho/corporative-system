namespace Domain.Logic.Services.Diaria.Cotacao
{
    using ConstantTypes.Diaria;
    using Entities.Autenticacao;
    using Entities.Diaria.Cotacao;
    using Entities.Diaria.Solicitacao;
    using System;
    using System.Linq;

    public partial class DiariaCotacaoPassagemService
    {
        public DiariaSolicitacao ObterParaAnalisarPassagem(Guid codigo)
        {
            var solicitacao = ObterPorGuid(codigo);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.VerificaSePodeAnalisarPassagem();
            return solicitacao;
        }

        public DiariaSolicitacao AnalisarPassagem(Guid codigo, DiariaCotacao cotacao, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorGuid(codigo);
            if (!solicitacao.EhValido) return solicitacao;

            var especiePagamento = solicitacao.RoteirosAtivos.Any(roteiro => roteiro.EhMeioDeTransporte(new[] { EMeioTransporte.Aéreo })) ? _especiePagamentoRepository.ObterEspecieAtivaPorEspecie(EEspeciePagamento.Emissão_de_passagem_aérea) : null;

            solicitacao.AnalisarPassagem(cotacao, especiePagamento, usuarioLogado.UsuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            if (_repository.Atualizar(solicitacao))
                solicitacao.AdicionarMensagemDeSucesso("Análise da passagem realizada com sucesso!");
            else
                solicitacao.AdicionarQuebraDeRegra("Não foi possível realizar a análise da passagem!");

            return solicitacao;
        }
    }
}