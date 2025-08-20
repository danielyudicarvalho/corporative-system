namespace Domain.Logic.Services.Anuidade.Profissional
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Anuidade;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Financeiro;
    using FluentDateTime;
    using System;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;
    public partial class GeraAnuidadeProfissionalService
    {
        public Titulo GerarAnuidadeRegistro(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, EMes eMesRegistro, UsuarioLogado usuarioLogado)
        {
            return GerarAnuidadeRegistroOuReabilitacaoRegistro(true, profissionalSistema, exercicioGerarAnuidade, eMesRegistro, usuarioLogado);
        }
        public Titulo GerarAnuidadeReabilitacaoRegistro(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, EMes eMesRegistro, UsuarioLogado usuarioLogado)
        {
            return GerarAnuidadeRegistroOuReabilitacaoRegistro(false, profissionalSistema, exercicioGerarAnuidade, eMesRegistro, usuarioLogado);
        }
        private Titulo GerarAnuidadeRegistroOuReabilitacaoRegistro(bool ehPrimeiroRegistro, ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, EMes eMesRegistro, UsuarioLogado usuarioLogado)
        {
            var titulo = new Titulo();
            var anuidadeProfissional = new AnuidadeProfissional();
            if (!ValidaGeracaoAnuidadeRegistroOuReabilitacaoRegistro(ref titulo, anuidadeProfissional, profissionalSistema, exercicioGerarAnuidade, ehPrimeiroRegistro)) return titulo;

            var tipoCriterio = profissionalSistema.TipoCriterioCobrancaAnuidade == ETipoCriterioCobrancaAnuidade.Anuidade_PF________Nível_Superior ? ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Superior : ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Técnico;
            var criterioCobranca = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(tipoCriterio, exercicioGerarAnuidade);
            if (!criterioCobranca.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(criterioCobranca.ObterMensagens());
                return titulo;
            }

            var dataVencimento = _feriadoRepository.ObterDiaUtilMaisProximo(DataInicioOperacao.LastDayOfMonth());
            var dataGeracao = new DateTime(exercicioGerarAnuidade, (int)eMesRegistro, 1);
            var exercicioLimiteDescontoEmpresarioIndividual = ObterExercicioLimiteDescontoEmpresarioIndividual();
            var valorAnuidade = ehPrimeiroRegistro ? anuidadeProfissional.CalculaValorAnuidadeRegistro(profissionalSistema, criterioCobranca, dataGeracao, eMesRegistro, exercicioLimiteDescontoEmpresarioIndividual) : anuidadeProfissional.CalculaValorAnuidadeDuodecimo(profissionalSistema, criterioCobranca, dataGeracao, eMesRegistro, exercicioLimiteDescontoEmpresarioIndividual);

            titulo = new Titulo(ETipoTitulo.À_Receber, (ETipoCriterioCobranca)criterioCobranca.TipoCriterioCobrancaID, profissionalSistema.PessoaID, valorAnuidade, dataGeracao.LastDayOfMonth(), usuarioLogado.UsuarioID)
            {
                Pessoa = profissionalSistema
            };
            if (!titulo.EstadoValido(dataGeracao.LastDayOfMonth())) return titulo;

            var guia = new Guia().GerarGuiaAtribuindoAcrescimoDecrescimoDeDesconto50Ou90PorCentoQuandoHouver(criterioCobranca, profissionalSistema, ehPrimeiroRegistro, exercicioGerarAnuidade, valorAnuidade, dataVencimento, ParcelaUnica, DataInicioOperacao, usuarioLogado.UsuarioID, exercicioLimiteDescontoEmpresarioIndividual);
            titulo.AdicionarGuia(guia);
            if (!titulo.EhValido) return titulo;

            //Descontos não são acumulativos
            if (eMesRegistro == EMes.JANEIRO && valorAnuidade == criterioCobranca.Valor)
                AtribuirDescontoEmJaneiroOuFevereiroNaGuia(profissionalSistema, exercicioGerarAnuidade, criterioCobranca, titulo.Guias.First(), dataGeracao, exercicioLimiteDescontoEmpresarioIndividual);

            if (!titulo.EhValido) return titulo;

            using (var transacao = new TransactionScope())
            {
                titulo.EhValido = _repository.Inserir(titulo);
                if (titulo.EhValido)
                {
                    var tipoAnuidadeValorID = ehPrimeiroRegistro ? ETipoAnuidade.Primeira_Anuidade : ETipoAnuidade.Proporcional_de_Reabilitação;
                    _anuidadeProfissionalService.InserirPorTitulo(titulo, tipoAnuidadeValorID, usuarioLogado);
                    if (titulo.EhValido)
                    {
                        titulo.AnuidadesProfissionalAtivas.Last(x => x.Ano == exercicioGerarAnuidade && x.TipoAnuidadeValorID == tipoAnuidadeValorID).InformarQuantidadeDuodecimoEDataSolicitacao(anuidadeProfissional.DiferencaDeMesesParaCalculoAnuidadeRegistro(eMesRegistro), dataGeracao);
                        titulo.EhValido = _repository.Atualizar(titulo);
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
        private bool ValidaGeracaoAnuidadeRegistroOuReabilitacaoRegistro(ref Titulo titulo, AnuidadeProfissional anuidadeProfissional, ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, bool ehPrimeiroRegistro)
        {
            if (exercicioGerarAnuidade < Today.Year)
            {
                titulo.AdicionarQuebraDeRegra("Só é permitido gerar primeira anuidade paar o exercício corrente!");
                return false;
            }

            if (!profissionalSistema.EstaInativoPeloMotivo(EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO))
            {
                if (profissionalSistema.QuantidadeDeExerciciosEmAberto() != 0)
                {
                    titulo.AdicionarQuebraDeRegra("O Profissional possui débito de anuidade!");
                    return titulo.EhValido = false;
                }

                if (profissionalSistema.PossuiAnuidadeDoExercicioGeradaAtiva(exercicioGerarAnuidade, ETipoAnuidade.Integral))
                {
                    titulo.AdicionarMensagem("O Profissional possui anuidade Gerada e Paga para o exercício", ETipoMensagem.INFORMATIVO);
                    return false;
                }
            }

            profissionalSistema.ProfissionalEsta(ehPrimeiroRegistro ? ESituacaoProfissionalSistema.PENDENTE : ESituacaoProfissionalSistema.INATIVO);

            titulo = ValidarProfissionalSistema(profissionalSistema, titulo, exercicioGerarAnuidade, false);
            return titulo.EhValido;
        }
    }
}