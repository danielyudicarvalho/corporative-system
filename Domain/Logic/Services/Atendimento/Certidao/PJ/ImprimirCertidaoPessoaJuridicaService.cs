namespace Domain.Logic.Services.Atendimento.Certidao.PJ
{
    using Commons.Util;
    using ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Entities.Atendimento.Certidao.PJ;
    using Entities.Autenticacao;
    using System;

    public partial class CertidaoPessoaJuridicaService
    {
        public CertidaoPessoaJuridica ObterParaImprimir(Guid numero, UsuarioLogado usuarioLogado)
        {
            var certidaoPessoaJuridica = ObterPorChave(numero);
            if (!certidaoPessoaJuridica.EhValido) return certidaoPessoaJuridica;

            certidaoPessoaJuridica.VerificaSePodeImprimir();
            if (!certidaoPessoaJuridica.EhValido || certidaoPessoaJuridica.TipoCertidaoPJValorID == ETipoCertidaoPJ.Acervo_Operacional) return certidaoPessoaJuridica;


            var mensagemRetorno = $"A certidão {certidaoPessoaJuridica.CertidaoPessoaJuridicaIDNumero} está desatualizada. Uma nova certidão deve ser gerada!";
            var certidaoPessoaJuridicaContraprova = GerarCertidaoPessoaJuridicaContraprova(certidaoPessoaJuridica, usuarioLogado);
            if (certidaoPessoaJuridicaContraprova.EhValido && certidaoPessoaJuridica.PermiteImpressaoPorContraprova(certidaoPessoaJuridicaContraprova)) return certidaoPessoaJuridica;

            certidaoPessoaJuridica.DesatualizarCertidaoVinculandoContraprova(certidaoPessoaJuridicaContraprova, usuarioLogado.UsuarioID);
            if (!certidaoPessoaJuridica.ValidarDesatualizacao())
            {
                certidaoPessoaJuridica.LimparMensagem();
                certidaoPessoaJuridica.AdicionarMensagem(mensagemRetorno, ETipoMensagem.INFORMATIVO);
                return certidaoPessoaJuridica;
            }

            certidaoPessoaJuridica.EhValido = _repository.Atualizar(certidaoPessoaJuridica);
            certidaoPessoaJuridica.AdicionarMensagem(mensagemRetorno, ETipoMensagem.INFORMATIVO);
            return certidaoPessoaJuridica;
        }

        public CertidaoPessoaJuridica ObterParaImprimirDesatualizadaOuVencida(Guid numero, UsuarioLogado usuarioLogado)
        {
            var certidaoPessoaJuridica = ObterPorChave(numero);
            if (!certidaoPessoaJuridica.EhValido) return certidaoPessoaJuridica;

            certidaoPessoaJuridica.VerificaSeFuncionarioDoCreaPodeImprimir(usuarioLogado);
            return certidaoPessoaJuridica;
        }

        private CertidaoPessoaJuridica GerarCertidaoPessoaJuridicaContraprova(CertidaoPessoaJuridica certidaoPessoaJuridica, UsuarioLogado usuarioLogado)
        {
            var certidaoPessoaJuridicaContraprova = ConfigurarParaInserir(certidaoPessoaJuridica.EmpresaPessoaID, certidaoPessoaJuridica.TipoCertidaoPJValorID, usuarioLogado);
            if (certidaoPessoaJuridicaContraprova.EhValido)
            {
                certidaoPessoaJuridicaContraprova.SituacaoValorID = ESituacaoCertidaoPessoaJuridica.CONTRAPROVA;

            }

            return certidaoPessoaJuridicaContraprova;
            //certidaoPessoaJuridica.EhValido = false;
            //certidaoPessoaJuridica.AdicionarMensagens(certidaoPessoaJuridicaContraprova.ObterMensagens());
            //return certidaoPessoaJuridicaContraprova;
        }
    }
}