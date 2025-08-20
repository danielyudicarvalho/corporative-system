namespace Domain.Logic.Entities.Atendimento.Certidao.PJ
{
    using Autenticacao;
    using ConstantTypes;
    using System;

    public partial class CertidaoPessoaJuridica
    {
        public bool PodeImprimir()
        {
            return SituacaoValorID == ESituacaoCertidaoPessoaJuridica.ATIVA && EstaValida;
        }

        public bool PodeImprimirDesatualizadaOuVencida()
        {
            return !EstaValida && SituacaoValorID == ESituacaoCertidaoPessoaJuridica.ATIVA || SituacaoValorID == ESituacaoCertidaoPessoaJuridica.DESATUALIZADA;
        }

        internal void VerificaSePodeImprimir()
        {
            VerificaSeEstaComSituacao(ESituacaoCertidaoPessoaJuridica.ATIVA);
            VerificaSeNaoEstaVencida();
        }

        internal void VerificaSeFuncionarioDoCreaPodeImprimir(UsuarioLogado usuarioLogado)
        {
            if (!usuarioLogado.EhFuncionarioDoCrea)
            {
                AdicionarQuebraDeRegra("Somente funcionário do CREA pode imprimir está certidão!");
                return;
            }

            VerificaSePodeImprimirDesatualizadaOuVencida();
        }

        internal void DesatualizarCertidaoVinculandoContraprova(CertidaoPessoaJuridica certidaoPessoaJuridicaContraprova, int usuarioID)
        {
            if (certidaoPessoaJuridicaContraprova.EhValido)
                Contraprova = certidaoPessoaJuridicaContraprova;
            else
                MotivoDesatualizacao = certidaoPessoaJuridicaContraprova.ObterMensagensPorExtenso();

            AtribuirSituacao(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, usuarioID);
        }

        public bool ValidarDesatualizacao()
        {
            if (string.IsNullOrEmpty(MotivoDesatualizacao) && Contraprova == null)
            {
                AdicionarQuebraDeRegra("Motivo desatualização não foi informado!");
                return false;
            }

            if (SituacaoValorID != ESituacaoCertidaoPessoaJuridica.DESATUALIZADA)
            {
                AdicionarQuebraDeRegra("Situção desatualizada não foi informada!");
                return false;
            }

            if (!UsuarioAtualizacaoID.HasValue || UsuarioAtualizacaoID <= 0)
            {
                AdicionarQuebraDeRegra("Usuário desatualização não foi informado!");
                return false;
            }

            if (!DataAtualizacao.HasValue || DataAtualizacao == DateTime.MinValue)
            {
                AdicionarQuebraDeRegra("Data desatualização não foi informada!");
                return false;
            }

            return true;
        }

        private void VerificaSePodeImprimirDesatualizadaOuVencida()
        {
            if (!EstaValida && SituacaoValorID == ESituacaoCertidaoPessoaJuridica.ATIVA || SituacaoValorID == ESituacaoCertidaoPessoaJuridica.DESATUALIZADA) return;

            AdicionarQuebraDeRegra($"A certidão {CertidaoPessoaJuridicaIDNumero} deve estar vencida e ativa ou desatualizada, para ser impressa pelo funcionário do CREA!");
        }
    }
}