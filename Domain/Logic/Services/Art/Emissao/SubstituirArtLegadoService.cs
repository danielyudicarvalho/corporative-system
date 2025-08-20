namespace Domain.Logic.Services.Art.Emissao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Art;
    using Entities.Art;
    using Entities.Autenticacao;
    using Entities.Galera;
    using System.Linq;
    using System.Transactions;

    public partial class EmissaoArtService
    {
        public Art SubstituirArtLegado(string numeroArtLegado, UsuarioLogado usuarioLogado)
        {
            var substituta = ObterArtLegadoParaSubstituir(numeroArtLegado, usuarioLogado);
            if (!substituta.EhValido)
            {
                var art = new Art();
                art.AdicionarQuebrasDeRegra(substituta.ObterMensagens());
                return art;
            }

            return EmitirArt(substituta.TipoArtValorID, substituta.NumeroArt, usuarioLogado);
        }

        public ArtSistemaLegado ObterArtLegadoParaSubstituir(string numero, UsuarioLogado usuarioLogado)
        {
            ArtSistemaLegado artLegado;

            if (_repository.ExisteArtSubstituidaLegado(numero, usuarioLogado.PessoaID) || artSistemaLegadoRepository.ArtJaFoiSubstituida(numero, usuarioLogado.CPF))
            {
                artLegado = new ArtSistemaLegado();
                artLegado.AdicionarQuebraDeRegra($"Já existe uma ART de substituição para {numero}!");
                return artLegado;
            }

            artLegado = artSistemaLegadoRepository.ObterPorNumeroECpf(numero, usuarioLogado.CPF);
            if (artLegado == null)
            {
                artLegado = new ArtSistemaLegado();
                artLegado.AdicionarQuebraDeRegra($"Art nº {numero} não foi encontrada.");
                return artLegado;
            }

            artLegado.VerificaSeEstaComSituacao(ESituacaoART.ATIVA);
            artLegado.VerificaSePertenceAoProfissional(usuarioLogado.CPF);
            return artLegado;
        }

        public Art DeferirIndeferirSubstituicaoLegado(int artID, ESituacaoAnaliseSubstituicaoART situacao, string motivo, UsuarioLogado usuarioLogado)
        {
            var art = ObterEValidarParaDeferirOuIndeferirSubstituicaoLegado(artID, situacao, usuarioLogado);
            if (!art.EhValido) return art;

            using (var transacao = new TransactionScope())
            {
                if (situacao == ESituacaoAnaliseSubstituicaoART.DEFERIDO)
                {
                    art.DeferirSubstituicaoLegado(usuarioLogado.UsuarioID);
                    if (!art.EhValido) return art;

                    ConfigurarFaixaPagamentoSubstituicaoLegado(art, usuarioLogado);
                    if (!art.EhValido) return art;

                    InvalidarArtLegado(art);
                    if (!art.EhValido) return art;
                }
                else
                {
                    art.IndeferirSubstituicaoLegado(motivo, usuarioLogado.UsuarioID);
                    if (!art.EhValido) return art;
                }

                if (_repository.Atualizar(art))
                {
                    art.AdicionarMensagemDeSucesso($"Aprovação realizada com sucesso! Decisão: {situacao.Descricao()}. ART Nº {art.Numero}");
                    transacao.Complete();
                }
                else
                {
                    art.AdicionarQuebraDeRegra($"Não foi possível realizar aprovação da substituição! ART Nº {art.Numero}");
                    transacao.Dispose();
                }
            }

            return art;
        }

        private Art ObterEValidarParaDeferirOuIndeferirSubstituicaoLegado(int artID, ESituacaoAnaliseSubstituicaoART situacao, UsuarioLogado usuarioLogado)
        {
            var art = _repository.ObterPorID(artID);
            if (art == null)
            {
                art = new Art();
                art.AdicionarQuebraDeRegra("Art não foi encontrada!");
                return art;
            }

            if (!usuarioLogado.EhFuncionarioDoCrea)
                art.AdicionarQuebraDeRegra("Você não tem permissão para executar essa operação!");

            if (situacao <= 0)
                art.AdicionarQuebraDeRegra("Informe a decisão!");

            return art;
        }

        private void ConfigurarFaixaPagamentoSubstituicaoLegado(Art art, UsuarioLogado usuarioLogado)
        {
            art = ConfigurarFaixaArt(art);
            if (!art.EhValido) return;

            var tituloFinanceiro = _gerarTituloFinanceiroArtService.GerarTituloParaGravarValorArtLegado(art, usuarioLogado);
            if (!art.EhValido || tituloFinanceiro.Saldo <= 0) return;

            art = ConfigurarFaixaPagamentoArt(art, tituloFinanceiro.Guias.First().CriterioCobrancaID, tituloFinanceiro.Valor);
            if (!art.EhValido) return;

            art.ConfigurarValorPrimeiraSubstituicaoLegado(tituloFinanceiro.Valor);
        }

        private void InvalidarArtLegado(Art art)
        {
            var artLegado = artSistemaLegadoRepository.ObterPorNumeroECpf(art.NumeroArtSubstituida, art.Profissional.Cpf);
            if (artLegado == null)
            {
                art.AdicionarQuebraDeRegra("Art não encontrada no sistema legado!");
                return;
            }

            artLegado.Invalidar();
            if (artSistemaLegadoRepository.Atualizar(artLegado)) return;

            art.AdicionarQuebraDeRegra($"Não foi possível invalidar a ART {artLegado.NumeroArt}!");
        }
    }
}