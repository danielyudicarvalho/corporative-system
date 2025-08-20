namespace Domain.Logic.Entities.Tarefa
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Cadastro.Arquivo;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public partial class Tarefa : BaseEntity
    {
        public int TarefaID { get; set; }
        public int AreaOrigemID { get; set; }
        public int AreaDestinoID { get; set; }
        public int ServicoID { get; set; }
        public ESituacaoTarefa SituacaoValorID { get; set; }
        public EPrioridade PrioridadeValorID { get; set; }
        public int? EmpresaProfissionalPessoaID { get; set; }
        public string Descricao { get; set; }
        public DateTime DataAbertura { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime DataPrevisaoAtendimento { get; set; }
        public string Contato { get; set; }
        public int UsuarioCadastroID { get; set; }
        public bool EhOrigemExterna { get; set; }
        public bool PossuiAnexo { get; set; }
        public bool EncerradaLida { get; set; }
        public int? UltimaTarefaAnotacaoID { get; set; }
        public int? UltimaTarefaClassificacaoID { get; set; }
        public int? UltimoApontamentoID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Area AreaOrigem { get; set; }
        public virtual Area AreaDestino { get; set; }
        public virtual Pessoa Pessoa { get; set; }
        public virtual Servico Servico { get; set; }
        public virtual TarefaAnotacao UltimaAnotacao { get; set; }
        public virtual TarefaClassificacao UltimaClassificacao { get; set; }
        public virtual Apontamento UltimoApontamento { get; set; }

        public virtual ICollection<Apontamento> Apontamentos { get; set; } = new List<Apontamento>();
        public virtual ICollection<TarefaClassificacao> Classificacoes { get; set; } = new List<TarefaClassificacao>();
        public virtual ICollection<TarefaAnotacao> Anotacoes { get; set; } = new List<TarefaAnotacao>();

        public IEnumerable<Apontamento> ApontamentosComSituacaoValorAcao(ESituacaoAcaoApontamento situacao) => Apontamentos.Where(x => x.SituacaoValorAcaoID == situacao);
        public List<Anexo> Anexos { get; set; } = new List<Anexo>();
        public TimeSpan InicioDoExpediente => new TimeSpan(12, 00, 00);
        public TimeSpan FimDoExpediente => new TimeSpan(18, 00, 00);

        public int ObterQuantidadeHorasExpediente() 
        {
            return FimDoExpediente.Subtract(InicioDoExpediente).Hours;
        }

        internal void VerificaSeEstaComSituacao(ESituacaoTarefa situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A tarefa nº {TarefaID} não está com  a situação {situacao.Descricao()}!");
        }

        internal void VerificaSePodeVisualizar(UsuarioLogado usuarioLogado)
        {
            if (UsuarioCadastroID == usuarioLogado.UsuarioID) return;

            if (!usuarioLogado.PertenceAhArea(AreaOrigemID))
                AdicionarQuebraDeRegra($"Usuário {usuarioLogado.Nome} não pertence a área de abertura da tarefa!");
        }

        internal void VerificaSePodeCancelar(int usuarioID)
        {
            if (UsuarioCadastroID != usuarioID)
                AdicionarQuebraDeRegra("Somente o usuário que cadastrou a tarefa pode fazer o cancelamento.");

            if (Apontamentos.Any() && Apontamentos.Count > 1)
                AdicionarQuebraDeRegra("Está tarefa já possui ocorrências cadastradas.");

            VerificaSeEstaComSituacao(ESituacaoTarefa.ATIVA);
        }

        public override bool EstadoValido()
        {
            ValidarServico();

            if (AreaOrigemID == 0)
                AdicionarQuebraDeRegra("Origem não informada.");

            if (AreaDestinoID == 0)
                AdicionarQuebraDeRegra("Informe o destino.");

            if (string.IsNullOrWhiteSpace(Descricao))
                AdicionarQuebraDeRegra("Informe a descrição da tarefa.");

            if (PrioridadeValorID == 0)
                AdicionarQuebraDeRegra("Informe a prioridade da tarefa.");

            if (DataAbertura == MinValue)
                AdicionarQuebraDeRegra("Informe a data de abertura.");

            if (DataAbertura > Today)
                AdicionarQuebraDeRegra("A data de abertura não pode ser superior a data atual.");

            if (DataPrevisaoAtendimento == MinValue)
                AdicionarQuebraDeRegra("Informe a data de previsão de atendimento!");

            if (DataPrevisaoAtendimento < DataAbertura)
                AdicionarQuebraDeRegra("A data de previsão de atendimento não pode ser menor que a data de abertura!");

            if (!Apontamentos.Any())
                AdicionarQuebraDeRegra("A tarefa de possuir ao menos um apontamento!");

            ValidarAutorizadores();

            if (SituacaoValorID == 0)
                AdicionarQuebraDeRegra("Informe a situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro");

            return EhValido;
        }

        internal void ValidarServico()
        {
            if (ServicoID == 0 || Servico == null)
            {
                AdicionarQuebraDeRegra("Serviço não informado!");
                return;
            }

            if (Servico.HoraPrevistaAtendimento <= 0)
                AdicionarQuebraDeRegra($"Para o serviço {Servico.Descricao} a quantidade de horas para previsão de atendimento não foi configurada.");

            if (Servico.AnexoObrigatorio && !Anexos.Any())
                AdicionarQuebraDeRegra($"Para o serviço {Servico.Descricao}  o(s) anexo(s) é(são) obrigatório(s).");

            if (Servico.EhProfissionalEmpresa && !EmpresaProfissionalPessoaID.HasValue)
                AdicionarQuebraDeRegra($"Para o serviço {Servico.Descricao} o profissional ou empresa do sistema é obrigatório.");
        }

        internal void ValidarAutorizadores()
        {
            if (Servico == null) return;

            if (!Servico.AprovadoresAtivos.Any()) return;

            foreach (var aprovador in Servico.AprovadoresAtivos)
                ValidarAutorizadorPorCargoNaArea(aprovador.CargoID, aprovador.AreaID);
        }

        public void AdicionarApontamento(Apontamento apontamento)
        {
            if (apontamento.EstadoValido())
            {
                Apontamentos.Add(apontamento);
                UltimoApontamento = apontamento;
                return;
            }

            AdicionarQuebrasDeRegra(apontamento.ObterMensagens());
        }

        public void AdicionarClassificacao(TarefaClassificacao classificacao)
        {
            if (classificacao.EstadoValido())
            {
                Classificacoes.Add(classificacao);
                UltimaClassificacao = classificacao;
                return;
            }

            AdicionarMensagens(classificacao.ObterMensagens());
            EhValido = false;
        }

        public void AdicionarAnotacao(TarefaAnotacao anotacao)
        {
            if (anotacao.EstadoValido())
            {
                Anotacoes.Add(anotacao);
                UltimaAnotacao = anotacao;
                return;
            }

            AdicionarMensagens(anotacao.ObterMensagens());
            EhValido = false;
        }

        internal void ConfigurarDataCadastroSituacaoUsuario(int usuarioID)
        {
            SituacaoValorID = ESituacaoTarefa.ATIVA;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            UltimoApontamento = null;
            PossuiAnexo = Anexos.Any();
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSePodeCancelar(usuarioID);

            if (!EhValido) return;

            SituacaoValorID = ESituacaoTarefa.CANCELADA;

            foreach (var apontamento in Apontamentos)
                apontamento.SituacaoValorApontamentoID = ESituacao.ENCERRADA;

            var apontamentoCancelamento = new Apontamento
            {
                SituacaoValorAcaoID = ESituacaoAcaoApontamento.ENCERRADA,
                SituacaoValorApontamentoID = ESituacao.CANCELADO,
                AreaID = AreaDestinoID,
                DataCadastro = Now,
                UsuarioCadastroID = usuarioID,
                Descricao = $"Tarefa cancelada pelo usuário {UsuarioCadastro?.Nome}"
            };

            AdicionarApontamento(apontamentoCancelamento);
        }

        private void ValidarAutorizadorPorCargoNaArea(int cargoID, int areaID)
        {
            if (!ApontamentosComSituacaoValorAcao(ESituacaoAcaoApontamento.AGUARDANDO_APROVAÇÃO).Any(x => x.Usuario != null && x.Usuario.PessoaFisica.PossuiCargoAtivoNaAreaOuNaAreaFilha(cargoID, areaID)))
                AdicionarQuebraDeRegra($"O aprovador com cargo {((ECargo)cargoID).Descricao()} não foi informado!");
        }
    }
}