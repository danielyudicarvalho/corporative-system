namespace Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao
{
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Commons.Util;
    using System;
    using Architecture;
    using ConstantTypes;
    using Autenticacao;
    using static System.DateTime;
    using System.Linq;
    using Domain.Logic.ConstantTypes.Processo;
    using Cadastro.PF.Profissional;
    public class ProcessoAIDistribuicaoLoteProcesso : BaseEntity
    {
        public ProcessoAIDistribuicaoLoteProcesso() { }
        public ProcessoAIDistribuicaoLoteProcesso(ProcessoAutoInfracao processoAI, int usuarioID)
        {
            InformarProcessoAI(processoAI,usuarioID);
            SituacaoValorID = ESituacaoProcessoAIDistribuicaoLoteProcesso.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }
        public int ProcessoAIDistribuicaoLoteProcessoID { get; set; }
        public int ProcessoAIDistribuicaoLoteID { get; set; }
        public int ProcessoAutoInfracaoID { get; set; }
        public int? ProcessoAIDistribuicaoLoteProfissionalID { get; set; }
        public ESituacaoProcessoAIDistribuicaoLoteProcesso SituacaoValorID { get; set; }
        public DateTime? DataDistribuicao { get; set; }
        public string MensagemErroDistribuicao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ProcessoAIDistribuicaoLote DistribuicaoEmLote { get; set; }
        public virtual ProcessoAIDistribuicaoLoteProfissional ProfissionalDistribuicao { get; set; }
        public virtual ProcessoAutoInfracao ProcessoAutoInfracao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }


        internal bool ConselheiroSeDeclarouImpedidoOuSuspeicao(int conselheiroPessoaID)
        {
            return ProcessoAutoInfracao.SituacaoValorID == ESituacaoProcessoAutoInfracao.IMPEDIMENTO_OU_SUSPEIÇÃO &&
                   ProcessoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.RelatorPessoaID ==
                   conselheiroPessoaID ;
        }

        internal bool AnalistaTecnicoSeDeclarouImpedidoOuSuspeicao(int analistaTecnicoPessoaID)
        {
            return ProcessoAutoInfracao.SituacaoValorID == ESituacaoProcessoAutoInfracao.IMPEDIMENTO_OU_SUSPEIÇÃO 
                   && ProcessoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica != null && ProcessoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.AnalistaTecnicoPessoaID == analistaTecnicoPessoaID;
        }

        internal bool EstaNoPlenarioNaSegundaInstanciaEOConselheiroPertenceAhAreaDaPrimeiraInstancia(ProfissionalSistema conselheiro)
        {
            return ProcessoAutoInfracao.ProcessoAIJulgamentoValido.NivelInstanciaValorID ==
                   ENivelInstanciaProcesso.Segunda_Instância
                   && ProcessoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora
                       .TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Plenário_do_CREA___MS
                   && ProcessoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Any(x =>
                       x.NivelInstanciaValorID == ENivelInstanciaProcesso.Primeira_Instância
                       && x.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Câmara
                       && conselheiro.PessoasAreasValidas.Any(t => t.AreaID == x.ProcessoAIInstanciaJulgadora.AreaID));

        }

        internal bool EstaNoPlenarioNaSegundaInstanciaEAnalistaTecnicoRealizouParecerNaPrimeiraInstancia(int analistaTecnicoPessoaID)
        {
            return ProcessoAutoInfracao.ProcessoAIJulgamentoValido.NivelInstanciaValorID ==
                   ENivelInstanciaProcesso.Segunda_Instância
                   && ProcessoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora
                       .TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Plenário_do_CREA___MS
                   && ProcessoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Any(x =>
                       x.NivelInstanciaValorID == ENivelInstanciaProcesso.Primeira_Instância
                       && x.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Câmara
                       && x.InstrucaoTecnica != null && x.InstrucaoTecnica.AnalistaTecnicoPessoaID == analistaTecnicoPessoaID);

        }

        internal void InformarResultadoDaDistribuicao(ProcessoAutoInfracao processoAI, int usuarioID)
        {
            if (processoAI.EhValido)
                DataDistribuicao = Now;
            else
                MensagemErroDistribuicao = processoAI.ObterMensagensPorExtenso();

            ProcessoAutoInfracao.UsuarioBloqueioDistribuicaoID = null;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        internal void VerificaSePodeRealizarAtribuicao(ProfissionalSistema profissionalSistema)
        {
            EstadoValido();

            if(ProcessoAIDistribuicaoLoteProfissionalID.HasValue)
                AdicionarQuebraDeRegra($"Processo {ObterProtocoloDoProcessoAI()} já foi atribuido para {ProfissionalDistribuicao?.Conselheiro?.Nome}!");

            if (DistribuicaoEmLote.TipoDistribuicaoValorID == ETipoDistribuicao.Relato)
            {
                if (EstaNoPlenarioNaSegundaInstanciaEOConselheiroPertenceAhAreaDaPrimeiraInstancia(profissionalSistema))
                    AdicionarQuebraDeRegra($"O prossso {ObterProtocoloDoProcessoAI()} está na {ENivelInstanciaProcesso.Segunda_Instância.Descricao()} - {ETipoInstanciaJulgadora.Plenário_do_CREA___MS.Descricao()} o concelheiro {profissionalSistema.Nome} pertence a câmara que julgou a {ENivelInstanciaProcesso.Primeira_Instância.Descricao()}!");

                if (ConselheiroSeDeclarouImpedidoOuSuspeicao(profissionalSistema.PessoaID))
                    AdicionarQuebraDeRegra($"O conselheiro se declarou {ProcessoAutoInfracao.SituacaoValorID.Descricao()} no processo {ObterProtocoloDoProcessoAI()}!");
            }

            if (DistribuicaoEmLote.TipoDistribuicaoValorID == ETipoDistribuicao.Instrução_técnica)
            {
              if(EstaNoPlenarioNaSegundaInstanciaEAnalistaTecnicoRealizouParecerNaPrimeiraInstancia(profissionalSistema.PessoaID))
                  AdicionarQuebraDeRegra($"O prossso {ObterProtocoloDoProcessoAI()} está na {ENivelInstanciaProcesso.Segunda_Instância.Descricao()} - {ETipoInstanciaJulgadora.Plenário_do_CREA___MS.Descricao()} o analista {profissionalSistema.Nome} foi quem instruiu o processo na {ENivelInstanciaProcesso.Primeira_Instância.Descricao()}!");

              if (AnalistaTecnicoSeDeclarouImpedidoOuSuspeicao(profissionalSistema.PessoaID))
                  AdicionarQuebraDeRegra($"O analista se declarou {ProcessoAutoInfracao.SituacaoValorID.Descricao()} no processo {ObterProtocoloDoProcessoAI()}!");
            }
        }

        private string ObterProtocoloDoProcessoAI()
        {
            return ProcessoAutoInfracao?.ProcessoAdministrativo?.NumeroProtocoloFormatado;
        }


        public override bool EstadoValido()
        {
            if (ProcessoAutoInfracaoID <= 0)
                AdicionarQuebraDeRegra("Informe o Processo de Auto de Infração!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Situação não foi informada!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Usuário de cadastro não foi informado!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Data de cadastro não foi informada!");

            return EhValido;
        }

        private void InformarProcessoAI(ProcessoAutoInfracao processoAI, int usuarioID)
        {
            if (processoAI.EstaBloqueadoParaDistribuicao()) return;

            ProcessoAutoInfracao = processoAI;
            ProcessoAutoInfracaoID = processoAI.ProcessoAutoInfracaoID;
            ProcessoAutoInfracao.InformarUsuarioBloqueioDistribuicao(usuarioID);
        }
    }
}
