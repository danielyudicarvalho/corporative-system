namespace Domain.Logic.Services.Diaria.Solicitacao
{
    using Commons.Util;
    using ConstantTypes.Diaria;
    using Entities.Autenticacao;
    using Entities.Diaria.Solicitacao;

    public partial class DiariaSolicitacaoService
    {
        public DiariaSolicitacao InformarDadosBeneficiario(DiariaSolicitacao solicitacao, UsuarioLogado usuarioLogado)
        {
            return solicitacao.DiariaSolicitacaoID == 0 ? InserirDadosBeneficiario(solicitacao, usuarioLogado.UsuarioID) : AlterarDadosBeneficiario(solicitacao, usuarioLogado.UsuarioID);
        }

        private DiariaSolicitacao InserirDadosBeneficiario(DiariaSolicitacao solicitacao, int usuarioID)
        {
            solicitacao = VerificaSeBeneficiarioPossuiSolicitacoesComBloqueiosAtivos(solicitacao);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.PessoaFisica = _pessoaFisicaRepository.ObterPorID(solicitacao.PessoaFisicaID);
            solicitacao.ConfigurarCamposParaInserirDadosBeneficiario(usuarioID);
            solicitacao.EstadoValidoDadosBeneficiario();
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.AdicionarHistorico(EAcaoDiariaSolicitacao.Passo_1________Dados_Beneficiário, null, usuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            if (_repository.Inserir(solicitacao))
                solicitacao.AdicionarMensagemDeSucesso($"{solicitacao.UltimaAcaoValorID.Descricao()} informado com sucesso!");
            else
                solicitacao.AdicionarQuebraDeRegra($"Não foi possível informar o {solicitacao.UltimaAcaoValorID.Descricao()}!");

            return solicitacao;
        }
        private DiariaSolicitacao AlterarDadosBeneficiario(DiariaSolicitacao solicitacaoTela, int usuarioID)
        {
            var solicitacao = ObterPorID(solicitacaoTela.DiariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacaoTela = VerificaSeBeneficiarioPossuiSolicitacoesComBloqueiosAtivos(solicitacaoTela);
            if (!solicitacaoTela.EhValido)
            {
                solicitacao.AdicionarQuebrasDeRegra(solicitacaoTela.ObterMensagens());
                return solicitacao;
            }

            solicitacaoTela.PessoaFisica = _pessoaFisicaRepository.ObterPorID(solicitacaoTela.PessoaFisicaID);
            solicitacao.CopiarDadosBeneficiarioTela(solicitacaoTela, usuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            AtualizarPasso(solicitacao);
            return solicitacao;
        }

        private DiariaSolicitacao VerificaSeBeneficiarioPossuiSolicitacoesComBloqueiosAtivos(DiariaSolicitacao solicitacao)
        {
            if (!_repository.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(solicitacao.PessoaFisicaID)) return solicitacao;

            solicitacao.AdicionarQuebraDeRegra("O beneficiário possui pendência relativa a devolução de valores ou há prestação de contas em aberto, as pendências devem ser regularizadas para prosseguir com a solicitação!");
            return solicitacao;
        }
    }
}