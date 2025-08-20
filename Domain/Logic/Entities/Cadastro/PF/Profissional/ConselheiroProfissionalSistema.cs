namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using PJ;
    using RenovacaoTerco;
    using System.Linq;

    public partial class ProfissionalSistema
    {
        internal void VerificaSeEhConselheiroEpodeIntegrarEstruturaBasica()
        {
            VerificaSeEstaComSituacao(ESituacaoProfissionalSistema.ATIVO);
            ValidarCadastro();

            var conselheiro = ConselheirosComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO).LastOrDefault();

            if (conselheiro == null)
            {
                AdicionarQuebraDeRegra($"{Nome} não é um conselheiro!");
                return;
            }

            if (conselheiro.EhEfetivo || conselheiro.ConselheiroEfetivo.SituacaoValorID != ESituacaoProfissionalSistemaConselheiro.ATIVO) return;

            AdicionarQuebraDeRegra($"O conselheiro efetivo {conselheiro.ConselheiroEfetivo.Nome} está ativo!");
        }

        internal void VerificaEhSeConselheiroOuSuplentEPodeRelatarProcessoAI()
        {
            VerificaSeEstaComSituacao(ESituacaoProfissionalSistema.ATIVO);

            VerificaSePossuiUsuarioAtivo();

            var conselheiro = ConselheirosComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO).LastOrDefault();

            if (conselheiro == null)
            {
                AdicionarQuebraDeRegra($"{Nome} não é um conselheiro!");
                return;
            }

            if (conselheiro.EhEfetivo || conselheiro.ConselheiroEfetivo.SituacaoValorID == ESituacaoProfissionalSistemaConselheiro.LICENCIADO) return;

            AdicionarQuebraDeRegra($"O conselheiro efetivo {conselheiro.ConselheiroEfetivo.Nome} não está LICENCIADO!");
        }

        public ProfissionalSistemaConselheiro ObterUltimoConselheiro()
        {
            return Conselheiros.LastOrDefault();
        }

        internal void VerificaSePodeSerConselheiro()
        {
            VerificaSeEstaComSituacao(ESituacaoProfissionalSistema.ATIVO);
            if (!EhValido) return;

            ValidarCadastro();
            if (!EhValido) return;

            VerificaSePossuiRNP();
            EstaEmDiaComAnuidade();

            if (Conselheiros.Any(x => x.SituacaoValorID == ESituacaoProfissionalSistemaConselheiro.ATIVO || x.SituacaoValorID == ESituacaoProfissionalSistemaConselheiro.LICENCIADO))
                AdicionarQuebraDeRegra($"O profissional {Nome} já está cadastrado como conselheiro!");
        }

        internal void InserirConselheiro(CalendarioRenovacaoTerco calendario, PessoaJuridica pessoaJuridica, ProfissionalSistemaConselheiro conselheiro, int usuarioID)
        {
            VerificaSePodeSerConselheiro();
            if (!EhValido) return;

            conselheiro.PessoaJuridica = pessoaJuridica;
            conselheiro.CalendarioRenovacaoTerco = calendario;

            AdicionarConselheiro(new ProfissionalSistemaConselheiro(conselheiro, this, usuarioID));
        }

        internal void InserirConselheiroSuplente(ProfissionalSistema profissionalSuplente, int usuarioID)
        {
            var conselheiro = ObterUltimoConselheiro();
            if (conselheiro == null)
            {
                AdicionarQuebraDeRegra($"{Nome} não é conselheiro!");
                return;
            }

            conselheiro.InserirConselheiroSuplente(profissionalSuplente, usuarioID);
            if (conselheiro.EhValido) return;

            AdicionarQuebrasDeRegra(conselheiro.ObterMensagens());
        }

        private void AdicionarConselheiro(ProfissionalSistemaConselheiro conselheiro)
        {
            if (conselheiro.EstadoValido())
            {
                conselheiro.AdicionarConselheiroNaCamaraEPlenario(ECargo.CONSELHEIRO, conselheiro.UsuarioCadastroID);
                if (!conselheiro.EhValido)
                {
                    AdicionarQuebrasDeRegra(conselheiro.ObterMensagens());
                    return;
                }

                Conselheiros.Add(conselheiro);
                return;
            }

            AdicionarQuebrasDeRegra(conselheiro.ObterMensagens());
        }
    }
}