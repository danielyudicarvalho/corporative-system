namespace Domain.Logic.Services.Art.Emissao
{
    using Domain.Logic.ConstantTypes.Autenticacao;
    using ConstantTypes;
    using Entities.Art;
    using Entities.Autenticacao;
    using Entities.Cadastro.PJ;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public partial class EmissaoArtService
    {
        public Art ConfirmarEmissao(int artID, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(artID, usuarioLogado);
            if (!art.EhValido) return art;

            using (var transacao = new TransactionScope())
            {
                var numero = GerarNumeroAoConfirmarEmissao(art, usuarioLogado.UsuarioID);
                if (!art.EhValido) return art;

                var pessoaJuridicaContratante = art.Contratantes.Any() ? _pessoaRepository.ObterPorCpfCnpj(art.Contratantes.First().CpfCnpjContratante) as PessoaJuridica : null;

                art.ConfigurarCamposConclusao(numero, usuarioLogado.UsuarioID);
                art.VerificaSePodeConfirmarEmissao(referenciaCalculoCubRepository.ObterUltimaReferenciaAtiva(), pessoaJuridicaContratante, usuarioLogado);
                if (!art.EhValido) return art;

                ConfigurarFaixaArt(art);
                if (!art.EhValido) return art;

                if (art.EhAposteriori || !string.IsNullOrEmpty(art.NumeroArtSubstituida))
                    art.AtualizarSituacao(art.EhAposteriori ? ESituacaoART.CONCLUÍDA : ESituacaoART.AGUARDANDO_APROVAÇÃO, usuarioLogado.UsuarioID);
                else
                {
                    if (art.ArtSubstituidaID.HasValue)
                    {
                        if (art.DevePorEmAnaliseASubstituicao())
                        {
                            _artSubstituicaoService.GerarAnaliseDeSubstituicao(art, usuarioLogado);
                            if (!art.EhValido) return art;
                        }
                        else
                        {
                            _gerarTituloFinanceiroArtService.GerarTituloCalculandoDiferencaValor(art, usuarioLogado);
                            if (!art.EhValido) return art;

                            art.AtribuirNumeroDeSubstituicoes();
                            art.ArtSubstituida.AtualizarSituacao(ESituacaoART.SUBSTITUÍDA, usuarioLogado.UsuarioID);
                            art.AtribuirSituacaoAtivaParaFinanceiro(usuarioLogado.UsuarioID, configuracaoModuloRepository.ObterConfiguracoesAtivasPorModulo(EModulo.Receituário).ToList());
                        }
                    }
                    else
                    {
                        _gerarTituloFinanceiroArtService.GerarTitulo(art, usuarioLogado);
                        if (!art.EhValido) return art;

                        art.AtribuirSituacaoAtivaParaFinanceiro(usuarioLogado.UsuarioID, configuracaoModuloRepository.ObterConfiguracoesAtivasPorModulo(EModulo.Receituário).ToList());
                        if (art.SituacaoValorID == ESituacaoART.CONCLUÍDA)
                        {
                            ConfigurarFaixaPagamentoArt(art, art.TituloFinanceiro.Guias.First().CriterioCobrancaID, art.TituloFinanceiro.Valor);
                            if (!art.EhValido) return art;
                        }
                    }
                }

                if (_repository.AtualizarComExclusao(art))
                {
                    var msg = "Operação realizada com sucesso!";
                    if (art.EhAposteriori)
                        msg = "ART a posteriori salva com sucesso!";
                    else if (!string.IsNullOrEmpty(art.NumeroArtSubstituida) || art.SituacaoValorID == ESituacaoART.AGUARDANDO_APROVAÇÃO)
                        msg = "ART substituida com sucesso, aguarde a aprovação!";

                    art.AdicionarMensagemDeSucesso(msg);
                    transacao.Complete();
                }
                else
                    art.AdicionarQuebraDeRegra("Não foi possível concluir ART!");
            }

            return art;
        }

        private string GerarNumeroAoConfirmarEmissao(Art art, int usuarioID)
        {
            var numero = _numeroArtRaRepository.GerarNumero(usuarioID, Today.Year);
            if (!string.IsNullOrWhiteSpace(numero)) return numero;

            art.AdicionarQuebraDeRegra("Não foi possível gerar o número da ART!");
            return null;
        }
    }
}