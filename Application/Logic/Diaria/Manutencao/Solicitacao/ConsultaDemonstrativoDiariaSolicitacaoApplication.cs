namespace Application.Logic.Diaria.Manutencao.Solicitacao
{
    using Architecture;
    using Commons.Util;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using global::AutoMapper;
    using Interfaces.Modules.Diaria.Manutencao.Solicitacao;
    using System.Collections.Generic;
    using ViewModel.Diaria.Manutencao.Solicitacao.Demonstrativo;

    public class ConsultaDemonstrativoDiariaSolicitacaoApplication : BasePaginacaoSqlQueryApplication<ConsultaDemonstrativoDiariaSolicitacaoViewModel, PessoaFisica>, IConsultaDemonstrativoDiariaSolicitacaoApplication
    {
        private readonly IPessoaFisicaRepository _repository;
        private const string UrlRelatorio = "Diaria/Solicitacao/DemonstrativoDiarias";

        public ConsultaDemonstrativoDiariaSolicitacaoApplication(IPessoaFisicaRepository repository)
        {
            _repository = repository;
        }

        public EmissorDeRelatorio EmitirRelatorio(int pessoaFisicaID, int anoReferencia)
        {
            var relatorio = new EmissorDeRelatorio { Formato = EFormatoImpressao.PDF, Arquivo = UrlRelatorio };
            relatorio.AdicionarParametro("PessoaFisicaID", pessoaFisicaID.ToString());
            relatorio.AdicionarParametro("AnoReferencia", anoReferencia.ToString());
            return relatorio;
        }

        public ConsultaDemonstrativoDiariaSolicitacaoViewModel ConsultarPaginacaoPorBeneficiario(ConsultaDemonstrativoDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsultaBeneficiario(viewModel, usuarioLogado);

            return ConsultarPaginacaoOuConsultarPaginacaoPorBeneficiario(viewModel);
        }

        public new ConsultaDemonstrativoDiariaSolicitacaoViewModel ConsultarPaginacao(ConsultaDemonstrativoDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            return ConsultarPaginacaoOuConsultarPaginacaoPorBeneficiario(viewModel);
        }

        protected override void PrepararParametrosDaConsulta(ConsultaDemonstrativoDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            SqlQuery.Append($@" FROM dbo.DiariaSolicitacao diaria
                        JOIN dbo.DiariaSolicitacaoRoteiro roteiro ON roteiro.DiariaSolicitacaoID = diaria.DiariaSolicitacaoID
		                JOIN dbo.PessoaFisica pessoafisica ON pessoafisica.PessoaID = diaria.PessoaFisicaID
		                JOIN dbo.Pessoa pessoa ON pessoa.PessoaID = pessoafisica.PessoaID
                    WHERE diaria.DataPagamento IS NOT NULL
                          AND roteiro.SituacaoValorID = {(int)ESituacaoDiariaSolicitacaoRoteiro.ATIVO}");

            viewModel.CPFBeneficiario = viewModel.CPFBeneficiario.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CPFBeneficiario))
                SqlQuery.Append($" AND pessoa.CpfCnpj LIKE '{viewModel.CPFBeneficiario}%'");

            if (!string.IsNullOrWhiteSpace(viewModel.NomeBeneficiario))
                SqlQuery.Append($" AND (pessoa.Nome LIKE '%{viewModel.NomeBeneficiario}%' OR diaria.Nome LIKE '%{viewModel.NomeBeneficiario}%')");           

            if (viewModel.AnoReferencia.HasValue)
                SqlQuery.Append($" AND DATEPART(YEAR,diaria.DataPagamento) = {viewModel.AnoReferencia}");
        }

        protected override string ColunasSelecionadas()
        {
            throw new System.NotImplementedException();
        }

        protected override string SelectComParametrosDaConsulta()
        {
            var sqlSelect = $@"SELECT DISTINCT pessoa.Nome, pessoa.CpfCnpj, pessoa.Email, pessoa.SituacaoValorID, pessoa.UsuarioCadastroID, pessoa.DataCadastro, pessoa.UsuarioAtualizacaoID, pessoa.DataAtualizacao, pessoafisica.* {SqlQuery}";
            return sqlSelect;
        }

        private ConsultaDemonstrativoDiariaSolicitacaoViewModel ConsultarPaginacaoOuConsultarPaginacaoPorBeneficiario(ConsultaDemonstrativoDiariaSolicitacaoViewModel viewModel)
        {
            viewModel = ContarPaginacaoSql(viewModel, "pessoafisica.PessoaID", _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Beneficiarios = Mapper.Map<List<ResultadoConsultaDemonstrativoDiariaSolicitacaoViewModel>>(_repository.ObterPaginacaoComSql(SelectComParametrosDaConsulta(), "pessoa.Nome ASC", viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }
        private void PrepararParametrosDaConsultaBeneficiario(ConsultaDemonstrativoDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            PrepararParametrosDaConsulta(viewModel, usuarioLogado);
            SqlQuery.Append($" AND pessoa.PessoaID = {usuarioLogado.PessoaID}");
        }
    }
}