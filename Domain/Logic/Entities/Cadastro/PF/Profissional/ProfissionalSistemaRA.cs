namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using Domain.Logic.ConstantTypes.Financeiro;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using Receituario;
    using System.Linq;

    public partial class ProfissionalSistema
    {
        internal void VerificaSePodeEmitirRA()
        {
            VerificaSePodeEmitirReceitaAgronomicaOuVerificaSePodeEmitirReceitaAgronomicaUsuarioWbs();
            if (!EhValido) return;

            ValidarCadastro();

            VerificaSePossuiArtComSaldoParaEmissaoDeRA();
            
        }

        internal void VerificaSePodeEmitirReceitaAgronomicaUsuarioWbs()
        {
            //EstaEmDiaComAnuidade();
            //if (!EhValido)
            //{
            //    LimparMensagem();
            //    CodigoMensagem = (int)EMensagemValidacao.Profissional_com_pendências_junto_ao_CREA___MS;
            //    AdicionarQuebraDeRegra($"{EMensagemValidacao.Profissional_com_pendências_junto_ao_CREA___MS.Descricao()}!");
            //    return;
            //}

            VerificaSePodeEmitirReceitaAgronomicaOuVerificaSePodeEmitirReceitaAgronomicaUsuarioWbs();
        }

        public int ObterSaldoAtualRA()
        {
            return Arts.Where(x => x.PermiteEmissaoRA()).Sum(x => x.SaldoRA ?? 0);
        }

        internal int ObterQuantidadeMaximaRA()
        {
            return Arts.Where(x => x.PermiteEmissaoRA()).Sum(x => x.QtdMaximaRA ?? 0);
        }

        public int ObterQuantidadeUtilizadaRA()
        {
            return ObterQuantidadeMaximaRA() - ObterSaldoAtualRA();
        }

        internal int ObterQuantidadeAtualMovimentoRA()
        {
            return MovimentosReceitasAgronomicas.Any() ? MovimentosReceitasAgronomicas.Sum(movimento => movimento.Quantidade) : 0;
        }

        internal void AdicionarMovimentoReceitaAgronomica(ProfissionalSistemaMovimentoRA movimento)
        {
            movimento.CalcularQuantidadeAtual(ObterQuantidadeAtualMovimentoRA());

            if (movimento.EstadoValido())
            {
                MovimentosReceitasAgronomicas.Add(movimento);
                return;
            }

            AdicionarQuebrasDeRegra(movimento.ObterMensagens());
        }

        internal void DebitarSaldoRA(ReceitaAgronomica receita, int usuarioID)
        {
            VerificaSePossuiArtComSaldoParaEmissaoDeRA();
            if (!EhValido) return;

            var art = Arts.Where(x => x.PermiteEmissaoRA()).OrderBy(x => x.DataValidadeSaldoRA).First();
            const int quantidade = -1;

            AdicionarMovimentoReceitaAgronomica(new ProfissionalSistemaMovimentoRA(receita, art, $"Emissão RA Nº <b>{receita?.NumeroReceita}</b> pela ART Nº <b>{art.Numero}</b>.", quantidade, usuarioID));
            if (!EhValido) return;

            art.DebitarSaldoRA(usuarioID);

            if (art.EhValido)
                receita.ArtID = art.ArtID;
            else
                AdicionarQuebrasDeRegra(art.ObterMensagens());
        }

        internal void EstornaSaldoRA(ReceitaAgronomica receita, int usuarioID)
        {
            if (!receita.ArtID.HasValue || !receita.Art.PermiteEstornoRA()) return;

            var art = Arts.First(x => x.ArtID == receita.ArtID);

            AdicionarMovimentoReceitaAgronomica(new ProfissionalSistemaMovimentoRA(receita, art, $"Cancelamento RA Nº <b>{receita?.NumeroReceita}</b> da ART Nº <b>{art.Numero}</b>.", 1, usuarioID));
            if (!EhValido) return;

            art.CreditarSaldoRA(usuarioID);
            if (art.EhValido) return;

            AdicionarQuebrasDeRegra(art.ObterMensagens());
        }

        internal void VerificaSePossuiTitulosOuMandadoDeSegurancaValidosQueEmitemRA()
        {
            if (PossuiRestricaoAtiva(ETipoRestricao.Decisão_Judicial________Permite_emissão_RA) || TitulosValidos.Any() && TitulosValidos.Any(t => t.TituloProfissional.PodeEmitirRA)) return;

            AdicionarQuebraDeRegra("Profissional não está habilitado para emissão de receita agronômica!");
        }

        internal void VerificaSePossuiArtComSaldoParaEmissaoDeRA()
        {
            if (PossuiArtComSaldoParaEmissaoDeRA()) return;

            AdicionarQuebraDeRegra($"Profissional {Nome} não possui ART Ativa de Receituário Agronômico com saldo disponível!");
        }

        internal bool PossuiArtComSaldoParaEmissaoDeRA()
        {
            return Arts.Any(x => x.PermiteEmissaoRA());
        }

        private void VerificaSePodeEmitirReceitaAgronomicaOuVerificaSePodeEmitirReceitaAgronomicaUsuarioWbs()
        {
            VerificaSeEstaComSituacao(ESituacaoProfissionalSistema.ATIVO);
            if (!EhValido)
            {
                CodigoMensagem = (int)EMensagemValidacao.Profissional_não_está_ativo;
                return;
            }

            VerificaSePossuiRNP();
            if (!EhValido)
            {
                CodigoMensagem = (int)EMensagemValidacao.Profissional_não_possui_RNP;
                return;
            }

            VerificaSePossuiTitulosOuMandadoDeSegurancaValidosQueEmitemRA();
            if (!EhValido)
            {
                CodigoMensagem = (int)EMensagemValidacao.Profissional_não_está_habilitado_para_emitir_receita_agronômica__________;
                return;
            }

            VerificaSePossuiAnuidadeEmAbertoPorTipo(ETipoAnuidade.Primeira_Anuidade);
            VerificaSePossuiAnuidadeEmAbertoPorTipo(ETipoAnuidade.Proporcional_de_Reabilitação);

            if (!EhValido)
            {
                CodigoMensagem = (int)EMensagemValidacao.Profissional_possui_pendencia_referente_a_anuidade__________;
                return;
            }

            //VerificaSePossuiArtComSaldoParaEmissaoDeRA();
            //if (EhValido) return;

            //CodigoMensagem = (int)EMensagemValidacao.Profissional_não_possui_saldo_para_emissão_de_RA;
        }
    }
}