namespace Domain.Logic.Services.Anuidade.Empresa
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Anuidade;
    using Entities.Autenticacao;
    using Entities.Cadastro.PJ.Empresa;
    using Entities.Financeiro;
    using FluentDateTime;
    using System;
    using System.Linq;
    using System.Transactions;

    public partial class GeraAnuidadeEmpresaService
    {
        public Titulo GerarAnuidadeRegistro(EmpresaSistema empresaSistema, int exercicioGerarAnuidade, EMes eMesRegistro, UsuarioLogado usuarioLogado)
        {
            return GerarAnuidadeReabilitacaoRegistroOuRegistro(true, empresaSistema, exercicioGerarAnuidade, eMesRegistro, usuarioLogado);
        }

        public Titulo GerarAnuidadeReabilitacaoRegistro(EmpresaSistema empresaSistema, int exercicioGerarAnuidade, EMes eMesRegistro, UsuarioLogado usuarioLogado)
        {
            return GerarAnuidadeReabilitacaoRegistroOuRegistro(false, empresaSistema, exercicioGerarAnuidade, eMesRegistro, usuarioLogado);
        }

        private Titulo GerarAnuidadeReabilitacaoRegistroOuRegistro(bool ehPrimeiroRegistro, EmpresaSistema empresaSistema, int exercicioGerarAnuidade, EMes eMesRegistro, UsuarioLogado usuarioLogado)
        {
            var titulo = new Titulo();
            var anuidadeEmpresa = new AnuidadeEmpresa();
            if (!ValidaGeracaoAnuidadeRegistro(ref titulo, empresaSistema, exercicioGerarAnuidade)) return titulo;

            var criterioCobranca = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(ETipoCriterioCobranca.Anuidade_PJ________Solicitação_Registro, exercicioGerarAnuidade);
            if (!criterioCobranca.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(criterioCobranca.ObterMensagens());
                return titulo;
            }

            var dataVencimento = feriadoRepository.ObterDiaUtilMaisProximo(DataInicioOperacao.LastDayOfMonth());
            var dataGeracao = new DateTime(exercicioGerarAnuidade, (int)eMesRegistro, 1);
            var valorAnuidade = anuidadeEmpresa.CalculaValorAnuidadeRegistro(empresaSistema, criterioCobranca, dataGeracao, eMesRegistro);

            titulo = new Titulo(ETipoTitulo.À_Receber, (ETipoCriterioCobranca)criterioCobranca.TipoCriterioCobrancaID, empresaSistema.PessoaID, valorAnuidade, dataGeracao.LastDayOfMonth(), usuarioLogado.UsuarioID)
            {
                Pessoa = empresaSistema
            };
            if (!titulo.EstadoValido(dataGeracao.LastDayOfMonth())) return titulo;

            var naturezaFinanceira = criterioCobranca.ObterFaixaPeloIntervalo(empresaSistema.CapitalSocialAnuidade).NaturezaFinanceira;
            var guia = new Guia().GerarGuiaAtribuindoAcrescimoDecrescimoDeDesconto50PorCentoQuandoHouver(criterioCobranca, naturezaFinanceira, empresaSistema, exercicioGerarAnuidade, valorAnuidade, dataVencimento, ParcelaUnica, usuarioLogado.UsuarioID);
            AtribuirDescontoEmJaneiroOuFevereiroNaGuia(criterioCobranca, guia, dataGeracao);
            if (!titulo.AdicionarGuia(guia)) return titulo;

            using (var transacao = new TransactionScope())
            {
                titulo.EhValido = repository.Inserir(titulo);
                if (titulo.EhValido)
                {
                    var tipoAnuidadeValorID = ehPrimeiroRegistro ? ETipoAnuidade.Primeira_Anuidade : ETipoAnuidade.Proporcional_de_Reabilitação;
                    anuidadeEmpresaService.InserirPorTitulo(titulo, tipoAnuidadeValorID, usuarioLogado);
                    if (titulo.EhValido)
                    {
                        titulo.AnuidadesEmpresaAtivas.Last(x => x.Ano == exercicioGerarAnuidade && x.TipoAnuidadeValorID == tipoAnuidadeValorID).InformarQuantidadeDuodecimoEDataSolicitacao(anuidadeEmpresa.DiferencaDeMesesParaCalculoAnuidadeRegistro(eMesRegistro), dataGeracao);
                        titulo.EhValido = repository.Atualizar(titulo);
                    }
                }

                if (!titulo.EhValido)
                    titulo.AdicionarQuebraDeRegra("Não foi possível gerar a anuidade!");
                else
                {
                    titulo.AdicionarMensagemDeSucesso("Anuidade gerada com sucesso!");
                    transacao.Complete();
                }

                return titulo;
            }
        }
        private bool ValidaGeracaoAnuidadeRegistro(ref Titulo titulo, EmpresaSistema empresaSistema, int exercicioGerarAnuidade)
        {
            if (empresaSistema.QuantidadeDeExerciciosVencidosEmAberto() != 0)
            {
                titulo.AdicionarQuebraDeRegra("A empresa possui débito de anuidade!");
                return false;
            }

            if (empresaSistema.PossuiAnuidadeIntegralDoExercicioGeradaAtiva(exercicioGerarAnuidade))
            {
                titulo.AdicionarMensagem($"A empresa já possui anuidade de {exercicioGerarAnuidade} gerada!", ETipoMensagem.INFORMATIVO);
                return false;
            }

            ValidarEmpresa(empresaSistema, titulo);
            return titulo.EhValido;
        }
    }
}