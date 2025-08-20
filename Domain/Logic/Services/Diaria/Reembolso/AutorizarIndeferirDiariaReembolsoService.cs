namespace Domain.Logic.Services.Diaria.Reembolso
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Diaria;
    using Entities.Diaria.Reembolso;
    using System.Collections.Generic;
    using System.Linq;

    public partial class DiariaReembolsoService
    {
        public DiariaReembolso Autorizar(List<DiariaReembolso> reembolsos, UsuarioLogado usuarioLogado)
        {
            var reembolsoRetorno = new DiariaReembolso();
            var autorizador = _diariaAutorizadorService.VerificaSeUsuarioLogadoPodeAutorizarDiaria(usuarioLogado);
            if (!autorizador.EhValido)
            {
                reembolsoRetorno.AdicionarMensagens(autorizador.ObterMensagens());
                reembolsoRetorno.EhValido = false;
                return reembolsoRetorno;
            }

            if (reembolsos.Count == 1)
            {
                var reembolso = reembolsos.First();
                reembolso = Autorizar(reembolso.DiariaReembolsoID, autorizador, usuarioLogado);
                return reembolso;
            }

            while (reembolsos.Any())
            {
                var reembolso = reembolsos.First();
                reembolsos.Remove(reembolso);

                reembolso = Autorizar(reembolso.DiariaReembolsoID, autorizador, usuarioLogado);
                reembolsoRetorno.AdicionarQuebrasDeRegra(reembolso.ObterMensagens());
            }

            return reembolsoRetorno;
        }

        public DiariaReembolso Indeferir(DiariaReembolso indeferirReembolso, UsuarioLogado usuarioLogado)
        {
            var autorizador = _diariaAutorizadorService.VerificaSeUsuarioLogadoPodeAutorizarDiaria(usuarioLogado);
            if (!autorizador.EhValido)
            {
                indeferirReembolso.AdicionarMensagens(autorizador.ObterMensagens());
                indeferirReembolso.EhValido = false;
                return indeferirReembolso;
            }

            var reembolso = ObterReembolsoPorID(indeferirReembolso.DiariaReembolsoID);
            if (!reembolso.EhValido) return reembolso;

            indeferirReembolso.MotivoIndeferimento = indeferirReembolso.DiariaMotivoIndeferimentoID.HasValue ? _motivoRepository.ObterPorID(indeferirReembolso.DiariaMotivoIndeferimentoID.Value) : null;
            reembolso.Indeferir(autorizador, indeferirReembolso, usuarioLogado.UsuarioID);
            if (!reembolso.EhValido) return reembolso;

            AtualizarBD(reembolso);
            return reembolso;
        }

        private DiariaReembolso Autorizar(int diariaReembolsoID, DiariaAutorizador autorizador, UsuarioLogado usuarioLogado)
        {
            var reembolso = ObterReembolsoPorID(diariaReembolsoID);
            if (!reembolso.EhValido) return reembolso;

            reembolso.Autorizar(autorizador, usuarioLogado.UsuarioID);
            if (!reembolso.EhValido) return reembolso;

            AtualizarBD(reembolso);
            return reembolso;
        }

        private void AtualizarBD(DiariaReembolso reembolso)
        {
            if (_reembolsoRepository.Atualizar(reembolso))
                reembolso.AdicionarMensagemDeSucesso($"Reembolso {reembolso.Protocolo?.ProtocoloFormatado} {reembolso.SituacaoValorID.Descricao()} com sucesso!");
            else
                reembolso.AdicionarQuebraDeRegra($"Não foi possível {reembolso.SituacaoValorID.Descricao()} o reembolso {reembolso.Protocolo?.ProtocoloFormatado}!");
        }
        private DiariaReembolso ObterReembolsoPorID(int diariaReembolsoID)
        {
            var reembolso = _reembolsoRepository.ObterPorID(diariaReembolsoID);
            if (reembolso != null) return reembolso;

            reembolso = new DiariaReembolso();
            reembolso.AdicionarQuebraDeRegra("Reembolso não encontrado!");
            return reembolso;
        }
    }
}