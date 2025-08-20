namespace Domain.Logic.Services.Diaria.Solicitacao
{
    using Commons.Util;
    using ConstantTypes.Administracao;
    using ConstantTypes.Diaria;
    using Entities.Administracao;
    using Entities.Diaria.Solicitacao;
    using Entities.Poco.Diaria.Solicitacao;
    using System.Linq;
    using static System.DateTime;

    public partial class AtualizarSituacaoDiariaSolicitacaoService
    {
        private void BloquearSolicitacaoPorFaltaDePrestacaoDeContas(AtualizarDiariaSolicitacaoPoco atualizacao, DiariaSolicitacao diaria, int usuarioID)
        {
            var configuracaoQtdDiasSemRealizarPrestacao = ObterConfiguracaoQtdDiasSemRealizarPrestacao(atualizacao);
            if (configuracaoQtdDiasSemRealizarPrestacao == null) return;

            var ultimoRoteiro = diaria.RoteirosAtivos.OrderBy(r => r.Numero).Last();
            if (ultimoRoteiro.DataHoraFim.Date.AddDays(configuracaoQtdDiasSemRealizarPrestacao.Inteiro.Value) >= Today                || diaria.BloqueiosAtivos.Any(b => b.MotivoBloqueioValorID == EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_prestação_de_contas))
            {
                atualizacao.Mensagens.Add($"Não é possível bloquear a solicitação nº {diaria.Protocolo.ProtocoloFormatado} por falta de prestação de contas, pois não transcorreu o prazo de {configuracaoQtdDiasSemRealizarPrestacao.Inteiro} {(configuracaoQtdDiasSemRealizarPrestacao.Inteiro > 1 ? "dias" : "dia")} da data final do último roteiro!");
                return;
            }

            diaria.AdicionarBloqueio(EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_prestação_de_contas, usuarioID);
            if (diaria.EhValido)
            {
                if (_repository.Atualizar(diaria))
                    diaria.AdicionarMensagemDeSucesso($"Bloqueio do CPF realizado com sucesso na solicitação nº {diaria.Protocolo.ProtocoloFormatado}!");
                else
                    diaria.AdicionarQuebraDeRegra($"Não foi possível bloquear o cpf na solicitação nº {diaria.Protocolo.ProtocoloFormatado}!");
            }

            atualizacao.AdicionarMensagem(diaria.ObterMensagensPorExtenso(), diaria.EhValido);
        }
        private ConfiguracaoModulo ObterConfiguracaoQtdDiasSemRealizarPrestacao(AtualizarDiariaSolicitacaoPoco atualizacao)
        {
            var configuracaoQtdDiasSemRealizarPrestacao = _configuracaoModuloRepository.ObterConfiguracaoAtivaPorTipo(ETipoConfiguracaoModulo.Quantidade_dias_sem_realizar_prestação_de_contas);
            if (configuracaoQtdDiasSemRealizarPrestacao == null)
            {
                atualizacao.Mensagens.Add($"Não existe configuração ativa para o tipo {ETipoConfiguracaoModulo.Quantidade_dias_sem_realizar_prestação_de_contas.Descricao().ToLower()}!");
                return null;
            }

            if (configuracaoQtdDiasSemRealizarPrestacao.Inteiro.HasValue) return configuracaoQtdDiasSemRealizarPrestacao;

            atualizacao.Mensagens.Add($"A configuração {ETipoConfiguracaoModulo.Quantidade_dias_sem_realizar_prestação_de_contas.Descricao().ToLower()} não possui o campo inteiro preenchido!");
            return null;
        }
    }
}