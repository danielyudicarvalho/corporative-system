namespace Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao
{
    using Architecture;
    using Autenticacao;
    using Cadastro.PF.Profissional;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Processo;
    using ConstantTypes.Processo.AutoInfracao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class ProcessoAIDistribuicaoLote : BaseEntity
    {
        public ProcessoAIDistribuicaoLote() { }

        public ProcessoAIDistribuicaoLote(ETipoDistribuicao tipoDistribuicao,ProcessoAIInstanciaJulgadora instanciaJulgadora, ENivelInstanciaProcesso nivelInstancia, ESituacaoProcessoAutoInfracao situacaoProcessoAI, ETipoProcessoAutoInfracao? tipoProcessoProcessoAIValorID, int? conselheiroPessoaID, int usuarioID)
        {
            ProcessoAIInstanciaJulgadoraID = instanciaJulgadora?.ProcessoAIInstanciaJulgadoraID ?? 0;
            InstanciaJulgadora = instanciaJulgadora;
            NivelInstanciaValorID = nivelInstancia;
            SituacaoProcessoAIValorID = situacaoProcessoAI;
            TipoProcessoProcessoAIValorID = tipoProcessoProcessoAIValorID;
            ProfissionalPessoaID = conselheiroPessoaID;
            SituacaoValorID = ESituacaoProcessoAIDistribuicaoLote.AGUARDANDO_PROCESSAMENTO;
            TipoDistribuicaoValorID = tipoDistribuicao;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int ProcessoAIDistribuicaoLoteID { get; set; }
        public int ProcessoAIInstanciaJulgadoraID { get; set; }
        public ENivelInstanciaProcesso NivelInstanciaValorID { get; set; }
        public ESituacaoProcessoAutoInfracao SituacaoProcessoAIValorID { get; set; }
        public ETipoProcessoAutoInfracao? TipoProcessoProcessoAIValorID { get; set; }
        public int? ProfissionalPessoaID { get; set; }
        public ESituacaoProcessoAIDistribuicaoLote SituacaoValorID { get; set; }
        public ETipoDistribuicao TipoDistribuicaoValorID { get; set; }
        public bool ProcessosComInstrucao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual ProcessoAIInstanciaJulgadora InstanciaJulgadora { get; set; }
        public virtual ProfissionalSistema ProfissionalSistema { get; set; }

        public virtual ICollection<ProcessoAIDistribuicaoLoteProfissional> Profissionais { get; set; } = new List<ProcessoAIDistribuicaoLoteProfissional>();
        public virtual ICollection<ProcessoAIDistribuicaoLoteProcesso> Processos { get; set; } = new List<ProcessoAIDistribuicaoLoteProcesso>();

        public IEnumerable<ProcessoAIDistribuicaoLoteProfissional> ProfissionaisAtivos => Profissionais.Where(x => x.SituacaoValorID == ESituacaoProcessoAIDistribuicaoLoteConselheiro.ATIVO);

        public IEnumerable<ProcessoAIDistribuicaoLoteProcesso> ProcessosAtivos => Processos.Where(x => x.SituacaoValorID == ESituacaoProcessoAIDistribuicaoLoteProcesso.ATIVO);

        public IEnumerable<ProcessoAIDistribuicaoLoteProcesso> ProcessoAguardandoDistribuicao => ProcessosAtivos.Where(x => x.DataDistribuicao == null && x.ProcessoAIDistribuicaoLoteProfissionalID.HasValue);

        public EBoleano EhSomenteComInstrucao => ProcessosComInstrucao ? EBoleano.SIM : EBoleano.NÃO;

        internal ESituacaoProcessoAutoInfracao[] SituacoesDoProcessoAIQuePermitemDistribuicaoEmLote()
        {
            return new[]
            {
                ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO,
                ESituacaoProcessoAutoInfracao.AGUARDANDO_INSTRUÇÃO,
                ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO,
                ESituacaoProcessoAutoInfracao.DILIGÊNCIA_RESPONDIDA,
                ESituacaoProcessoAutoInfracao.IMPEDIMENTO_OU_SUSPEIÇÃO
            };
        }

        internal int ObterTotalDeProcessosDistribuidos()
        {
            return ProcessosAtivos.Count(p => p.DataDistribuicao.HasValue);
        }

        internal string ObterMensagemPosProcessamento()
        {
            var msg = $"De um total de {ProcessosAtivos.Count()} processos, {ObterTotalDeProcessosDistribuidos()} foram distribuidos.";

            if (ProcessosAtivos.Any(x => x.MensagemErroDistribuicao != null))
                msg += $"</br> { string.Join("</br>", ProcessosAtivos.Where(x => x.MensagemErroDistribuicao != null).Select(x => x.MensagemErroDistribuicao))}";

            return msg;
        }

        internal ProcessoAIDistribuicaoLoteProfissional ObterConselheiroOuAnalistaTecnicoComMenosProcessos()
        {
            return ProfissionaisAtivos.OrderBy(x =>
                 x.TotalProcessos).ThenBy(n => n.ProcessoAIDistribuicaoLoteProfissionalID).FirstOrDefault();
        }

        internal ProcessoAIDistribuicaoLoteProfissional ObterConselheiroOuAnalistaTecnicoComMenosProcessosDiferenteDoPessoaID(int pessoaID)
        {
            return ProfissionaisAtivos.Where(x => x.ConselheiroPessoaID != pessoaID).OrderBy(x =>
                  x.TotalProcessos).ThenBy(n => n.ProcessoAIDistribuicaoLoteProfissionalID).FirstOrDefault();
        }

        internal ProcessoAIDistribuicaoLoteProfissional ObterConselheiroComMenosProcessoQueNaoEstejaNaArea(int areaID)
        {
            return ProfissionaisAtivos.Where(c => c.Conselheiro.PessoasAreasValidas.All(a => a.AreaID != areaID)).OrderBy(x =>
                 x.TotalProcessos).ThenBy(n => n.ProcessoAIDistribuicaoLoteProfissionalID).FirstOrDefault();
        }

        internal void VerificaSeProcessoAIJaFoiAdicionado(ProcessoAutoInfracao processoAI)
        {
            if (!ProcessosAtivos.Any() || ProcessosAtivos.All(x => x.ProcessoAutoInfracaoID != processoAI.ProcessoAutoInfracaoID)) return;

            AdicionarQuebraDeRegra($"O Processo {processoAI?.ProcessoAdministrativo?.NumeroProtocoloFormatado} já foi adicionado!");
        }

        private void VerificaSePodeAdicionarProfissional(ProfissionalSistema profissional)
        {
            if (ProfissionaisAtivos.Any(x => x.ConselheiroPessoaID == profissional.PessoaID))
                AdicionarQuebraDeRegra($"O Conselheiro/Analista técnico {profissional.Nome} já foi adicionado!");

            if (ProfissionalPessoaID == profissional.PessoaID)
                AdicionarQuebraDeRegra($"O Conselheiro/Analista técnico {profissional.Nome} não pode relatar processos para esta distribuição!");

        }

        public void AdicionarProfissional(ProfissionalSistema profissional, int usuarioID)
        {

            VerificaSePodeAdicionarProfissional(profissional);
            if (!EhValido) return;

            var novoConselheiro = new ProcessoAIDistribuicaoLoteProfissional(profissional,ProcessoAIInstanciaJulgadoraID, usuarioID);

            if (novoConselheiro.EstadoValido())
                Profissionais.Add(novoConselheiro);
            else
            {
                AdicionarQuebrasDeRegra(novoConselheiro.ObterMensagens());
            }
        }

        public void AdicionarProcesso(ProcessoAutoInfracao processoAuto, int usuarioID)
        {
            VerificaSeProcessoAIJaFoiAdicionado(processoAuto);

            if (!EhValido) return;

            var novoProcesso = new ProcessoAIDistribuicaoLoteProcesso(processoAuto, usuarioID) { DistribuicaoEmLote = this };

            if (novoProcesso.EstadoValido())
                Processos.Add(novoProcesso);
            else
            {
                AdicionarQuebrasDeRegra(novoProcesso.ObterMensagens());
            }
        }

        internal void VerificaSeEstaComASituacao(ESituacaoProcessoAIDistribuicaoLote situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"O lote não está com {situacao.Descricao()}!");
        }

        internal void VerificaSeUsuarioPodeGerarDistribuicao(int usuarioID)
        {
            VerificaSeEstaComASituacao(ESituacaoProcessoAIDistribuicaoLote.AGUARDANDO_PROCESSAMENTO);

            if (UsuarioCadastroID != usuarioID)
                AdicionarQuebraDeRegra($"Somente o usuário {UsuarioCadastro?.Nome} pode realizar a distribuição!");
        }

        internal void DistribuirProcessos()
        {
            var agrupamento = ProcessosAtivos
                .GroupBy(pro => pro.ProcessoAutoInfracao.ObterAutuado().CpfCnpj)
                .Select(grupo => new
                {
                    CpfCnpj = grupo.Key,
                    Processos = grupo.Count()
                }).OrderByDescending(j => j.Processos).ToList();

            foreach (var grupo in agrupamento)
            {
                var profissional = ObterConselheiroOuAnalistaTecnicoComMenosProcessos();

                if (profissional == null)
                {
                    AdicionarQuebraDeRegra("Não foi possível obter o conselheiro/analista para distribuição!");
                    break;
                }

                foreach (var processo in ProcessosAtivos.Where(x => x.ProcessoAutoInfracao.ObterAutuado().CpfCnpj == grupo.CpfCnpj))
                {

                    if (TipoDistribuicaoValorID == ETipoDistribuicao.Relato)
                    {

                        if (processo.ConselheiroSeDeclarouImpedidoOuSuspeicao(profissional.ConselheiroPessoaID))
                            profissional = ObterConselheiroOuAnalistaTecnicoComMenosProcessosDiferenteDoPessoaID(profissional.ConselheiroPessoaID);

                        if (processo.EstaNoPlenarioNaSegundaInstanciaEOConselheiroPertenceAhAreaDaPrimeiraInstancia(
                            profissional.Conselheiro))
                            profissional = ObterConselheiroComMenosProcessoQueNaoEstejaNaArea(processo.ProcessoAutoInfracao.ObterAreaDoJulgamentoPorNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância) ?? 0);
                    }

                    if (TipoDistribuicaoValorID == ETipoDistribuicao.Instrução_técnica && (processo.AnalistaTecnicoSeDeclarouImpedidoOuSuspeicao(profissional.ConselheiroPessoaID) || processo.EstaNoPlenarioNaSegundaInstanciaEAnalistaTecnicoRealizouParecerNaPrimeiraInstancia(
                                profissional.ConselheiroPessoaID)))
                        profissional = ObterConselheiroOuAnalistaTecnicoComMenosProcessosDiferenteDoPessoaID(profissional.ConselheiroPessoaID);

                    if (profissional == null)
                        break;

                    profissional.AtribuirProcesso(processo);

                    if (profissional.EhValido) continue;

                    AdicionarQuebrasDeRegra(profissional.ObterMensagens());
                }
            }
        }

        internal void AtribuirSituacaoProcessada(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoProcessoAIDistribuicaoLote.PROCESSADA) return;

            SituacaoValorID = ESituacaoProcessoAIDistribuicaoLote.PROCESSADA;
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }

        public override bool EstadoValido()
        {
            VerificaSeOTipoDaDistribuicaoFoiInformada();

            if (ProcessoAIInstanciaJulgadoraID <= 0)
                AdicionarQuebraDeRegra("Instância Julgadora não foi informada!");

            if (NivelInstanciaValorID <= 0)
                AdicionarQuebraDeRegra("Nível da Instância não foi informada!");

            if (SituacaoProcessoAIValorID <= 0)
                AdicionarQuebraDeRegra("Situação  do Processo AI não foi informado!");

            if (!SituacoesDoProcessoAIQuePermitemDistribuicaoEmLote().Contains(SituacaoProcessoAIValorID))
                AdicionarQuebraDeRegra($"Situação  do Processo AI {SituacaoProcessoAIValorID.Descricao()} não permite distribuição!");

            if (!new[] { ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO, ESituacaoProcessoAutoInfracao.AGUARDANDO_INSTRUÇÃO }.Contains(SituacaoProcessoAIValorID) && ProfissionalPessoaID.HasValue)
                AdicionarQuebraDeRegra($"Não é permitido informar o Conselheiro ou Analista técnico para situação diferente de {ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO.Descricao()} ou {ESituacaoProcessoAutoInfracao.AGUARDANDO_INSTRUÇÃO}!");

            if (SituacaoProcessoAIValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO && (!ProfissionalPessoaID.HasValue || ProfissionalPessoaID <= 0))
                AdicionarQuebraDeRegra("Informe o Conselheiro para que seus processos sejam redistribuidos!");

            if (SituacaoProcessoAIValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_INSTRUÇÃO && (!ProfissionalPessoaID.HasValue || ProfissionalPessoaID <= 0))
                AdicionarQuebraDeRegra("Informe o Analista técnico para que seus processos sejam redistribuidos!");

            if (TipoDistribuicaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe o tipo de distribuição!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Situação não foi informada!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Usuário de cadastro não foi informado!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Data de cadastro não foi informada!");

            if (!ProcessosAtivos.Any())
                AdicionarQuebraDeRegra("Para realizar a distribuição é necessário ao menos um Processo  AI!");

            if (!ProfissionaisAtivos.Any())
                AdicionarQuebraDeRegra("Para realizar a distribuição é necessário ao menos um Conselheiro!");

            VerificaSeInstanciaJulgadoraFoiInformadaESeNaoEhPlenario();

            return EhValido;
        }

        internal void VerificaSeOTipoDaDistribuicaoFoiInformada()
        {
            if (TipoDistribuicaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe o tipo da distribuição!");
        }

        internal void VerificaSeInstanciaJulgadoraFoiInformadaESeNaoEhPlenario()
        {
            if (InstanciaJulgadora == null)
            {
                AdicionarQuebraDeRegra("Instância Julgadora não encontrada!");
                return;
            }

            if (InstanciaJulgadora.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                AdicionarQuebraDeRegra($"Não é permitido distribuir processo para o {ETipoInstanciaJulgadora.Plenário_do_CONFEA.Descricao()}!");
        }
    }
}