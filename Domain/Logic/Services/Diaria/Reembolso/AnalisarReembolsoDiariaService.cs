namespace Domain.Logic.Services.Diaria.Reembolso
{
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.Diaria;
    using Entities.Diaria.Reembolso;
    using Entities.Diaria.Solicitacao;
    using System;
    using System.Collections.Generic;

    public partial class DiariaReembolsoService
    {
        public DiariaReembolso ObterParaAnalisarReembolso(Guid codigo, int diariaReembolsoID)
        {
            var reembolso = new DiariaReembolso();

            var solicitacao = ObterPorGuid(codigo);
            if (solicitacao.EhValido) return solicitacao.ObterReembolsoParaRealizarAnalise(diariaReembolsoID);

            reembolso.AdicionarQuebrasDeRegra(solicitacao.ObterMensagens());
            return reembolso;
        }

        public DiariaSolicitacao Analisar(Guid codigo, DiariaReembolso analisarReembolso, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorGuid(codigo);
            if (!solicitacao.EhValido) return solicitacao;

            analisarReembolso = ObterMotivos(analisarReembolso);
            if (!analisarReembolso.EhValido)
            {
                solicitacao.EhValido = false;
                solicitacao.AdicionarMensagens(analisarReembolso.ObterMensagens());
                return solicitacao;
            }

            solicitacao.AnalisarReembolso(analisarReembolso, usuarioLogado.UsuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.EhValido = _repository.Atualizar(solicitacao);
            if (solicitacao.EhValido)
                solicitacao.AdicionarMensagemDeSucesso($"Reembolso {solicitacao.ObterReembolsoPorID(analisarReembolso.DiariaReembolsoID)?.Protocolo?.ProtocoloFormatado} analisado com sucesso!");
            else
                solicitacao.AdicionarQuebraDeRegra($"Não foi possível {(analisarReembolso.SituacaoAnaliseValorID == ESituacaoDiariaReembolsoAnalise.REJEITADO ? "rejeitar" : "deferir")} o reembolso!");

            return solicitacao;
        }

        private DiariaReembolso ObterMotivos(DiariaReembolso analisarReembolso)
        {
            if (analisarReembolso.SituacaoAnaliseValorID == ESituacaoDiariaReembolsoAnalise.DEFERIDO) return analisarReembolso;

            var motivos = new List<DiariaMotivo>();
            foreach (var motivoTela in analisarReembolso.MotivosRejeicao)
            {
                var motivo = _motivoRepository.ObterPorID(motivoTela.DiariaMotivoID);
                if (motivo == null)
                {
                    analisarReembolso.AdicionarQuebraDeRegra("Não foi possível obter um dos motivos informados!");
                    return analisarReembolso;
                }

                motivos.Add(motivo);
            }

            analisarReembolso.MotivosRejeicao = motivos;
            return analisarReembolso;
        }
    }
}