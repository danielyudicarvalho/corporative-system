namespace Domain.Logic.Services.Art.Emissao
{
    using ConstantTypes;
    using Entities.Art;
    using Entities.Autenticacao;
    using System.Linq;
    using System.Transactions;
    public partial class EmissaoArtService
    {
        public Art Complementar(int artComplementadaID, Art artComplementarView, UsuarioLogado usuarioLogado)
        {
            var artComplementada = ObterParaComplementar(artComplementadaID, usuarioLogado);

            if (!artComplementada.EhValido) return artComplementada;

            var artComplementar = artComplementada.ClonarParaComplementar();

            ConfigurarAtividadesParComplementar(artComplementarView);
            artComplementar.AtribuirInformacoesAoComplementarOuSubstituirComplementacao(artComplementarView, usuarioLogado.UsuarioID);
            if (!artComplementar.EhValido) return artComplementar;

            artComplementar.ValidarComplementacao();
            if (!artComplementar.EhValido) return artComplementar;

            using (var transacao = new TransactionScope())
            {
                ConfigurarFaixaArt(artComplementar);

                var numero = GerarNumeroAoConfirmarEmissao(artComplementar, usuarioLogado.UsuarioID);
                if (!artComplementar.EhValido) return artComplementar;

                artComplementar.ConfigurarCamposConclusao(numero, usuarioLogado.UsuarioID);

                if (artComplementar.ComplementarDeveGerarFinanceiro())
                    artComplementar.AtualizarSituacao(ESituacaoART.CONCLUÍDA, usuarioLogado.UsuarioID);
                else
                    artComplementar.Ativar(usuarioLogado.UsuarioID);

                if (!artComplementar.EhValido) return artComplementar;

                artComplementar.EhValido = _repository.Inserir(artComplementar);

                if (artComplementar.EhValido && artComplementar.ComplementarDeveGerarFinanceiro())
                {
                    artComplementar = _gerarTituloFinanceiroArtService.GerarTitulo(artComplementar, usuarioLogado);

                    if (artComplementar.EhValido)
                    {
                        artComplementar.AtribuirSituacaoAtivaParaFinanceiro(usuarioLogado.UsuarioID);
                        if (artComplementar.SituacaoValorID == ESituacaoART.CONCLUÍDA)
                            artComplementar = ConfigurarFaixaPagamentoArt(artComplementar, artComplementar.TituloFinanceiro.Guias.First().CriterioCobrancaID, artComplementar.TituloFinanceiro.Valor);

                        artComplementar.EhValido = _repository.Atualizar(artComplementar);
                    }
                }

                if (artComplementar.EhValido)
                {
                    artComplementar.AdicionarMensagemDeSucesso("Operação realizada com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    artComplementar.AdicionarQuebraDeRegra("Erro ao incluir ART Complementar!");
                    transacao.Dispose();
                }
            }

            return artComplementar;
        }
        public Art ObterParaComplementar(int artID, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(artID, usuarioLogado);
            if (!art.EhValido) return art;

            art.VerificaSePodeSerComplementada(usuarioLogado.PessoaID);
            return art;
        }

        public Art ObterParaSubstituirArtComplementar(int artID, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(artID, usuarioLogado);
            if (!art.EhValido) return art;

            art.VerificaSeComplementarPodeSerSubstituida(usuarioLogado.PessoaID);
            return art;
        }

        public Art SubstituirArtComplementar(Art artTela, UsuarioLogado usuarioLogado)
        {
            var artComplementar = ObterPorID(artTela.ArtID, usuarioLogado);
            if (!artComplementar.EhValido) return artComplementar;

            var artComplementada = artComplementar.ArtComplementar;
            if (artComplementada.SituacaoValorID != ESituacaoART.ATIVA)
                artComplementada = ObterArtValida(artComplementada.ArtID, usuarioLogado);

            var substituicaoArtComplementar = artComplementar.ArtComplementar.SituacaoValorID == ESituacaoART.ATIVA ? artComplementar.ClonarParaComplementar() : artComplementada.ClonarParaComplementar();
            ConfigurarAtividadesParComplementar(artTela);
            substituicaoArtComplementar.SubstituirArtComplementar(artComplementar, artComplementada, artTela, usuarioLogado);
            if (!substituicaoArtComplementar.EhValido) return substituicaoArtComplementar;

            using (var transacao = new TransactionScope())
            {
                var numero = GerarNumeroAoConfirmarEmissao(substituicaoArtComplementar, usuarioLogado.UsuarioID);
                if (!substituicaoArtComplementar.EhValido) return substituicaoArtComplementar;

                substituicaoArtComplementar.ConfigurarCamposConclusao(numero, usuarioLogado.UsuarioID);

                ConfigurarFaixaArt(substituicaoArtComplementar);
                if (!substituicaoArtComplementar.EhValido) return substituicaoArtComplementar;

                substituicaoArtComplementar.Ativar(usuarioLogado.UsuarioID);

                if (!_repository.Inserir(substituicaoArtComplementar))
                {
                    substituicaoArtComplementar.AdicionarQuebraDeRegra($"Não foi possível substituir a ART complementar {artComplementar.NumeroArtFormatado}!");
                    return substituicaoArtComplementar;
                }

                if (substituicaoArtComplementar.DevePorEmAnaliseASubstituicao())
                {
                    _artSubstituicaoService.GerarAnaliseDeSubstituicao(substituicaoArtComplementar, usuarioLogado);
                    if (!substituicaoArtComplementar.EhValido) return substituicaoArtComplementar;
                }
                else
                {
                    substituicaoArtComplementar.NumeroSubstituicoes = 1;
                    substituicaoArtComplementar.ArtSubstituida.AtualizarSituacao(ESituacaoART.SUBSTITUÍDA, usuarioLogado.UsuarioID);
                    if (substituicaoArtComplementar.ComplementarDeveGerarFinanceiro())
                    {
                        substituicaoArtComplementar = _gerarTituloFinanceiroArtService.GerarTitulo(substituicaoArtComplementar, usuarioLogado);
                        if (!substituicaoArtComplementar.EhValido) return substituicaoArtComplementar;

                        substituicaoArtComplementar.AtribuirSituacaoAtivaParaFinanceiro(usuarioLogado.UsuarioID);
                        if (substituicaoArtComplementar.SituacaoValorID == ESituacaoART.CONCLUÍDA)
                        {
                            ConfigurarFaixaPagamentoArt(substituicaoArtComplementar, substituicaoArtComplementar.TituloFinanceiro.Guias.First().CriterioCobrancaID, substituicaoArtComplementar.TituloFinanceiro.Valor);
                            if (!substituicaoArtComplementar.EhValido) return substituicaoArtComplementar;
                        }
                    }
                }

                if (_repository.Atualizar(substituicaoArtComplementar))
                {
                    transacao.Complete();
                    substituicaoArtComplementar.AdicionarMensagemDeSucesso($"ART complementar {artComplementar.NumeroArtFormatado} substituída com sucesso!");
                }
                else
                    substituicaoArtComplementar.AdicionarQuebraDeRegra($"Não foi possível substituir a ART complementar {artComplementar.NumeroArtFormatado}!");
            }

            return substituicaoArtComplementar;
        }

        public AtividadeTecnicaArt ValidarAtividadeComplementar(AtividadeTecnicaArt atividadeTecnica)
        {
            ConfigurarNivelAtividadeUnidade(ref atividadeTecnica);
            ConfigurarTOS(ref atividadeTecnica);

            atividadeTecnica.EstadoValido();
            return atividadeTecnica;
        }

        private void ConfigurarAtividadesParComplementar(Art artComplementarView)
        {
            artComplementarView.AtividadesTecnicas.ToList().ForEach(atividade =>
            {
                ConfigurarNivelAtividadeUnidade(ref atividade);
                ConfigurarTOS(ref atividade);
            });
        }
    }
}