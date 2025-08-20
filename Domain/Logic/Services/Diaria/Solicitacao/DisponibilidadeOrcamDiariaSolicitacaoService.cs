namespace Domain.Logic.Services.Diaria.Solicitacao
{
    using ConstantTypes;
    using ConstantTypes.Autenticacao;
    using Entities.Autenticacao;
    using Entities.Diaria.Solicitacao;
    using System.Linq;
    using System.Transactions;

    public partial class DiariaSolicitacaoService
    {
        public DiariaSolicitacao ObterParaEnviarDisponibilidadeOrcamentaria(int diariaSolicitacaoID)
        {
            var solicitacao = ObterPorID(diariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_DISPONIBILIDADE_ORÇAMENTÁRIA);
            return solicitacao;
        }

        public DiariaSolicitacao EnviarDisponibilidadeOrcamentaria(DiariaSolicitacaoDisponibilidadeOrcamentaria disponibilidadeOrcamentaria, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorID(disponibilidadeOrcamentaria.DiariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            disponibilidadeOrcamentaria = PreencherObjetoParaInserirDisponibilidadeOrcamentaria(disponibilidadeOrcamentaria);
            var configuracoes = _configuracaoModuloRepository.ObterConfiguracoesAtivasPorModulo(EModulo.Diária).ToList();

            using (var transacao = new TransactionScope())
            {
                solicitacao = AdicionarAnexosDisponibilidadeOrcamentaria(solicitacao, disponibilidadeOrcamentaria, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!solicitacao.EhValido) return solicitacao;

                solicitacao.EnviarDisponibilidadeOrcamentaria(disponibilidadeOrcamentaria, configuracoes, usuarioLogado.UsuarioID);
                if (!solicitacao.EhValido) return solicitacao;

                solicitacao.EhValido = _repository.Atualizar(solicitacao);
                if (solicitacao.EhValido) transacao.Complete();
            }

            if (solicitacao.EhValido)
                solicitacao.AdicionarMensagemDeSucesso($"Disponibilidade orçamentária da solicitação de diária {solicitacao.Protocolo?.ProtocoloFormatado} enviada com sucesso!");
            else
                solicitacao.AdicionarQuebraDeRegra($"Não foi possível enviar a disponibilidade orçamentária da solicitação de diária {solicitacao.Protocolo?.ProtocoloFormatado}!");

            return solicitacao;
        }

        private DiariaSolicitacao AdicionarAnexosDisponibilidadeOrcamentaria(DiariaSolicitacao solicitacao, DiariaSolicitacaoDisponibilidadeOrcamentaria disponibilidadeOrcamentaria, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            if (disponibilidadeOrcamentaria.SolicitacaoAnexo == null) return solicitacao;

            disponibilidadeOrcamentaria.SolicitacaoAnexo.Anexo.EhValido = true;
            disponibilidadeOrcamentaria.SolicitacaoAnexo.Anexo.NomeTabela = typeof(DiariaSolicitacao).FullName;
            disponibilidadeOrcamentaria.SolicitacaoAnexo.Anexo.ChavePrimariaTabela = solicitacao.DiariaSolicitacaoID;
            _anexoService.Inserir(disponibilidadeOrcamentaria.SolicitacaoAnexo.Anexo, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (disponibilidadeOrcamentaria.SolicitacaoAnexo.Anexo.EhValido)
            {
                disponibilidadeOrcamentaria.SolicitacaoAnexo.SumarioAnexoID = disponibilidadeOrcamentaria.SolicitacaoAnexo.Anexo.SumarioAnexo.SumarioAnexoID;
                disponibilidadeOrcamentaria.SolicitacaoAnexo.SumarioAnexo = disponibilidadeOrcamentaria.SolicitacaoAnexo.Anexo.SumarioAnexo;
                return solicitacao;
            }

            solicitacao.AdicionarQuebrasDeRegra(disponibilidadeOrcamentaria.SolicitacaoAnexo.Anexo.ObterMensagens());
            return solicitacao;
        }
        private DiariaSolicitacaoDisponibilidadeOrcamentaria PreencherObjetoParaInserirDisponibilidadeOrcamentaria(DiariaSolicitacaoDisponibilidadeOrcamentaria disponibilidadeOrcamentaria)
        {
            if (disponibilidadeOrcamentaria.SolicitacaoAnexo?.UsuarioDeveAssinarID != null)
                disponibilidadeOrcamentaria.SolicitacaoAnexo.UsuarioDeveAssinar = _usuarioRepository.ObterPorID(disponibilidadeOrcamentaria.SolicitacaoAnexo.UsuarioDeveAssinarID.Value);

            if (disponibilidadeOrcamentaria.DiariaMotivoRejeicaoID.HasValue)
                disponibilidadeOrcamentaria.DiariaMotivoRejeicao = _motivoRepository.ObterPorID(disponibilidadeOrcamentaria.DiariaMotivoRejeicaoID.Value);

            return disponibilidadeOrcamentaria;
        }
    }
}