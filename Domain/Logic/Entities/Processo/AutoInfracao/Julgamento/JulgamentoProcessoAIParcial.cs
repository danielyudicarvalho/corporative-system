namespace Domain.Logic.Entities.Processo.AutoInfracao
{
    using Autenticacao;
    using Cadastro.PF.Profissional;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Processo;
    using ConstantTypes.Processo.AutoInfracao;
    using Julgamento;
    using System.Linq;
    using static System.DateTime;

    public partial class ProcessoAutoInfracao
    {
        public bool PodeInformarJulgamento()
        {
            return (new[] { ESituacaoProcessoAutoInfracao.GERADO, ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO, ESituacaoProcessoAutoInfracao.REANÁLISE }.Contains(SituacaoValorID)
                || SituacaoValorID == ESituacaoProcessoAutoInfracao.JULGADO
                && ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadoraID.HasValue
                && ObterRecursoAtivosPorInstanciaJulgadora(ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora?.TipoInstanciaJulgadoraValorID ?? 0).Any())
                && JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).All(j => j.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID != ETipoInstanciaJulgadora.Plenário_do_CONFEA);
        }

        public bool SituacaoDaPenalidadeDoJulgamentoValidoEhGrauMaximoOuGrauMinimo()
        {
            return new[] {ESituacaoPenalidade.Grau_máximo, ESituacaoPenalidade.Manter_em_grau_mínimo}.Contains(
                ProcessoAIJulgamentoValido?.SituacaoPenalidadeValorID ?? 0);
        }

        public ESituacaoPenalidadeDividaAtiva ObterSituacaoDaPenalidadeJulgamentoValido()
        {
            return (ESituacaoPenalidadeDividaAtiva)(ProcessoAIJulgamentoValido?.SituacaoPenalidadeValorID ?? 0);
        }


        private ESituacaoProcessoAutoInfracao[] SituacoesPermitemDistribuicaoAnaliseTecnica()
        {
            return new[]
            {
                ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO,
                ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO,
                ESituacaoProcessoAutoInfracao.DILIGÊNCIA_RESPONDIDA,
                ESituacaoProcessoAutoInfracao.IMPEDIMENTO_OU_SUSPEIÇÃO,
                ESituacaoProcessoAutoInfracao.AGUARDANDO_INSTRUÇÃO
            };
        }

        public void AdicionarValidandoParaInformarJulgamento(ProcessoAIJulgamento processoAIJulgamento, int usuarioID)
        {
            processoAIJulgamento.ConfigurarCamposParaInsercao(usuarioID);
            processoAIJulgamento.ProcessoAutoInfracao = this;

            if (processoAIJulgamento.GeradoOficioManual) processoAIJulgamento.CriarVinculoDePostagem(usuarioID);

            processoAIJulgamento.ValidarParaInformarJulgamento();
            if (processoAIJulgamento.EhValido)
            {
                LimparCamposProcessoMotivoEJustificativa();
                AdicionarJulgamentoVinculandoAoJulgamentoValido(processoAIJulgamento);
                return;
            }

            AdicionarQuebrasDeRegra(processoAIJulgamento.ObterMensagens());
        }

        internal void Distribuir(int processoAIJulgamentoID, int relatorPessoaID, int usuarioID)
        {
            if (!ExisteJulgamentoAtivo(processoAIJulgamentoID)) return;

            VerificaSeEstaBloqueadoParaDistribuicaoPorOutroUsuario(usuarioID);
            if (!EhValido) return;

            VerificaSePodeAtribuirRelator(relatorPessoaID);
            if (!EhValido) return;

            var julgamento = Julgamentos.First(x => x.ProcessoAIJulgamentoID == processoAIJulgamentoID);
            julgamento.AtribuirRelator(relatorPessoaID, usuarioID);
            if (!julgamento.EhValido)
            {
                AdicionarQuebrasDeRegra(julgamento.ObterMensagens());
                return;
            }

            UsuarioBloqueioDistribuicaoID = null;
            AnalistaRelatorDiligenciaImpedimentoPessoaID = null;
            TipoDiligenciaImpedimentoValorID = null;
            AtribuirSituacaoAdicionandoHistorico(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO, EAcaoProcessoAutoInfracao.Distribuído, usuarioID);
        }

        internal void DistribuirInstrucaoTecnica(int processoAIJulgamentoID, ProfissionalSistema analistaTecnico, int usuarioID)
        {
            if (!ExisteJulgamentoAtivo(processoAIJulgamentoID)) return;

            VerificaSeEstaBloqueadoParaDistribuicaoPorOutroUsuario(usuarioID);
            if (!EhValido) return;

            VerificaSePodeAtribuirAnalistaTecnico(analistaTecnico);
            if (!EhValido) return;

            var julgamento = Julgamentos.First(x => x.ProcessoAIJulgamentoID == processoAIJulgamentoID);
            julgamento.AtribuirAnalistaTecnico(analistaTecnico.PessoaID, usuarioID);
            if (!julgamento.EhValido)
            {
                AdicionarQuebrasDeRegra(julgamento.ObterMensagens());
                return;
            }

            UsuarioBloqueioDistribuicaoID = null;
            AnalistaRelatorDiligenciaImpedimentoPessoaID = null;
            TipoDiligenciaImpedimentoValorID = null;
            AtribuirSituacaoAdicionandoHistorico(ESituacaoProcessoAutoInfracao.AGUARDANDO_INSTRUÇÃO, EAcaoProcessoAutoInfracao.Distribuído, usuarioID);
        }

        internal void InformarDecisaoInstancia(ProcessoAIJulgamento decisaoInstancia, int usuarioID)
        {
            VerificaSePodeInformarDecisaoInstancia();
            if (!EhValido) return;

            var julgamento = Julgamentos.First(x => x.ProcessoAIJulgamentoID == decisaoInstancia.ProcessoAIJulgamentoID);
            julgamento.InformarDecisao(decisaoInstancia, usuarioID);

            if (!julgamento.EhValido)
            {
                AdicionarQuebrasDeRegra(julgamento.ObterMensagens());
                return;
            }

            LimparCamposProcessoMotivoEJustificativa();
            if (julgamento.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                AtribuirSituacaoAdicionandoHistorico(ESituacaoProcessoAutoInfracao.JULGADO, EAcaoProcessoAutoInfracao.Julgado, usuarioID);
            else
                AtribuirSituacaoAdicionandoHistorico(ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA, EAcaoProcessoAutoInfracao.Decisão_da_Instância_Informada, usuarioID);
        }

        internal void VerificaSePodeInformarDecisaoInstancia()
        {
            if (SituacaoValorID != ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO)
                AdicionarQuebraDeRegra($"Não é permitido informar decisão quando a situação do processo fiscalização e diferente de {ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO.Descricao()}!");

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);

            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }

        internal void VerificaSePodeAtribuirRelator(int relatorPessoaID)
        {
            var situacoesPermitidas = new[] { ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO, ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO, ESituacaoProcessoAutoInfracao.DILIGÊNCIA_RESPONDIDA, ESituacaoProcessoAutoInfracao.IMPEDIMENTO_OU_SUSPEIÇÃO };
            if (!situacoesPermitidas.Contains(SituacaoValorID))
                AdicionarQuebraDeRegra($"Só é permitido informar relator quando a situação do processo for {string.Join(", ", situacoesPermitidas.Select(x => x.Descricao()))}!");

            if (ProcessoAdministrativo.AreaAtual == null || !ProcessoAdministrativo.AreaAtual.PessoaEstaLotadaNaArea(relatorPessoaID))
                AdicionarQuebraDeRegra($"O Relator não pertence a área {ProcessoAdministrativo.AreaAtual?.Descricao}!");

            if (ProcessoAIJulgamentoValido?.ProcessoAIInstanciaJulgadora?.Area == null || !ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.Area.PessoaEstaLotadaNaArea(relatorPessoaID))
                AdicionarQuebraDeRegra($"O Relator não pertence a área {ProcessoAIJulgamentoValido?.ProcessoAIInstanciaJulgadora?.Area?.Descricao}!");

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }

        internal void VerificaSePodeAtribuirAnalistaTecnico(ProfissionalSistema analistaTecnico)
        {
            if (analistaTecnico == null)
            {
                AdicionarQuebraDeRegra("Analista técnico não informado!");
                return;
            }

            if (!SituacoesPermitemDistribuicaoAnaliseTecnica().Contains(SituacaoValorID))
                AdicionarQuebraDeRegra($"Só é permitido informar o Analista técnico quando a situação do processo for {string.Join(", ", SituacoesPermitemDistribuicaoAnaliseTecnica().Select(x => x.Descricao()))}!");

            if (ProcessoAdministrativo.AreaAtual == null || !ProcessoAdministrativo.AreaAtual.PessoaEstaLotadaNaArea(analistaTecnico.PessoaID))
                AdicionarQuebraDeRegra($"O Analista técnico {analistaTecnico.Nome} não pertence a área {ProcessoAdministrativo.AreaAtual?.Descricao}!");

            analistaTecnico.VerificaSeAnalistaTecnicoPoissuiAutorizacaoPorTipo(ETipoAutorizacaoAnalistaTecnico.PARECER_TÉCNICO_PROCESSO_AI);
            analistaTecnico.VerificaSePossuiUsuarioAtivo();

            if (!analistaTecnico.EhValido)
                AdicionarQuebrasDeRegra(analistaTecnico.ObterMensagens());

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }

        internal bool ExisteJulgamentoAtivo(int processoAIJulgamentoID)
        {
            if (!Julgamentos.Any(a => a.ProcessoAIJulgamentoID == processoAIJulgamentoID && a.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO))
                AdicionarQuebraDeRegra("Julgamento não foi informado ou não está mais ativo!");

            return EhValido;
        }

        internal void VerificaSeExisteUltimoJulgamentoAtivo()
        {
            if (ProcessoAIJulgamentoValido != null && ProcessoAIJulgamentoValido.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO) return;

            AdicionarQuebraDeRegra("O Processo de Auto de Infração não possui julgamento ativo!");
        }

        internal void VerificaSePodeInformarJulgamento()
        {
            var situacoesPermitidas = new[] { ESituacaoProcessoAutoInfracao.GERADO, ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO, ESituacaoProcessoAutoInfracao.REANÁLISE, ESituacaoProcessoAutoInfracao.JULGADO };
            if (!situacoesPermitidas.Contains(SituacaoValorID))
                AdicionarQuebraDeRegra($"Só é permitido informar julgamento quando a situação do processo for {string.Join(", ", situacoesPermitidas.Select(x => x.Descricao()))}!");
            else if (SituacaoValorID == ESituacaoProcessoAutoInfracao.JULGADO && (!ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadoraID.HasValue || !ObterRecursoAtivosPorInstanciaJulgadora(ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora.TipoInstanciaJulgadoraValorID).Any()))
                AdicionarQuebraDeRegra($"Só é permitido informar julgamento processo com a situação {SituacaoValorID.Descricao()} quando o mesmo possuir recurso informado para a próxima instância!");

            if (JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).All(j => j.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID != ETipoInstanciaJulgadora.Plenário_do_CONFEA)) return;

            AdicionarQuebraDeRegra("Só é permitido informar julgamento quando o processo não possuir julgamento para a instância julgadora do Plenário do CONFEA!");
        }

        internal void VerificaSePodeEnviarParaJulgamento()
        {
            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!ProcessoAdministrativo.EhValido)
            {
                AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
                return;
            }

            var situacoesPermitidas = new[] { ESituacaoProcessoAutoInfracao.GERADO, ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO, ESituacaoProcessoAutoInfracao.REANÁLISE, ESituacaoProcessoAutoInfracao.JULGADO };
            if (!situacoesPermitidas.Contains(SituacaoValorID))
                AdicionarQuebraDeRegra($"Só é permitido enviar para julgamento quando a situação do processo for {string.Join(", ", situacoesPermitidas.Select(x => x.Descricao()))}!");
            else if (SituacaoValorID == ESituacaoProcessoAutoInfracao.JULGADO && (!ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadoraID.HasValue || !ObterRecursoAtivosPorInstanciaJulgadora(ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora.TipoInstanciaJulgadoraValorID).Any()))
                AdicionarQuebraDeRegra($"Só é permitido enviar para julgamento processo com a situação {SituacaoValorID.Descricao()} quando o mesmo possuir recurso informado para a próxima instância!");
        }

        internal void EnviarParaJulgamento(ProcessoAIJulgamento processoAIJulgamento, UsuarioLogado usuarioLogado)
        {
            processoAIJulgamento.ConfigurarCamposParaInsercao(usuarioLogado.UsuarioID);
            processoAIJulgamento.DataEnvioInstancia = Now;
            AdicionarJulgamentoVinculandoAoJulgamentoValido(processoAIJulgamento);

            var situacaoValorID = processoAIJulgamento.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Plenário_do_CONFEA ? ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO : ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO;
            AtribuirSituacaoAdicionandoHistorico(situacaoValorID, EAcaoProcessoAutoInfracao.Enviado_para_Julgamento, usuarioLogado.UsuarioID);
        }

        internal void CriarVinculoDePostagemParaOUltimoJulgamento(int usuarioID)
        {
            VerificaSeExisteUltimoJulgamentoAtivo();
            if (!EhValido) return;

            ProcessoAIJulgamentoValido.CriarVinculoDePostagem(usuarioID);
            if (ProcessoAIJulgamentoValido.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAIJulgamentoValido.ObterMensagens());
        }

        public bool PodeImprimirOuGerarBoleto()
        {
            return ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                   && new[] { ESituacaoProcessoAutoInfracao.JULGADO, ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO }.Contains(SituacaoValorID)
                   && !PossuiConfissaDeDividaAtiva()
                   && ProcessoAIJulgamentoValido?.SituacaoPenalidadeValorID != null
                   && new[] { ESituacaoPenalidade.Grau_máximo, ESituacaoPenalidade.Manter_em_grau_mínimo }.Contains(ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID.Value)
                   && ProcessoAIJulgamentoValido.Titulo != null
                   && (ProcessoAIJulgamentoValido.Titulo.ObterBoletoPorParcela(1) == null || PodeImprimirBoletoGerado());
        }

        public bool PodeImprimirBoletoGerado()
        {
            return ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                   && !ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Any()
                   && ProcessoAIJulgamentoValidoID.HasValue
                   && (ProcessoAIJulgamentoValido.Titulo?.PodeImprimirBoleto() ?? false);
        }

        public bool PodeGerarSegundaViaBoleto()
        {
            return ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                   && new[] { ESituacaoProcessoAutoInfracao.JULGADO, ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO }.Contains(SituacaoValorID)
                   && !ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Any()
                   && ProcessoAIJulgamentoValidoID.HasValue
                   && (ProcessoAIJulgamentoValido.Titulo?.PodeGerarSegundaViaBoleto() ?? false);
        }

        internal int? ObterAreaDoJulgamentoPorNivelInstancia(ENivelInstanciaProcesso nivelInstancia)
        {
            return JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).FirstOrDefault(x => x.NivelInstanciaValorID == nivelInstancia)?.ProcessoAIInstanciaJulgadora?.AreaID;
        }

        private void AdicionarJulgamentoVinculandoAoJulgamentoValido(ProcessoAIJulgamento processoAIJulgamento)
        {
            ProcessoAIJulgamentoValido = processoAIJulgamento;
            Julgamentos.Add(processoAIJulgamento);
        }
    }
}