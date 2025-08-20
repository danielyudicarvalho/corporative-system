namespace Domain.Logic.Entities.GestaoDocumento
{
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Autenticacao;
    using System.Collections.Generic;
    using System.Linq;

    public partial class GeDoc
    {
        public void AdicionarNivelAcesso(EGrupoPerfil grupoPerfilValorID, List<Perfil> perfis, int usuarioID)
        {
            VerificaSeEstaComSituacao(new[] { ESituacaoGeDoc.PENDENTE, ESituacaoGeDoc.ATIVO });
            if (!EhValido) return;

            if (perfis.Any())
            {
                if (NiveisValidos.Any(n => n.GrupoPerfilValorID == grupoPerfilValorID && !n.PerfilID.HasValue))
                {
                    MarcarNivelAcessoParaSerCancelado(grupoPerfilValorID, null, usuarioID);
                    if (!EhValido) return;
                }

                foreach (var perfil in perfis)
                {
                    AdicionarNivelAcesso(new GeDocNivelAcesso(grupoPerfilValorID, perfil, usuarioID));
                    if (!EhValido) return;
                }

                return;
            }

            AdicionarNivelAcesso(new GeDocNivelAcesso(grupoPerfilValorID, usuarioID));
        }

        public void MarcarNivelAcessoParaSerCancelado(EGrupoPerfil grupoPerfilValorID, int? perfilID, int usuarioID)
        {
            VerificaSeEstaComSituacao(new[] { ESituacaoGeDoc.PENDENTE, ESituacaoGeDoc.ATIVO });
            if (!EhValido) return;

            if (perfilID.HasValue)
            {
                var nivelAcessoComPerfil = NiveisValidos.FirstOrDefault(n => n.GrupoPerfilValorID == grupoPerfilValorID && n.PerfilID == perfilID);
                if (nivelAcessoComPerfil == null)
                {
                    AdicionarQuebraDeRegra($"Não existe nível de acesso {grupoPerfilValorID.Descricao()} com o perfil {((EPerfil)perfilID).Descricao()}!");
                    return;
                }

                nivelAcessoComPerfil.MarcarParaSerCancelado(usuarioID);
                if (nivelAcessoComPerfil.EhValido) return;

                AdicionarQuebrasDeRegra(nivelAcessoComPerfil.ObterMensagens());
                return;
            }

            var nivelAcesso = NiveisValidos.FirstOrDefault(n => n.GrupoPerfilValorID == grupoPerfilValorID);
            if (nivelAcesso == null)
            {
                AdicionarQuebraDeRegra($"Não existe nível de acesso {grupoPerfilValorID.Descricao()}!");
                return;
            }

            nivelAcesso.MarcarParaSerCancelado(usuarioID);
            if (nivelAcesso.EhValido) return;

            AdicionarQuebrasDeRegra(nivelAcesso.ObterMensagens());
        }

        public void InformarNivelAcesso(GeDoc geDocTela, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoGeDoc.PENDENTE);
            if (!EhValido) return;

            InformarNivelAcessoOuAlteracaoNivelAcesso(EAcaoGeDoc.Passo_2________Nível_Acesso, geDocTela, usuarioID);
        }

        public void AlterarNivelAcesso(GeDoc geDocTela, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoGeDoc.ATIVO);
            if (!EhValido) return;

            InformarNivelAcessoOuAlteracaoNivelAcesso(EAcaoGeDoc.Alteração_Nível_Acesso, geDocTela, usuarioID);
        }

        private void AdicionarNivelAcesso(GeDocNivelAcesso nivelAcesso)
        {
            nivelAcesso.EstadoValido();
            if (nivelAcesso.EhValido)
            {
                VerificaSePossuiNivelAcessoAtivo(nivelAcesso);
                if (!EhValido) return;

                Niveis.Add(nivelAcesso);
                return;
            }

            AdicionarQuebrasDeRegra(nivelAcesso.ObterMensagens());
        }
        private void VerificaSePossuiNivelAcessoAtivo(GeDocNivelAcesso nivelAcesso)
        {
            if (!nivelAcesso.PerfilID.HasValue && NiveisValidos.All(n => n.GrupoPerfilValorID != nivelAcesso.GrupoPerfilValorID) ||
                nivelAcesso.PerfilID.HasValue && !NiveisValidos.Any(n => n.GrupoPerfilValorID == nivelAcesso.GrupoPerfilValorID && n.PerfilID == nivelAcesso.PerfilID)) return;

            AdicionarQuebraDeRegra($"O nível de acesso {nivelAcesso} já foi adicionado!");
        }
        private void CancelarNiveisMarcadosParaSerCancelados(int usuarioID)
        {
            foreach (var nivelAcesso in Niveis.Where(a => a.Cancelado && new[] { ESituacaoGeDocNivelAcesso.PENDENTE, ESituacaoGeDocNivelAcesso.ATIVO }.Contains(a.SituacaoValorID)))
            {
                nivelAcesso.Cancelar(usuarioID);
                if (nivelAcesso.EhValido) continue;

                AdicionarQuebrasDeRegra(nivelAcesso.ObterMensagens());
            }
        }
        private void AtivarNiveisPendentesNaoCancelados(int usuarioID)
        {
            foreach (var nivelAcesso in Niveis.Where(r => r.SituacaoValorID == ESituacaoGeDocNivelAcesso.PENDENTE && !r.Cancelado))
            {
                nivelAcesso.Ativar(usuarioID);
                if (nivelAcesso.EhValido) continue;

                AdicionarQuebrasDeRegra(nivelAcesso.ObterMensagens());
            }
        }
        private void EstadoValidoNiveis()
        {
            if (!NiveisAtivos.Any())
            {
                AdicionarQuebraDeRegra("Obrigatório informar ao menos um nível de acesso!");
                return;
            }

            foreach (var nivelAcesso in NiveisAtivos)
            {
                nivelAcesso.EstadoValido();
                if (nivelAcesso.EhValido) continue;

                AdicionarQuebrasDeRegra(nivelAcesso.ObterMensagens());
            }
        }
        private void InformarNivelAcessoOuAlteracaoNivelAcesso(EAcaoGeDoc acaoValorID, GeDoc geDocTela, int usuarioID)
        {
            CancelarNiveisMarcadosParaSerCancelados(usuarioID);
            if (!EhValido) return;

            AtivarNiveisPendentesNaoCancelados(usuarioID);
            if (!EhValido) return;

            EstadoValidoNiveis();
            if (!EhValido) return;

            AdicionarHistorico(acaoValorID, geDocTela, usuarioID);
            if (!EhValido) return;

            PermiteConsultaExterna = geDocTela.PermiteConsultaExterna;
            ExibirNoAcessoRapido = geDocTela.ExibirNoAcessoRapido;
            InformarUltimaAcaoEUsuarioDataAtualizacao(acaoValorID, usuarioID);
        }
    }
}