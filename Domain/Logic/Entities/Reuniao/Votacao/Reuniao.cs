namespace Domain.Logic.Entities.Reuniao.Votacao
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Ata;
    using Cadastro.PF.Profissional;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Reuniao;
    using Processo.Administrativo;
    using Pauta;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public partial class Reuniao : BaseEntity
    {
        public Reuniao() { }

        public Reuniao(ReuniaoPauta pauta, ProfissionalSistema presidenteOuVicePresidente, List<ProfissionalSistemaConselheiro> conselheiros, int usuarioID)
        {
            var participantes = GerarListaDeParticipantesDosConselheiros(pauta, conselheiros, usuarioID);
            participantes.Add(new ReuniaoParticipante(presidenteOuVicePresidente, pauta.ConvocacaoValida.ConvocadosAtivos.FirstOrDefault(c => c.PessoaFisicaID == presidenteOuVicePresidente.PessoaID), usuarioID));

            ConfigurarReuniaoPeloConstrutor(pauta, participantes, usuarioID);
        }

        public Reuniao(ReuniaoPauta pauta, List<ProfissionalSistemaConselheiro> conselheiros, int usuarioID)
        {
            ConfigurarReuniaoPeloConstrutor(pauta, GerarListaDeParticipantesDosConselheiros(pauta, conselheiros, usuarioID), usuarioID);
        }

        public Reuniao(ReuniaoPauta pauta, ProfissionalSistema presidenteOuVicePresidente, List<PessoaArea> pessoasArea, int usuarioID)
        {
            var participantes = pessoasArea.Select(pessoaArea => new ReuniaoParticipante(pessoaArea, pauta.ConvocacaoValida.ConvocadosAtivos.FirstOrDefault(c => c.PessoaFisicaID == pessoaArea.PessoaID), pauta.Agenda.FinalidadeValorID, usuarioID)).ToList();
            participantes.Add(new ReuniaoParticipante(presidenteOuVicePresidente, pauta.ConvocacaoValida.ConvocadosAtivos.FirstOrDefault(c => c.PessoaFisicaID == presidenteOuVicePresidente.PessoaID), usuarioID));

            ConfigurarReuniaoPeloConstrutor(pauta, participantes, usuarioID);
        }

        public Reuniao(ReuniaoPauta pauta, List<PessoaArea> pessoasArea, int usuarioID)
        {
            ConfigurarReuniaoPeloConstrutor(pauta, pessoasArea.Select(pessoaArea => new ReuniaoParticipante(pessoaArea, pauta.ConvocacaoValida.ConvocadosAtivos.FirstOrDefault(c => c.PessoaFisicaID == pessoaArea.PessoaID), pauta.Agenda.FinalidadeValorID, usuarioID)).ToList(), usuarioID);
        }

        public int ReuniaoID { get; set; }
        public Guid Codigo { get; set; }
        public int ReuniaoPautaID { get; set; }
        public int QuantidadeQuorum { get; set; }
        public ESituacaoReuniao SituacaoValorID { get; set; }
        public int? UltimoNumeroDecisao { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public int TotalDeVotacoesValidas { get; set; }

        // public int? ReuniaoAtaID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }


        //public virtual ReuniaoAta Ata { get; set; }
        public virtual ReuniaoPauta Pauta { get; set; }
        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual ICollection<ReuniaoSituacao> Situacoes { get; set; } = new List<ReuniaoSituacao>();
        public virtual ICollection<ReuniaoParticipante> Participantes { get; set; } = new List<ReuniaoParticipante>();
        public virtual ICollection<ReuniaoItem> Itens { get; set; } = new List<ReuniaoItem>();
        public virtual ICollection<ReuniaoVotacao> Votacoes { get; set; } = new List<ReuniaoVotacao>();
        public virtual ICollection<ReuniaoAta> Atas { get; set; } = new List<ReuniaoAta>();
        public IEnumerable<ReuniaoParticipante> ParticipantesComSituacao(ESituacaoReuniaoParticipante situacao) => Participantes.Where(x => x.SituacaoValorID == situacao);
        public IEnumerable<ReuniaoVotacao> VotacoesComSituacao(ESituacaoReuniaoVotacao situacao) => Votacoes.Where(x => x.SituacaoValorID == situacao);

        public IEnumerable<ReuniaoParticipante> ParticipantesAtivos => Participantes.Where(x => x.SituacaoValorID == ESituacaoReuniaoParticipante.ATIVO);
        public IEnumerable<ReuniaoItem> ItensAtivos => Itens.Where(x => x.SituacaoValorID == ESituacaoReuniaoItem.ATIVO);


        internal int ObterQuantidadeQuorumParaVotar() 
        {
            return new[] { EFinalidadeReuniao.Plenária, EFinalidadeReuniao.Diretoria }.Contains(ObterFinalidade()) ? QuantidadeQuorum : (QuantidadeQuorum - 1);

        }

        internal EFinalidadeReuniao ObterFinalidade() 
        {
            return Pauta?.Agenda?.FinalidadeValorID ?? 0;
        }
        internal ESituacaoReuniao[] SituacoesQuePermitemEncerramento()
        {
            return new[]
            {
                ESituacaoReuniao.EM_ANDAMENTO, ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM
            };
        }

        public int QuantidadeDoisTercosDosParticipantesAptosAVotar()
        {
            return Convert.ToInt32(ParticipantesAtivos.Count(p => p.EhEfetivo && p.AcaoValorID != EAcaoParticipanteReuniao.Preside) / 3.0 * 2);
        }

        public List<ReuniaoItem> ObterGrupoDeItensParaVotacao()
        {
            return ItensAtivos.Where(x => x.Filhos.Any(f => f.SituacaoValorID == ESituacaoReuniaoItem.ATIVO && !f.Filhos.Any())).OrderBy(x => x.OrdemCompleta).ToList();
        }


        internal DateTime ObterDataDeEncerramento()
        {
            return Situacoes.LastOrDefault(s => s.SituacaoValorID == ESituacaoReuniao.ENCERRADA)?.DataCadastro ?? MinValue;
        }

        public List<Select2> ObterGrupoDeItensParaVotacaoSelec2()
        {
            var lista = new List<Select2>();

            var grupos = ObterGrupoDeItensParaVotacao();

            foreach (var grupo in grupos)
            {
                var pai = grupo.ItemPai;

                while (pai != null)
                {
                    if (!lista.Any(t => t.id.Equals(pai.ReuniaoItemID)))
                    {
                        lista.Add(new Select2(pai.ReuniaoItemID, pai.ObterOrdemComResumoRemovendoHtml()));
                        pai = pai.ItemPai;
                    }
                    else
                        break;
                }
                lista.Add(new Select2(grupo.ReuniaoItemID, grupo.ObterOrdemComResumoRemovendoHtml()));
            }

            return lista.OrderBy(x => x.text).ToList();
        }



        public List<ReuniaoItem> ObterItensAtivosParaVotacaoPorReuniaoItemPaiID(int reuniaoItemPaiID)
        {
            var lista = new List<ReuniaoItem>();

            foreach (var item in ItensAtivos.Where(x => x.ReuniaoItemPaiID == reuniaoItemPaiID))
            {
                if(item.Filhos.Any())
                    lista = ObterFilhos(lista,item).ToList();
                else
                    lista.Add(item);
            }
            return lista.Where(x=>x.SituacaoValorID == ESituacaoReuniaoItem.ATIVO).OrderBy(x=>x.Ordem).ToList();

        }

        private IEnumerable<ReuniaoItem> ObterFilhos(List<ReuniaoItem> lista,ReuniaoItem item)
        {

            foreach (var no in item.Filhos)
            {
                if (no.Filhos.Any())
                     ObterFilhos(lista,no);
                else
                    lista.Add(no);
            }

            return lista;
        }


        public List<ReuniaoParticipante> ObterParticipantesAptosVotar()
        {
            return ParticipantesAtivos.Where(x => x.AcaoValorID == EAcaoParticipanteReuniao.Vota).ToList();
        }


        public List<ReuniaoParticipante> ObterParticipantesAptosParticiparDaVerificacaoDoQuorum()
        {
            if(new[] { EFinalidadeReuniao.Plenária, EFinalidadeReuniao.Diretoria }.Contains(ObterFinalidade()))
                return ParticipantesAtivos.Where(x => x.AcaoValorID == EAcaoParticipanteReuniao.Vota).ToList();

            return ParticipantesAtivos.Where(x => x.AcaoValorID == EAcaoParticipanteReuniao.Vota || x.AcaoValorID == EAcaoParticipanteReuniao.Preside).ToList();
        }


        public List<ReuniaoParticipante> ObterParticipantesPresentesNaVerificacaoDoQuorum()
        {
            return ParticipantesAtivos.Where(x => x.SituacaoQuorumValorID == ESituacaoQuorumParticipante.PRESENTE).ToList();
        }

        public List<ReuniaoParticipante> ObterConvocadosAusenciaJustificada()
        {
            return ParticipantesAtivos.Where(x => x.SituacaoQuorumValorID == ESituacaoQuorumParticipante.NÃO_PARTICIPOU
                                                  && !x.Votacoes.Any() && x.Convocado?.Justificativa != null).ToList();
        }

        public List<ReuniaoParticipante> ObterConvocadosAusenciaNaoJustificada()
        {
            return ParticipantesAtivos.Where(x => x.SituacaoQuorumValorID == ESituacaoQuorumParticipante.NÃO_PARTICIPOU
                                                  && !x.Votacoes.Any() && x.Convocado?.Justificativa == null).ToList();
        }


        public List<ReuniaoItem> ObterItensPorIDs(IList<int> itensIDs)
        {
            return Itens.Where(x => itensIDs.Contains(x.ReuniaoItemID)).ToList();
        }

        public override bool EstadoValido()
        {
            if (Codigo == Guid.Empty)
                AdicionarQuebraDeRegra("Obrigatório informar a código!");

            if (SituacaoValorID <= 0 || !Situacoes.Any())
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");
            else
                Situacoes.ToList().Where(s => !s.EstadoValido()).ToList().ForEach(situacao => AdicionarQuebrasDeRegra(situacao.ObterMensagens()));

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (!Participantes.Any())
                AdicionarQuebraDeRegra("Obrigatório informar os participantes!");
            else if (new[] { EFinalidadeReuniao.Plenária, EFinalidadeReuniao.Câmara_especializada }.Contains(Pauta.Agenda.FinalidadeValorID) && Participantes.All(p => p.Conselheiro == null))
                AdicionarQuebraDeRegra("Obrigatório informar ao menos um conselheiro!");
            else if (new[] { EFinalidadeReuniao.Comissão, EFinalidadeReuniao.Diretoria }.Contains(Pauta.Agenda.FinalidadeValorID) && Participantes.All(p => p.PessoaArea == null))
                AdicionarQuebraDeRegra("Obrigatório informar ao menos um integrante!");
            else
                Participantes.ToList().Where(p => !p.EstadoValido()).ToList().ForEach(participante => AdicionarQuebrasDeRegra(participante.ObterMensagens()));

            if (QuantidadeQuorum <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a quantidade necessária quórum!");

            if (!Itens.Any())
                AdicionarQuebraDeRegra("Obrigatório informar os itens!");
            else
                Itens.ToList().Where(i => !i.EstadoValido()).ToList().ForEach(item => AdicionarQuebrasDeRegra(item.ObterMensagens()));

            return EhValido;
        }

        public bool PodeSerCancelada()
        {
            return SituacaoValorID == ESituacaoReuniao.INICIADA;
        }

        public bool PodeSerEncerrada()
        {
            return SituacoesQuePermitemEncerramento().Contains(SituacaoValorID);
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniao.INICIADA);
            if (!EhValido) return;

            AtribuirSituacao(ESituacaoReuniao.CANCELADA, usuarioID);
        }

        internal void Encerrar(int usuarioID)
        {
            VerificaSeEstaComSituacao(SituacoesQuePermitemEncerramento());

            if (Votacoes.Any(x => x.SituacaoNaoPermiteEncerrarReuniao()))
                AdicionarQuebraDeRegra("Existe votação em andamento, para encerrar a reunião é necessário finalizar ou cancelar a votação!");

            if (!EhValido) return;

            AtribuirSituacao(ESituacaoReuniao.ENCERRADA, usuarioID);

            GerarListaDePresenca();
        }

        internal void ConfirmarPresenca(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM);

            if (!EhValido) return;

            var participarnte = ParticipantesAtivos.FirstOrDefault(x => x.UsuarioID == usuarioID);

            if (participarnte == null)
            {
                AdicionarQuebraDeRegra("Participante não encontrado!");
                return;
            }

            participarnte.ConfirmarPresenca(usuarioID);

            if (participarnte.EhValido) return;

            AdicionarQuebrasDeRegra(participarnte.ObterMensagens());
        }

        internal void ParticiparVotacao(Guid codigo, bool participar, int usuarioID)
        {
            VerificaSePodePresidirReuniaoOuParticiparVotacao();
            if (!EhValido) return;

            var participante = ParticipantesAtivos.FirstOrDefault(p => p.Codigo == codigo);
            if (participante == null)
            {
                AdicionarQuebraDeRegra("Não foi possível localizar o participante!");
                return;
            }

            if (participar)
            {
                if (participante.AcaoValorID == EAcaoParticipanteReuniao.Preside)
                {
                    AdicionarQuebraDeRegra($"Não é permitido que {participante.Usuario?.Nome} participe da votação porque {participante.Usuario?.PessoaFisica?.ObterVogalDeAcordoComSexo()?.ToLower()} mesm{participante.Usuario?.PessoaFisica?.ObterVogalDeAcordoComSexo()?.ToLower()} preside a reunião!");
                    return;
                }

                if (participante.Efetivo != null && participante.Efetivo.AcaoValorID == EAcaoParticipanteReuniao.Vota)
                {
                    AdicionarQuebraDeRegra($"Não é permitido que {participante.Usuario?.Nome} participe da votação quando o efetivo já está participando!");
                    return;
                }

                if (participante.Efetivo == null && ParticipantesAtivos.Any(p => p.ReuniaoParticipanteEfetivoID == participante.ReuniaoParticipanteID && p.AcaoValorID == EAcaoParticipanteReuniao.Vota))
                {
                    AdicionarQuebraDeRegra($"Não é permitido que {participante.Usuario?.Nome} participe da votação quando o suplente já está participando!");
                    return;
                }

                var qtdEfetivosNaoVotam = ParticipantesAtivos.Count(p => p.AcaoValorID == EAcaoParticipanteReuniao.Não_Vota && p.EhEfetivo);
                var qtdSuplentesVotam = ParticipantesAtivos.Count(p => p.AcaoValorID == EAcaoParticipanteReuniao.Vota && !p.EhEfetivo);

                if ((participante.EhEfetivo && qtdEfetivosNaoVotam - 1 < qtdSuplentesVotam) || (!participante.EhEfetivo && qtdSuplentesVotam == qtdEfetivosNaoVotam))
                {
                    AdicionarQuebraDeRegra($"Não é permitido que {participante.Usuario?.Nome} participe da votação pois a quantidade de efetivos que não votam é de {qtdEfetivosNaoVotam} e a quantidade de suplentes que votam é de {qtdSuplentesVotam}!");
                    return;
                }
            }

            participante.PermitirParticiparVotacao(participar, usuarioID);
        }

        internal void PresidirReuniao(Guid codigo, int usuarioID)
        {
            VerificaSePodePresidirReuniaoOuParticiparVotacao();
            if (!EhValido) return;

            var participante = ParticipantesAtivos.FirstOrDefault(p => p.Codigo == codigo);
            if (participante == null)
            {
                AdicionarQuebraDeRegra("Não foi possível localizar o participante!");
                return;
            }

            ParticipantesAtivos.Where(p => p.AcaoValorID == EAcaoParticipanteReuniao.Preside).ToList().ForEach(p => p.PresidirReuniao(false, usuarioID));
            participante.PresidirReuniao(true, usuarioID);
            if (participante.EhValido) return;

            AdicionarQuebrasDeRegra(participante.ObterMensagens());
        }


        internal void InformarProcessoAdministrativo(int processoAdministrativoID, int usuarioID)
        {
            VerificaSePodeInformarProcessoAdministrativo();

            if (!EhValido) return;

            ProcessoAdministrativoID = processoAdministrativoID;
            InformarUsuarioDataAtualizacao(usuarioID);
        }
        private void GerarListaDePresenca()
        {
            VerificaSePodeGerarListaDePresenca();

            if (!EhValido) return;

            TotalDeVotacoesValidas = Votacoes.Count(x => x.SituacaoValorID == ESituacaoReuniaoVotacao.ENCERRADA);

            foreach (var participante in ParticipantesAtivos)
            {
                participante.RegistrarParticipacao();
            }

        }

        internal void VerificaSePodeGerarListaDePresenca()
        {
            VerificaSeEstaComSituacao(ESituacaoReuniao.ENCERRADA);

            if (ParticipantesAtivos.Any(x => x.DataListaPresenca.HasValue))
                AdicionarQuebraDeRegra("A lista de presença já foi gerada!");
        }


        internal void VerificaSePodeInformarProcessoAdministrativo()
        {
            VerificaSeEstaComSituacao(ESituacaoReuniao.ENCERRADA);

            if (!ProcessoAdministrativoID.HasValue) return;

            AdicionarQuebraDeRegra("O Processo administrativo já foi gerado!");
        }

        internal void VerificaSeEstaComSituacao(ESituacaoReuniao[] situacoes)
        {
            if (situacoes.Contains(SituacaoValorID)) return;

            AdicionarQuebraDeRegra($"A situação da reunião não é {string.Join(",", situacoes.Select(x => x.Descricao()))}!");
        }

        internal void VerificaSeEstaComSituacao(ESituacaoReuniao situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A situação da reunião não é {situacaoValorID.Descricao()}!");
        }

        public bool PossuiItemAguardandoVotacaoOuEmVotacao()
        {
            return Itens.Any(i => new[] { ESituacaoReuniaoItem.AGUARDANDO_VOTAÇÃO, ESituacaoReuniaoItem.EM_VOTAÇÃO, }.Contains(i.SituacaoValorID));
        }

        private List<ReuniaoParticipante> GerarListaDeParticipantesDosConselheiros(ReuniaoPauta pauta, List<ProfissionalSistemaConselheiro> conselheiros, int usuarioID)
        {
            var participantes = new List<ReuniaoParticipante>();
            conselheiros.ForEach(conselheiro =>
            {
                var participanteConselheiro = new ReuniaoParticipante(null, conselheiro, pauta.ConvocacaoValida.ConvocadosAtivos.FirstOrDefault(c => c.PessoaFisicaID == conselheiro.ProfissionalSistemaID),pauta.ObterAreaID(), usuarioID);
                participantes.Add(participanteConselheiro);

                var suplente = conselheiro.SuplentesAtivos.FirstOrDefault();
                if (suplente == null || conselheiros.Any(c => c.ProfissionalSistemaConselheiroID == suplente.ProfissionalSistemaConselheiroID)) return;

                participantes.Add(new ReuniaoParticipante(participanteConselheiro, suplente, pauta.ConvocacaoValida.ConvocadosAtivos.FirstOrDefault(c => c.PessoaFisicaID == suplente.ProfissionalSistemaID),pauta.ObterAreaID(), usuarioID));
            });

            return participantes;
        }
        private void AtribuirSituacao(ESituacaoReuniao situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            InformarUsuarioDataAtualizacao(usuarioID);

            var situacao = new ReuniaoSituacao(situacaoValorID, usuarioID);
            if (situacao.EstadoValido())
            {
                Situacoes.Add(situacao);
                return;
            }

            AdicionarQuebrasDeRegra(situacao.ObterMensagens());
        }
        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
        private void ConfigurarReuniaoPeloConstrutor(ReuniaoPauta pauta, List<ReuniaoParticipante> participantes, int usuarioID)
        {
            Pauta = pauta;
            Codigo = Guid.NewGuid();
            SituacaoValorID = ESituacaoReuniao.INICIADA;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            Participantes = participantes;
            QuantidadeQuorum = CalcularQuantidadeQuorum(participantes);
            Situacoes.Add(new ReuniaoSituacao(ESituacaoReuniao.INICIADA, usuarioID));

            foreach (var item in pauta.ItensAtivos.OrderBy(t => t.Nivel).ThenBy(x => x.Ordem))
            {
                var itemPai = Itens.FirstOrDefault(i => i.ReuniaoPautaItemID == item.ReuniaoPautaItemPaiID);
                Itens.Add(new ReuniaoItem(itemPai, item, usuarioID));
            }

            //pauta.ItensAtivos.ToList().ForEach(item => Itens.Add(new ReuniaoItem(Itens.FirstOrDefault(i => i.ReuniaoPautaItemID == item.ReuniaoPautaItemPaiID), item, usuarioID)));
        }

        private int CalcularQuantidadeQuorum(List<ReuniaoParticipante> participantes)
        {
            int resto;
            int qtdParticipantesCount = Math.DivRem(participantes.Count(p => p.EhEfetivo && p.AcaoValorID != EAcaoParticipanteReuniao.Preside), 2, out resto);
            return qtdParticipantesCount + 1;
        }

        private void VerificaSePodePresidirReuniaoOuParticiparVotacao()
        {
            if (!new[] { ESituacaoReuniao.INICIADA, ESituacaoReuniao.EM_ANDAMENTO }.Contains(SituacaoValorID))
            {
                AdicionarQuebraDeRegra($"A situação da reunião não é {ESituacaoReuniao.INICIADA.Descricao()} ou {ESituacaoReuniao.EM_ANDAMENTO.Descricao()}!");
                return;
            }

            if (!Itens.Any(i => i.SituacaoValorID == ESituacaoReuniaoItem.EM_VOTAÇÃO)) return;

            AdicionarQuebraDeRegra($"A reunião possui item {ESituacaoReuniaoItem.EM_VOTAÇÃO.Descricao()}!");
        }
        private void VerificaSeReuniaoEstaEmAndamentoNaoPossuindoItemAguardandoVotacaoOuEmVotacao()
        {
            VerificaSeEstaComSituacao(ESituacaoReuniao.EM_ANDAMENTO);
            if (!EhValido) return;

            if (!Itens.Any(i => new[] { ESituacaoReuniaoItem.AGUARDANDO_VOTAÇÃO, ESituacaoReuniaoItem.EM_VOTAÇÃO }.Contains(i.SituacaoValorID))) return;

            AdicionarQuebraDeRegra($"A reunião possui item {ESituacaoReuniaoItem.AGUARDANDO_VOTAÇÃO.Descricao()} ou {ESituacaoReuniaoItem.EM_VOTAÇÃO.Descricao()}!");
        }
    }
}