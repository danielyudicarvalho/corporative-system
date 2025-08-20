namespace Data.Logic.Modules.Reuniao.Votacao
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Reuniao.Votacao;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Votacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    public class ReuniaoRepository : BaseRepositorio<Reuniao, ECreaContext>, IReuniaoRepository
    {
        public Reuniao ObterPorCodigo(Guid codigo)
        {
            return ObterUltimo(r => r.Codigo == codigo);
        }

        public IList<Reuniao> ObterEmAndamentoParaUsuarioID(int usuarioID)
        {
            return ObterSomente(x => new[] { ESituacaoReuniao.EM_ANDAMENTO, ESituacaoReuniao.INICIADA, ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM }.Contains(x.SituacaoValorID)
                && x.Participantes.Any(par => par.SituacaoValorID == ESituacaoReuniaoParticipante.ATIVO && par.UsuarioID == usuarioID)).ToList();
        }

        public bool ExisteReuniaoNaoCanceladaNaoEncerrada(EFinalidadeReuniao finalidadeValorID, int? areaID)
        {
            return Existe(r => r.Pauta.Agenda.FinalidadeValorID == finalidadeValorID 
                               && r.Pauta.Agenda.AreaID == areaID
                               && !new[] { ESituacaoReuniao.CANCELADA, ESituacaoReuniao.ENCERRADA }.Contains(r.SituacaoValorID));
        }

        public bool ExisteDecisaoMaiorQueONumeroParaOExercicio(int numero, int exercicio, EFinalidadeReuniao finalidadeValorID, int? areaID)
        {
            return Existe(r => r.Pauta.Agenda.FinalidadeValorID == finalidadeValorID
                               && r.Pauta.Agenda.AreaID == areaID
                               && r.Itens.Any(i=>i.Votacoes.Any(v=>v.Decisoes.Any(d=>d.Numero > numero && d.Exercicio == exercicio)))
                               && r.SituacaoValorID == ESituacaoReuniao.ENCERRADA);
        }
    }
}