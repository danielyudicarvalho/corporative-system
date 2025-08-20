namespace Domain.Logic.Entities.Tarefa
{
    using static System.DateTime;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Commons.Util;
    using Architecture;
    using ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Administracao;
    using Autenticacao;
    using Cadastro.Arquivo;
    public class Apontamento : BaseEntity
    {
        public TimeSpan DuracaoExpediente => new TimeSpan(06, 00, 00);
        public Apontamento() { }
        public Apontamento(Servico servicoAnterior, Servico servicoNovo, Apontamento ultimoApontamento, Usuario usuarioCadastro)
        {
            Servico = servicoNovo;
            ServicoID = servicoNovo.ServicoID;
            ServicoAnterior = servicoAnterior;
            ServicoAnteriorID = servicoAnterior.ServicoID;
            Area = ultimoApontamento.Area;
            AreaID = ultimoApontamento.AreaID;
            Usuario = ultimoApontamento.Usuario;
            UsuarioID = ultimoApontamento.UsuarioID;
            SituacaoValorApontamentoID = ESituacao.PENDENTE;
            SituacaoValorAcaoID = ultimoApontamento.SituacaoValorAcaoID;
            DataCadastro = Now;
            UsuarioCadastro = usuarioCadastro;
            UsuarioCadastroID = usuarioCadastro?.UsuarioID ?? 0;
        }

        public int ApontamentoID { get; set; }
        public int TarefaID { get; set; }
        public ESituacao SituacaoValorApontamentoID { get; set; }
        public ESituacaoAcaoApontamento SituacaoValorAcaoID { get; set; }
        public EPrioridade? PrioridadeValorID { get; set; }
        public int? PrevisaoDeAtendimento { get; set; }
        public int? ApontamentoPaiID { get; set; }
        public int? UsuarioID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int AreaID { get; set; }
        public int? ServicoID { get; set; }
        public int? ServicoAnteriorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataApontamento { get; set; }
        public TimeSpan? HoraGastaApontamento { get; set; }
        public string Descricao { get; set; }

        public virtual Tarefa Tarefa { get; set; }
        public virtual Servico Servico { get; set; }
        public virtual Servico ServicoAnterior { get; set; }
        public virtual Area Area { get; set; }
        public virtual Usuario Usuario { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Apontamento ApontamentoPai { get; set; }

        public virtual ICollection<Apontamento> ApontamentosFilhos { get; set; } = new List<Apontamento>();
        public List<Anexo> Anexos { get; set; } = new List<Anexo>();

        internal bool SituacaoEncerraTarefa()
        {
            return new[]{
                ESituacaoAcaoApontamento.ENCERRADA,
                ESituacaoAcaoApontamento.ENCERRADA_POR_FALTA_DE_INTERAÇÃO,
                ESituacaoAcaoApontamento.ENCERRADA_SEM_SOLUÇÃO_DO_PROBLEMA,
                ESituacaoAcaoApontamento.NÃO_AUTORIZADA
            }.Contains(SituacaoValorAcaoID);
        }

        public bool PodeInteragir()
        {
            return SituacaoValorApontamentoID != ESituacao.CANCELADO;
        }

        public TimeSpan ObterTempoDecorrido()
        {
            var tempoDecorrido = new TimeSpan();
            return Tarefa.Apontamentos.Where(a => a.HoraGastaApontamento.HasValue).Aggregate(tempoDecorrido, (current, a) => current + a.HoraGastaApontamento.Value);
        }

        public override bool EstadoValido()
        {
            if (SituacaoValorApontamentoID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (SituacaoValorAcaoID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação da Ação!");

            if (AreaID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Área!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            return EhValido;
        }

        public void VerificaSePodeVisualizarApontamento(UsuarioLogado usuarioLogado)
        {
            if (usuarioLogado.PertenceAhArea(AreaID) || UsuarioID == usuarioLogado.UsuarioID || Area?.AreaPaiID != null && usuarioLogado.PertenceAhArea(Area.AreaPaiID.Value)) return;

            AdicionarQuebraDeRegra($"O usuário {usuarioLogado.Nome}, não pode interagir na tarefa {TarefaID}!");
        }

        public void VerificaSePodeAtribuir(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeVisualizarApontamento(usuarioLogado);
            if (!EhValido) return;

            if (Tarefa.SituacaoValorID == ESituacaoTarefa.ATIVA) return;

            AdicionarQuebraDeRegra($"Não é possível interagir em tarefas com a situação tarefa {Tarefa.SituacaoValorID.Descricao()}!");
        }

        public void VerificaSePodeTransferir(int areaID, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeInteragir(usuarioLogado);
            if (!EhValido) return;

            if (areaID != AreaID) return;

            AdicionarQuebraDeRegra("A área da transferência não pode ser a mesma da origem!");
        }

        public void VerificaSePodeAutorizar(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeInteragir(usuarioLogado);
            if (!EhValido) return;

            if (SituacaoValorAcaoID == ESituacaoAcaoApontamento.AGUARDANDO_APROVAÇÃO) return;

            AdicionarQuebraDeRegra("Apontamento não possui pendência de autorização!");
        }

        public bool PodeAutorizar(UsuarioLogado usuarioLogado)
        {
            if (!EhValido) return false;
            var mensagensAnteriores = new List<Mensagem>(ObterMensagens());

            VerificaSePodeAutorizar(usuarioLogado);
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            return false;
        }

        public bool PodeInteragir(UsuarioLogado usuarioLogado)
        {
            if (!EhValido) return false;
            var mensagensAnteriores = new List<Mensagem>(ObterMensagens());

            VerificaSePodeInteragir(usuarioLogado);
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            return false;
        }

        public bool PodeAtribuir(UsuarioLogado usuarioLogado)
        {
            if (!EhValido) return false;
            var mensagensAnteriores = new List<Mensagem>(ObterMensagens());

            VerificaSePodeAtribuir(usuarioLogado);
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            return false;
        }

        public void VerificaSePodeInteragir(UsuarioLogado usuarioLogado)
        {
            if (!new[] { ESituacao.PENDENTE, ESituacao.AGUARDANDO_RESPOSTA }.Contains(SituacaoValorApontamentoID))
            {
                AdicionarQuebraDeRegra("Acesso negado!");
                return;
            }

            if (UsuarioID.HasValue && UsuarioID != usuarioLogado.UsuarioID)
            {
                AdicionarQuebraDeRegra($"O usuário {usuarioLogado.Nome}, não pode interagir na tarefa {TarefaID}!");
                return;
            }

            if (Area.PessoasAreasAtivas.Any(x => x.PessoaID == usuarioLogado.PessoaID) || Area.AreaPai != null && Area.AreaPai.PessoasAreasAtivas.Any(x => x.PessoaID == usuarioLogado.PessoaID)) return;

            AdicionarQuebraDeRegra("A ocorrência não pertence a sua área!");
        }

        public bool EstadoValidoIterar()
        {
            if (string.IsNullOrWhiteSpace(Descricao))
                AdicionarQuebraDeRegra("Informe a descrição da atividade realizada.");

            if (DataApontamento == null)
                AdicionarQuebraDeRegra("Informe a data de interação com a atividade.");

            if (DataApontamento != null && DataApontamento > Today)
                AdicionarQuebraDeRegra("A data da interação não pode ser maior que a data atual.");

            if (HoraGastaApontamento == null || HoraGastaApontamento == new TimeSpan(0, 0, 0))
                AdicionarQuebraDeRegra("Informe a hora gasta na atividade.");

            if (HoraGastaApontamento != null && HoraGastaApontamento.Value > DuracaoExpediente)
                AdicionarQuebraDeRegra("A quantidade de hora(s) gasta com a atividade não pode ser maior que 6.");

            if (HoraGastaApontamento != null && HoraGastaApontamento.Value.Hours < 0)
                AdicionarQuebraDeRegra("A quantidade de hora(s) gasta com a atividade não pode ser menor que 0.");

            if (PrioridadeValorID == null)
                AdicionarQuebraDeRegra("Informe a prioridade da ocorrência.");

            return EhValido;
        }

        internal void ConfiguarSituacaoApontamentoParaInteirar()
        {
            switch (SituacaoValorAcaoID)
            {
                case ESituacaoAcaoApontamento.AGUARDANDO_FORNECEDOR:
                case ESituacaoAcaoApontamento.AGUARDANDO_RESPOSTA:
                case ESituacaoAcaoApontamento.EM_ANDAMENTO:
                case ESituacaoAcaoApontamento.TRANSFERIDA:
                case ESituacaoAcaoApontamento.AUTORIZADA:
                case ESituacaoAcaoApontamento.PENDENTE:
                    SituacaoValorApontamentoID = ESituacao.PENDENTE;
                    break;
                case ESituacaoAcaoApontamento.ENCERRADA:
                case ESituacaoAcaoApontamento.ENCERRADA_POR_FALTA_DE_INTERAÇÃO:
                case ESituacaoAcaoApontamento.ENCERRADA_SEM_SOLUÇÃO_DO_PROBLEMA:
                case ESituacaoAcaoApontamento.NÃO_AUTORIZADA:
                    SituacaoValorApontamentoID = ESituacao.ENCERRADA;
                    break;
                default:
                    SituacaoValorApontamentoID = ESituacao.PENDENTE;
                    break;
            }
        }
        internal void Autorizar(ESituacaoAcaoApontamento situacaoValorAcaoID, string descricao, int usuarioID)
        {
            var apontamento = new Apontamento
            {
                SituacaoValorAcaoID = situacaoValorAcaoID,
                SituacaoValorApontamentoID = ESituacao.ENCERRADA,
                AreaID = AreaID,
                DataCadastro = Now,
                TarefaID = TarefaID,
                Descricao = string.IsNullOrWhiteSpace(descricao) ? null : descricao,
                UsuarioCadastroID = usuarioID
            };

            if(apontamento.EstadoValido())
                ApontamentosFilhos.Add(apontamento);
            else
                AdicionarQuebrasDeRegra(apontamento.ObterMensagens());
        }


    }
}