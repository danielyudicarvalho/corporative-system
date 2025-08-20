namespace Domain.Logic.Services.Receiturario
{
    using ConstantTypes;
    using Architecture;
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Receituario;
    using Interfaces.Repository.Modules.Receiturario;
    using Interfaces.Service.Modules.Receiturario;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    public partial class ReceitaAgronomicaService : BaseService<ReceitaAgronomica>, IReceitaAgronomicaService
    {
        private readonly IReceitaAgronomicaRepository repository;
        private readonly IProfissionalSistemaRepository profissionalSistemaRepository;

        public ReceitaAgronomicaService(IReceitaAgronomicaRepository repository, IProfissionalSistemaRepository profissionalSistemaRepository) : base(repository)
        {
            this.repository = repository;
            this.profissionalSistemaRepository = profissionalSistemaRepository;
        }

        public ReceitaAgronomica ObterPorNumeroValidandoSeEstaAtiva(string numero)
        {
            var receita = repository.ObterReceitaAgronomicaPorNumero(numero);

            if (receita != null)
                receita.VerificaSeEstaComSituacao(ESituacaoReceituario.ATIVO);
            else
            {
                receita = new ReceitaAgronomica();
                receita.AdicionarQuebraDeRegra("Receita não encontrada!");
            }
            return receita;
        }

        public ReceitaAgronomica ObterParaVisualizar(int receitaAgronomicaID, UsuarioLogado usuarioLogado)
        {
            var receita = ObterPorID(receitaAgronomicaID);

            if (!receita.EhValido) return receita;

            receita.VerificaSePodeAcessarInformacao(usuarioLogado, receita.ProfissionalID);

            return receita;
        }

        public ReceitaAgronomica Cancelar(ReceitaAgronomica receitaAgronomica, UsuarioLogado usuarioLogado)
        {
            var receitaAgronomicaBanco = ObterPorID(receitaAgronomica.ReceitaAgronomicaID);

            if (!receitaAgronomicaBanco.EhValido) return receitaAgronomicaBanco;

            PodeCancelarReceitaAgronomica(receitaAgronomicaBanco, receitaAgronomica.MotivoCancelamento);

            if (!receitaAgronomicaBanco.EhValido) return receitaAgronomicaBanco;

            receitaAgronomicaBanco.Cancelar(receitaAgronomica.MotivoCancelamento, usuarioLogado.UsuarioID);

            if (!receitaAgronomicaBanco.EhValido) return receitaAgronomicaBanco;

            if (repository.Atualizar(receitaAgronomicaBanco))
                receitaAgronomicaBanco.AdicionarMensagem($"A Receita Agronômica {receitaAgronomicaBanco.NumeroReceita} foi cancelada com sucesso!", ETipoMensagem.SUCESSO);
            else
                receitaAgronomicaBanco.AdicionarMensagem($"Não foi possível cancelar a Receita Agronômica {receitaAgronomicaBanco.NumeroReceita}!", ETipoMensagem.ERRO);

            return receitaAgronomicaBanco;
        }

        private void PodeCancelarReceitaAgronomica(ReceitaAgronomica receitaAgronomicaBanco, string motivoCancelamento)
        {
            if (!receitaAgronomicaBanco.PermiteCancelamento())
            {
                receitaAgronomicaBanco.EhValido = false;
                receitaAgronomicaBanco.AdicionarMensagem($"A Receita Agronômica {receitaAgronomicaBanco.NumeroReceita} não pode ser cancelada pois está com a situação {receitaAgronomicaBanco.SituacaoValorID.Descricao()}!", ETipoMensagem.INFORMATIVO);
                return;
            }

            if (string.IsNullOrWhiteSpace(motivoCancelamento))
            {
                receitaAgronomicaBanco.EhValido = false;
                receitaAgronomicaBanco.AdicionarMensagem("Para realizar o cancelamento é obrigatório informar o motivo!", ETipoMensagem.INFORMATIVO);
            }
        }
    }
}