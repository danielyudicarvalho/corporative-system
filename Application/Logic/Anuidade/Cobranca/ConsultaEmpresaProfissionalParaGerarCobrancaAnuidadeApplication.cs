namespace Application.Logic.Anuidade.Cobranca
{
    using global::AutoMapper;
    using System;
    using Architecture;
    using Application.Interfaces.Modules.Anuidade.Cobranca;
    using Application.ViewModel.Anuidade.Cobranca.Gerar;
    using Application.ViewModel.Anuidade.Cobranca.Gerar.Individual;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Anuidade.Cobranca;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Cobranca;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using static System.DateTime;
    public class ConsultaEmpresaProfissionalParaGerarCobrancaAnuidadeApplication : BasePaginacaoSqlQueryApplication<GerarCobrancaAnuidadeViewModel, AnuidadeCobranca>, IPesquisaEmpresaProfissionalParaGerarCobrancaAnuidadeApplication
    {
        private readonly IProfissionalSistemaRepository profissionalSistemaRepository;
        private readonly IEmpresaSistemaRepository empresaSistemaRepository;
        private readonly IAnuidadeCobrancaRepository anuidadeCobrancaRepository;

        private readonly int maiorExercicio = Today.AddYears(-1).Year; //Today.Month < EMes.ABRIL.ToInt16() ? Today.AddYears(-2).Year : Today.AddYears(-1).Year;
        private readonly int menorExercicio = Today.Month < EMes.ABRIL.ToInt16() ? Today.AddYears(-5).Year : Today.AddYears(-4).Year;
        private ETipoPessoa tipoPessoa;

        public ConsultaEmpresaProfissionalParaGerarCobrancaAnuidadeApplication(IProfissionalSistemaRepository profissionalSistemaRepository, IEmpresaSistemaRepository empresaSistemaRepository, IAnuidadeCobrancaRepository anuidadeCobrancaRepository)
        {
            this.profissionalSistemaRepository = profissionalSistemaRepository;
            this.empresaSistemaRepository = empresaSistemaRepository;
            this.anuidadeCobrancaRepository = anuidadeCobrancaRepository;
        }

        public GerarCobrancaAnuidadeViewModel ConsultarPaginacao(GerarCobrancaAnuidadeViewModel viewModel, UsuarioLogado usuarioLogado)
        {

            if (!viewModel.TipoPessoa.HasValue) return viewModel;

            tipoPessoa = viewModel.TipoPessoa.Value;

            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoSql(viewModel, "pessoa.PessoaID", anuidadeCobrancaRepository);
            if (viewModel.QtdItens <= 0) return viewModel;

            if (viewModel.TipoPessoa == ETipoPessoa.FÍSICA)
                viewModel.Profissionais = Mapper.Map<List<ResultadoConsultaProfissionalViewModel>>(profissionalSistemaRepository.ObterPaginacaoComSql(SelectComParametrosDaConsulta(), "profi.PessoaID", viewModel.InicioPesquisa, QuantidadePorPagina));
            else
                viewModel.Empresas = Mapper.Map<List<ResultadoConsultaEmpresaViewModel>>(empresaSistemaRepository.ObterPaginacaoComSql(SelectComParametrosDaConsulta(), "emp.PessoaID", viewModel.InicioPesquisa, QuantidadePorPagina));


            return viewModel;
        }


        protected override void PrepararParametrosDaConsulta(GerarCobrancaAnuidadeViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            switch (tipoPessoa)
            {
                case ETipoPessoa.FÍSICA:
                    PreparaParametorosProfssional(viewModel);
                    break;
                case ETipoPessoa.JURÍDICA:
                    PreparaParametrosEmpresa(viewModel);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void PreparaParametrosEmpresa(GerarCobrancaAnuidadeViewModel viewModel)
        {
            SqlQuery.Append(@" FROM EmpresaSistema  emp 
                                            JOIN Pessoa pessoa  on pessoa.PessoaID = emp.PessoaID
                                            JOIN PessoaJuridica pj on pj.PessoaID = pessoa.PessoaID
                                            JOIN AnuidadeEmpresa  anu on anu.EmpresaSistemaID = emp.PessoaID
                                            JOIN AnuidadeEmpresaParcela  par on par.AnuidadeEmpresaID = anu.AnuidadeEmpresaID
                                            WHERE emp.TipoEmpresaSistemaValorID in (359, 358)

                                            AND pj.TipoEmpresaValorID in (157, 158)
                                            AND anu.SituacaoValorID = 21 ");

            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpj))
                SqlQuery.Append($" AND pessoa.CpfCnpj = '{viewModel.CpfCnpj.RemoveMascara()}' ");

            if (viewModel.SituacaoValorID.HasValue)
                SqlQuery.Append($" AND emp.SituacaoEmpresaSistemaValorID = {viewModel.SituacaoValorID.ToInt16()} ");


            if (viewModel.Exercicio.HasValue)
                SqlQuery.Append($" AND anu.Ano = {viewModel.Exercicio} ");
            else
                SqlQuery.Append($" AND anu.Ano BETWEEN {menorExercicio} and {maiorExercicio} ");

            SqlQuery.Append(@" AND(anu.TotalParcelasPagas is null OR anu.TotalParcelas != anu.TotalParcelasPagas)
                                            AND par.SituacaoValorID = 21  and par.DataVencimento < GETDATE() AND par.DataPagamento IS NULL
                                                AND NOT EXISTS(select * from AnuidadeCobranca cob

                                            join AnuidadeCobrancaExercicio ex on ex.AnuidadeCobrancaID = cob.AnuidadeCobrancaID

                                            where cob.EmpresaSistemaID = emp.PessoaID and ex.SituacaoValorID = 21 and ex.Exercicio = anu.Ano
                                            AND cob.SituacaoValorID not in (23, 144))");

            SqlQuery.Append($" AND NOT EXISTS (SELECT * FROM AnuidadeEmpresa atual where atual.SituacaoValorID = 21 and atual.TotalParcelas > 1 and atual.Ano = {Today.Year} and atual.TituloID = anu.TituloID)");
        }

        private void PreparaParametorosProfssional(GerarCobrancaAnuidadeViewModel viewModel)
        {
            SqlQuery.Append(@" FROM ProfissionalSistema  profi 
                                                    JOIN Pessoa pessoa  on pessoa.PessoaID = profi.PessoaID
                                                    JOIN PessoaFisica pf on pf.PessoaID = pessoa.PessoaID
                                                    JOIN AnuidadeProfissional  anu on anu.ProfissionalSistemaID = profi.PessoaID                                                    
                                                    JOIN AnuidadeProfissionalParcela  par on par.AnuidadeProfissionalID = anu.AnuidadeProfissionalID
                                                    WHERE profi.UFRegistroID = 12
                                                    AND anu.SituacaoValorID = 21 ");

            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpj))
                SqlQuery.Append($" AND pessoa.CpfCnpj = '{viewModel.CpfCnpj.RemoveMascara()}' ");

            if (viewModel.TipoCriterioCobrancaID.HasValue)
                SqlQuery.Append($" AND anu.TipoCriterioCobrancaID = {viewModel.TipoCriterioCobrancaID.ToInt16()} ");

            if(viewModel.SituacaoValorID.HasValue)
                SqlQuery.Append($" AND profi.SituacaoProfissionalValorID = {viewModel.SituacaoValorID.ToInt16()} ");

            if (viewModel.Exercicio.HasValue)
                SqlQuery.Append($" AND anu.Ano = {viewModel.Exercicio} ");
            else
                SqlQuery.Append($" AND anu.Ano BETWEEN {menorExercicio} and {maiorExercicio} ");

            SqlQuery.Append(@" AND (anu.TotalParcelasPagas is null OR anu.TotalParcelas != anu.TotalParcelasPagas)
                                                   AND anu.SituacaoEnvioRecebimentoValorID not in (491,540)
                                                    AND par.SituacaoValorID = 21  and par.DataVencimento < GETDATE() AND par.DataPagamento IS NULL
                                                    AND NOT EXISTS (select cob.AnuidadeCobrancaID from AnuidadeCobranca cob 
							                                                    join AnuidadeCobrancaExercicio ex on ex.AnuidadeCobrancaID = cob.AnuidadeCobrancaID
					                                                    where cob.ProfissionalSistemaID = profi.PessoaID and ex.SituacaoValorID = 21 and ex.Exercicio = anu.Ano
                                                    AND cob.SituacaoValorID not in (23,144)) ");
            //SqlQuery.Append($" AND NOT EXISTS (SELECT * FROM AnuidadeProfissional atual where atual.SituacaoValorID = 21 and atual.TotalParcelas > 1 and atual.Ano = {Today.Year} and atual.TituloID = anu.TituloID)");

            //SqlQuery.Append($"AND anu.TituloID not in (SELECT atual.TituloID FROM AnuidadeProfissional atual where atual.SituacaoValorID = 21 and atual.TotalParcelas > 1 and atual.Ano = {Today.Year} and atual.TituloID = anu.TituloID) ");
        }

        protected override string ColunasSelecionadas()
        {
            switch (tipoPessoa)
            {
                case ETipoPessoa.FÍSICA:

                    return @" profi.*,pessoa.*,pf.*";

                case ETipoPessoa.JURÍDICA:

                    return @" pessoa.*,pj.*,emp.*";

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        protected override string SelectComParametrosDaConsulta()
        {
            var sqlSelect = $@"SELECT DISTINCT {ColunasSelecionadas()} {SqlQuery}";
            return sqlSelect;
        }

        public GerarCobrancaIndividualAnuidadeViewModel ConsultarIndividual(GerarCobrancaIndividualAnuidadeViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel.CpfCnpj = viewModel.CpfCnpj.RemoveMascara();

            if (viewModel.CpfCnpj.ValidarCPF())
            {
                var profissional = profissionalSistemaRepository.ObterPorCpf(viewModel.CpfCnpj);
                if (profissional != null)
                {
                    viewModel.ProfissionalSistema = Mapper.Map<GerarCobrancaIndividualProfissionalViewModel>(profissional);
                    profissional.VerificaSePodeGerarCobrancaDeAnuidade();
                    if (profissional.EhValido) return viewModel;

                    viewModel.ProfissionalSistema = null;
                    viewModel.AdicionarQuebrasDeRegra(profissional.ObterMensagens());
                    return viewModel;
                }

                viewModel.AdicionarQuebraDeRegra($"Não existe profissional com o CPF {viewModel.CpfCnpj.FormatarCPF()}");
                return viewModel;
            }

            var empresaSistema = empresaSistemaRepository.ObterPorCnpj(viewModel.CpfCnpj);
            if (empresaSistema == null)
            {
                viewModel.AdicionarQuebraDeRegra($"Não existe empresa com o CNPJ {viewModel.CpfCnpj.FormatarCNPJ()}");
                return viewModel;
            }

            viewModel.EmpresaSistema = Mapper.Map<GerarCobrancaIndividualEmpresaViewModel>(empresaSistema);
            empresaSistema.VerificaSePodeGerarCobrancaDeAnuidade();
            if (empresaSistema.EhValido) return viewModel;

            viewModel.EmpresaSistema = null;
            viewModel.AdicionarQuebrasDeRegra(empresaSistema.ObterMensagens());
            return viewModel;
        }
    }
}
