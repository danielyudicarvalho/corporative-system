namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Administracao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Diaria;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public partial class DiariaSolicitacao
    {
        public void EnviarDisponibilidadeOrcamentaria(DiariaSolicitacaoDisponibilidadeOrcamentaria disponibilidadeOrcamentaria, List<ConfiguracaoModulo> configuracoes, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_DISPONIBILIDADE_ORÇAMENTÁRIA);
            if (!EhValido) return;

            AdicionarDisponibilidadeOrcamentaria(disponibilidadeOrcamentaria, usuarioID);
            if (!EhValido) return;

            AtribuirSituacaoAoEnviarDisponibilidadeOrcamentaria(configuracoes, usuarioID);
        }

        private void AdicionarDisponibilidadeOrcamentaria(DiariaSolicitacaoDisponibilidadeOrcamentaria disponibilidadeOrcamentaria, int usuarioID)
        {
            disponibilidadeOrcamentaria.ConfigurarCamposInsercao(usuarioID);

            if (disponibilidadeOrcamentaria.EstadoValido())
            {
                Anexos.Add(disponibilidadeOrcamentaria.SolicitacaoAnexo);
                DisponibilidadesOrcamentarias.Add(disponibilidadeOrcamentaria);
                DisponibilidadeOrcamentariaValida = disponibilidadeOrcamentaria;
                return;
            }

            EhValido = false;
            AdicionarMensagens(disponibilidadeOrcamentaria.ObterMensagens());
        }
        private void AtribuirSituacaoAoEnviarDisponibilidadeOrcamentaria(List<ConfiguracaoModulo> configuracoes, int usuarioID)
        {
            ValidarConfiguracoesDisponibilidadeOrcamentaria(configuracoes);
            if (!EhValido) return;

            if (!DisponibilidadeOrcamentariaValida.PossuiDisponibilidade)
            {
                DiariaMotivoBloqueioID = DisponibilidadeOrcamentariaValida.DiariaMotivoRejeicaoID;
                AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.BLOQUEADA, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioID);
                return;
            }

            if (DescumpreLimiteInicioPermanênciaSolicitacao(configuracoes.First(x => x.TipoValorID == ETipoConfiguracaoModulo.Limite_início_permanência_solicitação).Inteiro ?? 0))
            {
                DiariaMotivoBloqueioID = configuracoes
                    .First(x => x.TipoValorID == ETipoConfiguracaoModulo.Limite_início_permanência_solicitação)
                    ?.ObterUltimoMotivoAtivo()?.DiariaMotivoID;
                AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.BLOQUEADA, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioID);
                return;

            }

            if (DescumpreLimiteDataPrevisaoVoo(configuracoes.First(x => x.TipoValorID == ETipoConfiguracaoModulo.Limite_data_previsão_voo).Inteiro ?? 0))
            {

                DiariaMotivoBloqueioID = configuracoes
                    .First(x => x.TipoValorID == ETipoConfiguracaoModulo.Limite_data_previsão_voo)
                    ?.ObterUltimoMotivoAtivo()?.DiariaMotivoID;
                AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.BLOQUEADA, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioID);
                return;
            }

            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.AGUARDANDO_AUTORIZAÇÃO, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioID);
        }

        internal void ValidarConfiguracoesDisponibilidadeOrcamentaria(List<ConfiguracaoModulo> configuracoes)
        {
            if (configuracoes == null || !configuracoes.Any())
            {
                AdicionarQuebraDeRegra("Configurações do Módulo de diária não foram informadas!");
                return;
            }

            if (!configuracoes.Any(x => x.TipoValorID == ETipoConfiguracaoModulo.Limite_início_permanência_solicitação && x.Inteiro.HasValue))
                AdicionarQuebraDeRegra($"Não existe configuração ativa de { ETipoConfiguracaoModulo.Limite_início_permanência_solicitação.Descricao().ToLower()}!");

            if (configuracoes.Any(x => x.TipoValorID == ETipoConfiguracaoModulo.Limite_início_permanência_solicitação && x.Inteiro.HasValue && !x.MotivosDiariaAtivos.Any()))
                AdicionarQuebraDeRegra($"Os motivos de bloqueio para { ETipoConfiguracaoModulo.Limite_início_permanência_solicitação.Descricao().ToLower()} não foram configurados!");

            if (!configuracoes.Any(x => x.TipoValorID == ETipoConfiguracaoModulo.Limite_data_previsão_voo && x.Inteiro.HasValue))
                AdicionarQuebraDeRegra($"Não existe configuração ativa de { ETipoConfiguracaoModulo.Limite_data_previsão_voo.Descricao().ToLower()}!");

            if (configuracoes.Any(x => x.TipoValorID == ETipoConfiguracaoModulo.Limite_data_previsão_voo && x.Inteiro.HasValue && !x.MotivosDiariaAtivos.Any()))
                AdicionarQuebraDeRegra($"Os motivos de bloqueio para { ETipoConfiguracaoModulo.Limite_data_previsão_voo.Descricao().ToLower()} não foram configurados!");

        }

        internal bool DescumpreLimiteInicioPermanênciaSolicitacao(int prazoDias)
        {
            return RoteirosAtivos.Min(r => r.DataHoraInicio.Date) < DataConclusao.Value.Date.AddDays(prazoDias); //Today.AddDays(prazoDias);
        }

        internal bool DescumpreLimiteDataPrevisaoVoo(int prazoDias)
        {
            if (RoteirosAtivos.All(r => !r.EhMeioDeTransporte(new[] { EMeioTransporte.Aéreo }))) return false;

            return RoteirosAtivos.Where(r => r.EhMeioDeTransporte(new[] {EMeioTransporte.Aéreo}))
                       .Min(r => r.DataPrevisaoVoo ?? MinValue) < DataConclusao.Value.AddDays(prazoDias); //< Today.AddDays(prazoDias);
        }
    }
}