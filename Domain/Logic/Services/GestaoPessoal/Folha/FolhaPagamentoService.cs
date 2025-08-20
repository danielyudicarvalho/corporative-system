namespace Domain.Logic.Services.GestaoPessoal.Folha
{
    using Commons.Util;
    using Architecture;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.GestaoPessoal;
    using Interfaces.Repository.Modules.GestaoPessoal;
    using Interfaces.Service.Modules.GestaoPessoal.Folha;

    public class FolhaPagamentoService : BaseService<FolhaPagamento>, IFolhaPagamentoService
    {
        private new readonly IFolhaPagamentoRepository _repository;

        public FolhaPagamentoService(IFolhaPagamentoRepository repository) : base(repository)
        {
            _repository = repository;
        }

        public FolhaPagamento InserirFolha(FolhaPagamento folhaPagamento, UsuarioLogado usuarioLogado)
        {
            ValidarCadastro(folhaPagamento);

            if (!folhaPagamento.EhValido) return folhaPagamento;

            folhaPagamento.ConfigurarCadastro(usuarioLogado.UsuarioID);

            if (_repository.Inserir(folhaPagamento))
                folhaPagamento.AdicionarMensagem("Folha de Pagamento cadastrada com sucesso!", ETipoMensagem.SUCESSO);
            else
                folhaPagamento.AdicionarQuebraDeRegra("Não foi possível cadastrar a folha de pagamento!");

            return folhaPagamento;
        }

        public FolhaPagamento AlterarSituacao(int id, ESituacaoFolhaPagamento situacao, UsuarioLogado usuarioLogado)
        {
            var folhaPagamento = _repository.ObterPorID(id);
            if (folhaPagamento == null)
            {
                folhaPagamento = new FolhaPagamento();
                folhaPagamento.AdicionarQuebraDeRegra("Folha de Pagamento não informada!");
                return folhaPagamento;
            }

            if (situacao == ESituacaoFolhaPagamento.ATIVO)
                folhaPagamento.Ativar(usuarioLogado.UsuarioID);
            else
                folhaPagamento.Cancelar(usuarioLogado.UsuarioID);

            if (!folhaPagamento.EhValido) return folhaPagamento;

            if (_repository.Atualizar(folhaPagamento))
                folhaPagamento.AdicionarMensagem($"A situação {situacao.Descricao()} foi atribuída a Folha de Pagamento com sucesso!", ETipoMensagem.SUCESSO);
            else
                folhaPagamento.AdicionarQuebraDeRegra($"Não foi possível atribuir a situação {situacao.Descricao()} a folha de pagamento!");

            return folhaPagamento;
        }

        public FolhaPagamento EditarFolha(FolhaPagamento folhaPagamento, UsuarioLogado usuarioLogado)
        {
            var folha = _repository.ObterPorID(folhaPagamento.FolhaPagamentoID);
            if (folha == null)
            {
                folhaPagamento = new FolhaPagamento();
                folhaPagamento.AdicionarQuebraDeRegra("Folha de Pagamento não informada!");
                return folhaPagamento;
            }

            folha.Atualizar(folhaPagamento, usuarioLogado.UsuarioID);

            if (!folha.EhValido) return folha;

            if (_repository.Atualizar(folha))
                folha.AdicionarMensagem("Folha de Pagamento atualizada com sucesso!", ETipoMensagem.SUCESSO);
            else
                folha.AdicionarQuebraDeRegra($"Não foi possível atualizar a folha de pagamento!");

            return folha;
        }

        private void ValidarCadastro(FolhaPagamento folhaPagamento)
        {
            if (folhaPagamento == null)
            {
                folhaPagamento = new FolhaPagamento();
                folhaPagamento.AdicionarQuebraDeRegra("Folha de Pagamento não informada!");
                return;
            }

            folhaPagamento.EstadoValido();

            if (_repository.ExisteFolhaPagamentoComCodigo(folhaPagamento.Codigo))
                folhaPagamento.AdicionarQuebraDeRegra("Já existe uma Folha de Pagamento cadastrada para este código!");
        }
    }
}