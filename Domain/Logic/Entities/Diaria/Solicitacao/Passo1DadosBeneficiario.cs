namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using System;
    using System.Linq;
    using static System.DateTime;
    public partial class DiariaSolicitacao
    {
        internal void ConfigurarCamposDeAcordoComPessoaFisica()
        {
            if (PessoaFisica == null) return;

            Nome = PessoaFisica.Nome;
            TipoBeneficiarioValorID = PessoaFisica.ColaboradoresAtivos.Any() ? PessoaFisica.ColaboradoresAtivos.Last().EnquadramentoFuncional?.Cargo?.TipoBeneficiarioDiariaValorID ?? 0 : ETipoBeneficiario.Convidado;
        }

        internal void ConfigurarCamposParaInserirDadosBeneficiario(int usuarioID)
        {
            ConfigurarCamposDeAcordoComPessoaFisica();
            GerarId();
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            UltimaAcaoValorID = EAcaoDiariaSolicitacao.Passo_1________Dados_Beneficiário;
            SituacaoValorID = ESituacaoDiariaSolicitacao.PENDENTE;
        }

        internal void EstadoValidoDadosBeneficiario()
        {
            if (Id == Guid.Empty)
                AdicionarQuebraDeRegra("Obrigatório informar o UID!");

            if (UltimaAcaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o último passo!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (PessoaFisicaID <= 0 || PessoaFisica == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o beneficiário!");
                return;
            }

            if (!PessoaFisica.ContasBancariasAtivas.Any() && !PessoaFisica.ChavesPixAtivas.Any())
                AdicionarQuebraDeRegra("O beneficiário não possui conta bancária ou chave pix ativa!");

            if (string.IsNullOrWhiteSpace(Nome))
                AdicionarQuebraDeRegra("Obrigatório informar o nome do beneficiário!");

            if (!PessoaFisica.Nome.Equals(Nome))
                AdicionarQuebraDeRegra("O nome do beneficiário deve ser o nome da pessoa física!");

            if (TipoBeneficiarioValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo do beneficiário!");

            if (PessoaFisica.ColaboradoresAtivos.Any())
                ValidarBeneficiarioColaborador();
            else if (TipoBeneficiarioValorID != ETipoBeneficiario.Convidado)
                AdicionarQuebraDeRegra($"O tipo do beneficiário deve ser do tipo {ETipoBeneficiario.Convidado.Descricao()}!");

            if (TipoParticipacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo da participação!");
        }

        private void ValidarBeneficiarioColaborador()
        {
            if (!PessoaFisica.ColaboradoresAtivos.Last().EnquadramentoFuncionalEstaAtivo())
                AdicionarQuebraDeRegra($"O beneficiário não possui enquadramento ativo no colaborador para {TipoBeneficiarioValorID.Descricao()}!");
            else
            {
                var tipos = new[] { ETipoBeneficiario.Convidado, PessoaFisica.ColaboradoresAtivos.Last().EnquadramentoFuncional?.Cargo?.TipoBeneficiarioDiariaValorID };
                if (!tipos.Contains(TipoBeneficiarioValorID))
                    AdicionarQuebraDeRegra($"O tipo do beneficiário deve ser {string.Join(" ou ", tipos.Select(t => t.Descricao()))}!");
            }
        }

        internal void CopiarDadosBeneficiarioTela(DiariaSolicitacao solicitacaoTela, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.PENDENTE);
            if (!EhValido) return;

            solicitacaoTela.Nome = solicitacaoTela.PessoaFisica?.Nome;
            solicitacaoTela.TipoBeneficiarioValorID = !(solicitacaoTela.PessoaFisica?.ColaboradoresAtivos.Any() ?? false) ? ETipoBeneficiario.Convidado : solicitacaoTela.TipoBeneficiarioValorID;

            AdicionarHistorico(EAcaoDiariaSolicitacao.Passo_1________Dados_Beneficiário, solicitacaoTela, usuarioID);
            if (!EhValido) return;

            if (TipoParticipacaoValorID != solicitacaoTela.TipoParticipacaoValorID)
            {
                DataInicioEvento = null;
                DataFimEvento = null;
                ValorEventoPagoCrea = false;
                ValorEvento = null;
                AgendaReuniao = null;
                AgendaReuniaoID = null;

                AdicionarHistorico(EAcaoDiariaSolicitacao.Passo_2________Tipo_da_Participação, solicitacaoTela, usuarioID);
                if (!EhValido) return;
            }

            PessoaFisica = solicitacaoTela.PessoaFisica;
            PessoaFisicaID = solicitacaoTela.PessoaFisicaID;
            TipoParticipacaoValorID = solicitacaoTela.TipoParticipacaoValorID;
            Nome = solicitacaoTela.Nome;
            TipoBeneficiarioValorID = solicitacaoTela.TipoBeneficiarioValorID;

            EstadoValidoDadosBeneficiario();
            if (!EhValido) return;

            InformarUltimaAcaoEUsuarioDataAtualizacao(EAcaoDiariaSolicitacao.Passo_1________Dados_Beneficiário, usuarioID);
        }
    }
}