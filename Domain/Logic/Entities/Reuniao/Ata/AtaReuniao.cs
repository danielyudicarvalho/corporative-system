namespace Domain.Logic.Entities.Reuniao.Votacao
{
    using System;
    using System.Linq;
    using System.Text;
    using Commons.Util;
    using ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using Ata;
    using System.Collections.Generic;
    public partial class Reuniao
    {
        public bool PodeGerarAta()
        {
            return SituacaoValorID == ESituacaoReuniao.ENCERRADA && !PossuiAtaValidaGerada();
        }
        internal void VerificaSePodeGerarAta()
        {
            VerificaSeEstaComSituacao(ESituacaoReuniao.ENCERRADA);

            if (PossuiAtaValidaGerada())
                AdicionarQuebraDeRegra("Já existe uma ata gerada para esta reunião!");
        }
        internal void GerarAta(int usuarioID)
        {
            VerificaSePodeGerarAta();

            if (!EhValido) return;

            var str = new StringBuilder(Pauta.Agenda.FinalidadeValorID == EFinalidadeReuniao.Plenária ? $"Às {DataCadastro.Hour}h {DataCadastro.Minute}min ({DataCadastro.Hour.EscreverValorInteiroPorExtenso().ToLower()} horas e {DataCadastro.Minute.EscreverValorInteiroPorExtenso().ToLower()} minutos) de {DataCadastro.Day.EscreverValorInteiroPorExtenso().ToLower()} de {DataCadastro.ToString("MMMM").ToLower()} de {DataCadastro.Year.EscreverValorInteiroPorExtenso().ToLower()}, na Sede do Crea-MS, na Sala de Sessões Engenheiro Civil Euclydes de Oliveira, na Rua Sebastião Taveira, 268, nesta cidade de Campo Grande, Estado de Mato Grosso do Sul, reuniu-se o Plenário do Crea-MS, em sua {Convert.ToInt32(Pauta.Agenda.Numero).toExtensoIntOrdinalFeminino()} ({Pauta.Agenda.Numero}ª) Sessão {Pauta.Agenda.TipoReuniaoValorID.Descricao()}, convocada nos termos regimentais, sob a Presidência da {ParticipantesAtivos.FirstOrDefault(x => x.AcaoValorID == EAcaoParticipanteReuniao.Preside)?.ObterParticipanteComTitulo()}."
                : Pauta.Agenda.FinalidadeValorID == EFinalidadeReuniao.Diretoria ? $"Às {DataCadastro.Hour}h {DataCadastro.Minute}min ({DataCadastro.Hour.EscreverValorInteiroPorExtenso().ToLower()} horas e {DataCadastro.Minute.EscreverValorInteiroPorExtenso().ToLower()} minutos) de {DataCadastro.Day.EscreverValorInteiroPorExtenso().ToLower()} de {DataCadastro.ToString("MMMM").ToLower()} de {DataCadastro.Year.EscreverValorInteiroPorExtenso().ToLower()}, na Sede do Crea-MS, na Rua Sebastião Taveira, 268, nesta cidade de Campo Grande, Estado de Mato Grosso do Sul, reúne-se a Diretoria em sua {Convert.ToInt32(Pauta.Agenda.Numero).toExtensoIntOrdinalFeminino()} ({Pauta.Agenda.Numero}ª) Reunião {Pauta.Agenda.TipoReuniaoValorID.Descricao()}, convocada nos termos regimentais, sob a Presidência da {ParticipantesAtivos.FirstOrDefault(x => x.AcaoValorID == EAcaoParticipanteReuniao.Preside)?.ObterParticipanteComTitulo()}."
                : $"Às {DataCadastro.Hour}h {DataCadastro.Minute}min ({DataCadastro.Hour.EscreverValorInteiroPorExtenso().ToLower()} horas e {DataCadastro.Minute.EscreverValorInteiroPorExtenso().ToLower()} minutos) de {DataCadastro.Day.EscreverValorInteiroPorExtenso().ToLower()} de {DataCadastro.ToString("MMMM").ToLower()} de {DataCadastro.Year.EscreverValorInteiroPorExtenso().ToLower()}, na Sede do Crea-MS, na Rua Sebastião Taveira, 268, nesta cidade de Campo Grande, Estado de Mato Grosso do Sul, reuniu-se a {Pauta.Agenda.Area.DescricaoComSigla}, em sua {Convert.ToInt32(Pauta.Agenda.Numero).toExtensoIntOrdinalFeminino()} ({Pauta.Agenda.Numero}ª) Reunião {Pauta.Agenda.TipoReuniaoValorID.Descricao()}, sob a Coordenação do Conselheiro {ParticipantesAtivos.FirstOrDefault(x => x.AcaoValorID == EAcaoParticipanteReuniao.Preside)?.ObterParticipanteComTitulo()}.");

            foreach (var item in Itens.Where(i => i.Nivel == 1).OrderBy(x => x.Ordem))
            {
                str.Append($" {item.ObterResumoParaAta()}");
                if (item.Filhos.Any())
                    str = ObterResumoFilhos(str, item.Filhos);
            }

            str.Append($" {ObterRodapeDaAta()}");

            var ata = new ReuniaoAta(ObterTituloDaAta(), str.ToString(), usuarioID);

            if (ata.EstadoValido())
                Atas.Add(ata);
            else
                AdicionarQuebrasDeRegra(ata.ObterMensagens());
        }

        private StringBuilder ObterResumoFilhos(StringBuilder str, IEnumerable<ReuniaoItem> items)
        {
            foreach (var item in items.OrderBy(x => x.Ordem))
            {
                str.Append($" {item.ObterResumoParaAta()}");
                if (item.Filhos.Any())
                    ObterResumoFilhos(str, item.Filhos);
            }

            return str;
        }

        private string ObterTituloDaAta()
        {
            if (new[] { EFinalidadeReuniao.Plenária, EFinalidadeReuniao.Diretoria }.Contains(Pauta.Agenda.FinalidadeValorID))
            {
                return $"Ata da {Pauta.ObterAssunto()}, do Conselho Regional de Engenharia, e Agronomia de Mato Grosso do Sul, realizada em {DataCadastro.ToString("dd 'de' MMMM 'de' yyyy")}.";
            }

            return $"Súmula da Reunião {Pauta?.Agenda?.TipoReuniaoValorID.Descricao()} n. {Pauta?.Agenda?.Numero} da {Pauta?.Agenda?.Area?.Descricao} - {Pauta?.Agenda?.Area?.Sigla} do Conselho Regional de Engenharia e Agronomia de Mato Grosso do Sul, realizada em {DataCadastro.ToString("dd 'de' MMMM 'de' yyyy")}.";
            
        }

        private string ObterRodapeDaAta()
        {
            if (Pauta.Agenda.FinalidadeValorID == EFinalidadeReuniao.Plenária || Pauta.Agenda.FinalidadeValorID == EFinalidadeReuniao.Diretoria)
                return $"Na sequência a Senhora Presidente da Mesa Diretora do Plenário, Engenheiro(a) XXXXXXXXXXXXXXX, agradeceu a todos os Conselheiros Regionais e nada mais havendo a tratar encerrou a Sessão às {ObterDataDeEncerramento().Hour}h {ObterDataDeEncerramento().Minute}min ({ObterDataDeEncerramento().Hour.EscreverValorInteiroPorExtenso().ToLower()} horas e {ObterDataDeEncerramento().Minute.EscreverValorInteiroPorExtenso().ToLower()} minutos). Assim, coube a mim, Engenheiro XXXXXXXX, 1º Diretor-Administrativo, lavrar a presente ata, que após aprovada será assinada por quem de direito, de conformidade com o art. 23, do Regimento do CREA-MS.";

            return $"Nada mais havendo a tratar, o Senhor Coordenador Engenheiro XXXXXXXXXXXXX encerrou os trabalhos às {ObterDataDeEncerramento().Hour}h {ObterDataDeEncerramento().Minute}min ({ObterDataDeEncerramento().Hour.EscreverValorInteiroPorExtenso().ToLower()} horas e {ObterDataDeEncerramento().Minute.EscreverValorInteiroPorExtenso().ToLower()} minutos). E para constar, eu XXXXXXX, Coordenador Adjunto da Câmara, fiz digitar a presente Súmula que após lida e aprovada e será assinada por mim e demais membros presentes à reunião, de conformidade com o art. 72, do Regimento do CREA-MS.";
        }

        private bool PossuiAtaValidaGerada()
        {
            return Atas.Any(x => x.SituacaoValorID != ESituacaoReuniaoAta.CANCELADO);
        }
    }
}
