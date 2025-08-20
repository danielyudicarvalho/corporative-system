namespace Domain.Logic.Services.GestaoPessoal.Colaborador
{
    using ConstantTypes.GestaoPessoal;
    using Entities.Autenticacao;
    using Entities.GestaoPessoal.Colaborador;
    using System.Linq;
    using System.Transactions;
    public partial class ColaboradorService
    {
        public Colaborador Inserir(Colaborador colaborador, UsuarioLogado usuarioLogado)
        {
            var pessoaFisicaTela = colaborador.PessoaFisica;

            colaborador = ObterPessoaFisicaECargo(colaborador);
            colaborador.ConfigurarCamposInsercao(usuarioLogado.UsuarioID, pessoaFisicaTela?.PessoasAreas?.ToList());
            colaborador.EstadoValido();
            if (!colaborador.EhValido) return colaborador;

            colaborador = VerificaSeRamaisJaEstaoEmUsoNasAreas(colaborador);
            if (!colaborador.EhValido) return colaborador;

            colaborador = VerificaSePessoaFisicaInformadaJaEhColaboradora(colaborador);
            if (!colaborador.EhValido) return colaborador;

            colaborador = VerificaSeMatriculaJaFoiUtilizada(colaborador);
            if (!colaborador.EhValido) return colaborador;

            colaborador.AdicionarHistorico(EAcaoColaborador.Novo, colaborador, null, usuarioLogado.UsuarioID);
            if (!colaborador.EhValido) return colaborador;

            using (var transacao = new TransactionScope())
            {
                if (InserirColaborardor(colaborador))
                {
                    colaborador.AdicionarMensagemDeSucesso($"Colaborador { colaborador.PessoaFisica.Nome}inserido com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    colaborador.AdicionarQuebraDeRegra($"Não foi possível inserir o colaborador {colaborador.PessoaFisica.Nome}!");
                    transacao.Dispose();
                }
            }
            return colaborador;
        }

        private bool InserirColaborardor(Colaborador colaborador)
        {
            if (!_repository.Inserir(colaborador)) return false;

            colaborador.EnquadramentoFuncional = colaborador.EnquadramentosAtivos.Last();

            return _repository.Atualizar(colaborador);
        }

    }
}