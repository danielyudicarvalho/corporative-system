namespace Domain.Logic.Services.Anuidade.Empresa
{
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Anuidade;
    using Entities.Autenticacao;
    using Entities.Cadastro.PJ.Empresa;
    using Entities.Financeiro;
    using FluentDateTime;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class AnuidadeEmpresaService
    {
        public void InserirDivida(EmpresaSistema empresa, int exercicio, UsuarioLogado usuarioLogado)
        {
            var titulo = MontarDivida(empresa, exercicio, usuarioLogado);
            if (titulo == null || !titulo.EhValido) return;

            empresa.EhValido = _repository.Inserir(titulo.AnuidadesEmpresa.First());

            if (empresa.EhValido)
                empresa.AdicionarMensagemDeSucesso("Anuidade da empresa gerada com sucesso!");
            else
                empresa.AdicionarQuebraDeRegra("Não foi possível gerar a anuidade da empresa!");
        }

        public Titulo MontarDivida(EmpresaSistema empresaSistema, int ano, UsuarioLogado usuarioLogado)
        {
            return MontarAnuidadeAutomaticaDivida(empresaSistema, ano, null, ETipoAnuidade.Integral, new DateTime(ano, (int)EMes.MARÇO, 1).LastDayOfMonth(), null, usuarioLogado);
        }

        public Titulo MontarDivida(Titulo titulo, int ano, UsuarioLogado usuarioLogado)
        {
            return MontarAnuidadeAutomaticaDivida(titulo.Pessoa as EmpresaSistema, ano, titulo, ETipoAnuidade.Integral, new DateTime(ano, (int)EMes.MARÇO, 1).LastDayOfMonth(), null, usuarioLogado);
        }

        public Titulo MontarDividaProporcional(EmpresaSistema empresaSistema, ETipoAnuidade tipoAnuidade, int ano, EMes eMesRegistro, UsuarioLogado usuarioLogado)
        {
            return MontarAnuidadeAutomaticaDivida(empresaSistema, ano, null, tipoAnuidade, new DateTime(ano, (int)eMesRegistro, 1).LastDayOfMonth(), eMesRegistro, usuarioLogado);
        }

        public Titulo MontarDividaProporcional(Titulo titulo, ETipoAnuidade tipoAnuidade, int ano, EMes eMesRegistro, UsuarioLogado usuarioLogado)
        {
            return MontarAnuidadeAutomaticaDivida(titulo.Pessoa as EmpresaSistema, ano, titulo, tipoAnuidade, new DateTime(ano, (int)eMesRegistro, 1).LastDayOfMonth(), eMesRegistro, usuarioLogado);
        }

        private Titulo MontarAnuidadeAutomaticaDivida(EmpresaSistema empresaSistema, int ano, Titulo titulo, ETipoAnuidade tipoAnuidade, DateTime dataVencimentoAnuidade, EMes? mesSolicitacao, UsuarioLogado usuarioLogado)
        {
            var tipoCriterioCobranca = new[] { ETipoAnuidade.Primeira_Anuidade, ETipoAnuidade.Proporcional_de_Reabilitação }.Contains(tipoAnuidade) ? ETipoCriterioCobranca.Anuidade_PJ________Solicitação_Registro : ETipoCriterioCobranca.Anuidade_PJ;
            var criterioCobranca = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(tipoCriterioCobranca, ano);
            if (criterioCobranca == null)
            {
                titulo = titulo ?? new Titulo();
                titulo.AdicionarQuebraDeRegra("Não foi possível gerar a anuidade da empresa!");
                return titulo;
            }

            var faixa = ObterFaixaCriterioCobranca(criterioCobranca, empresaSistema);
            if (faixa == null)
            {
                titulo = titulo ?? new Titulo();
                titulo.AdicionarQuebraDeRegra("Não foi possível gerar a anuidade da empresa!");
                return titulo;
            }

            var dataSolicitacao = mesSolicitacao.HasValue ? new DateTime(ano, (int)mesSolicitacao, 1) : (DateTime?)null;
            decimal valorAnuidade = 0;

            switch (tipoAnuidade)
            {
                case ETipoAnuidade.Proporcional_de_Interrupção:
                    valorAnuidade = new AnuidadeEmpresa().CalculaValorAnuidadeCancelamentoSemMulta(empresaSistema, criterioCobranca, dataSolicitacao ?? MinValue, mesSolicitacao ?? 0);
                    break;
                case ETipoAnuidade.Primeira_Anuidade:
                case ETipoAnuidade.Proporcional_de_Reabilitação:
                    valorAnuidade = new AnuidadeEmpresa().CalculaValorAnuidadeRegistro(empresaSistema, criterioCobranca, dataSolicitacao ?? MinValue, mesSolicitacao ?? 0);
                    break;
                case ETipoAnuidade.Integral:
                    valorAnuidade = new AnuidadeEmpresa().CalculaValorAnuidadeSemMulta(empresaSistema, criterioCobranca);
                    break;
            }

            titulo = titulo ?? new Titulo(ETipoTitulo.À_Pagar, tipoCriterioCobranca, empresaSistema.PessoaID, valorAnuidade, dataVencimentoAnuidade, usuarioLogado.UsuarioID);
            var anuidadeEmpresa = new AnuidadeEmpresa(ano, titulo.PessoaID, faixa.FaixaCriterioCobrancaID, tipoAnuidade, new List<AnuidadeEmpresaParcela> { new AnuidadeEmpresaParcela(dataVencimentoAnuidade, 0, null) }, usuarioLogado.UsuarioID)
            {
                TipoDescontoValorID = empresaSistema.ObterTipoDescontoAnuidade(),
                EmpresaSistema = empresaSistema,
                Titulo = titulo
            };

            anuidadeEmpresa = VerificaSeExisteAnuidadeQueImpossibilitaGeracaoDeUmaNova(anuidadeEmpresa);
            if (!anuidadeEmpresa.EhValido)
            {
                titulo = titulo ?? new Titulo();
                titulo.AdicionarQuebrasDeRegra(anuidadeEmpresa.ObterMensagens());
                return titulo;
            }

            if (dataSolicitacao.HasValue)
            {
                var quantidadeDuodecimos = tipoAnuidade == ETipoAnuidade.Proporcional_de_Interrupção ? (int)mesSolicitacao : anuidadeEmpresa.DiferencaDeMesesParaCalculoAnuidadeRegistro(mesSolicitacao.Value);
                anuidadeEmpresa.InformarQuantidadeDuodecimoEDataSolicitacao(quantidadeDuodecimos, dataSolicitacao.Value);
            }

            anuidadeEmpresa.AtualizarCamposDependentesDasParcelas();
            anuidadeEmpresa.EstadoValido();
            if (anuidadeEmpresa.EhValido)
            {
                titulo.AnuidadesEmpresa.Add(anuidadeEmpresa);
                return titulo;
            }

            titulo.AdicionarQuebrasDeRegra(anuidadeEmpresa.ObterMensagens());
            return titulo;
        }
    }
}