namespace Domain.Logic.Services.Anuidade.Profissional
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Anuidade;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Financeiro;
    using System;
    using System.Linq;

    public partial class GeraAnuidadeProfissionalService
    {
        public Titulo GerarAnuidadeConversaoProrrogacao(ProfissionalSistema profissionalSistema, ProfissionalTitulo profissionalTitulo, int exercicioAnuidade, EMes mes, UsuarioLogado usuarioLogado)
        {
            var titulo = new Titulo();
            var anuidadeProfissional = new AnuidadeProfissional();

            profissionalTitulo.VerificaSePossuiTituloProvisorio(profissionalTitulo, profissionalSistema.Titulos.AsEnumerable());
            if (!profissionalTitulo.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(profissionalTitulo.ObterMensagens());
                return titulo;
            }

            var tipoCriterioCobrancaAnuidadePessoaFisica = TipoCriterioCobranca.ObterTipoCriterioCobrancaAnuidadePessoaFisica(profissionalTitulo.TituloProfissional.NivelFormacaoID);

            if (tipoCriterioCobrancaAnuidadePessoaFisica == ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico && profissionalSistema.TipoCriterioCobrancaAnuidade == ETipoCriterioCobrancaAnuidade.Anuidade_PF________Nível_Superior)
                tipoCriterioCobrancaAnuidadePessoaFisica = ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior;

            if (profissionalSistema.PossuiAnuidadeDoExercicioGeradaAtiva(exercicioAnuidade, tipoCriterioCobrancaAnuidadePessoaFisica, ETipoAnuidade.Integral) || profissionalSistema.PossuiAnuidadeDoExercicioGeradaAtiva( exercicioAnuidade, tipoCriterioCobrancaAnuidadePessoaFisica, ETipoAnuidade.Primeira_Anuidade))
            {
                titulo.AdicionarMensagem("Profissional já possui anuidade gerada!", ETipoMensagem.INFORMATIVO);
                return titulo;
            }

            titulo = GerarAnuidadeConversaoProrrogacao(profissionalSistema, titulo, exercicioAnuidade, mes, usuarioLogado.UsuarioID);
            if (!titulo.EhValido || titulo.Valor == 0) return titulo;

            VerificaSeOValorDoTituloEIgualASomaDosValoresDasGuiasAtivas(titulo);
            if (!titulo.EhValido)
            {
                titulo.AdicionarQuebraDeRegra("Não foi possível gerar a anuidade!");
                return titulo;
            }

            var tipo = mes == EMes.JANEIRO ? ETipoAnuidade.Integral : ETipoAnuidade.Complementar;
            titulo.AnuidadesProfissional = _anuidadeProfissionalService.MontarAnuidades(titulo, tipo, usuarioLogado);
            if (!titulo.EhValido) return titulo;

            if (tipo == ETipoAnuidade.Complementar)
                titulo.AnuidadesProfissionalAtivas.Last(x => x.Ano == exercicioAnuidade && x.TipoAnuidadeValorID == tipo).InformarQuantidadeDuodecimoEDataSolicitacao(anuidadeProfissional.DiferencaDeMesesParaCalculoAnuidadeRegistro(mes), new DateTime(exercicioAnuidade, (int)mes, 1));

            titulo.EhValido = _repository.Inserir(titulo);
            if (titulo.EhValido)
                titulo.AdicionarMensagemDeSucesso("Anuidade gerada com sucesso!");
            else
                titulo.AdicionarQuebraDeRegra("Não foi possível gerar a anuidade!");

            return titulo;
        }

        /// <summary>
        /// Utilizar somente em teste
        /// </summary>
        /// <param name="profissionalSistema"></param>
        /// <param name="profissionalTitulo"></param>
        /// <param name="dataInicioOperacao"></param>
        /// <param name="exercicioAnuidade"></param>
        /// <param name="mes"></param>
        /// <param name="usuarioLogado"></param>
        /// <returns></returns>
        public Titulo GerarAnuidadeConversaoDeTitulo(ProfissionalSistema profissionalSistema, ProfissionalTitulo profissionalTitulo, DateTime dataInicioOperacao, int exercicioAnuidade, EMes mes, UsuarioLogado usuarioLogado)
        {
            DataInicioOperacao = dataInicioOperacao;
            return GerarAnuidadeConversaoProrrogacao(profissionalSistema, profissionalTitulo, exercicioAnuidade, mes, usuarioLogado);
        }

        private Titulo GerarAnuidadeConversaoProrrogacao(ProfissionalSistema profissionalSistema, Titulo titulo, int exercicioAnuidade, EMes mes, int usuarioID)
        {
            var criterioCobranca = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio((ETipoCriterioCobranca)profissionalSistema.TipoCriterioCobrancaAnuidade, exercicioAnuidade);
            criterioCobranca.CriterioValidoParaGerarAnuidadeProfissionalSistema();
            if (!criterioCobranca.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(criterioCobranca.ObterMensagens());
                return titulo;
            }

            var dataCalculo = new DateTime(exercicioAnuidade, (int)mes, DataInicioOperacao.Day);
            var valorJaPago = profissionalSistema.AnuidadesProfissionalValidas.LastOrDefault(ap => ap.Ano == exercicioAnuidade)?.Titulo?.GuiasAtivas?.Where(g => g.CriterioCobranca.AnoReferencia == exercicioAnuidade).Sum(g => g.Valor) ?? 0;

            var exercicioLimiteDescontoEmpresarioIndividual = ObterExercicioLimiteDescontoEmpresarioIndividual();
            var valorAnuidade = new AnuidadeProfissional().CalculaValorAnuidadeDuodecimo(profissionalSistema, criterioCobranca, dataCalculo, mes, exercicioLimiteDescontoEmpresarioIndividual) - valorJaPago;
            if (valorAnuidade <= 0)
            {
                titulo.AdicionarMensagem("Não há necessidade de gerar a anuidade nível superior pois a diferença do duodécimo é inferior ao valor atual.!", ETipoMensagem.INFORMATIVO);
                return titulo;
            }

            var dataVencimento = ObterDataVencimentoGuia(criterioCobranca, DataInicioOperacao);//_feriadoRepository.ObterDiaUtilMaisProximo(DataInicioOperacao.LastDayOfMonth());
            titulo = new Titulo(ETipoTitulo.À_Receber, (ETipoCriterioCobranca)profissionalSistema.TipoCriterioCobrancaAnuidade, profissionalSistema.PessoaID, valorAnuidade, dataVencimento, usuarioID)
            {
                Pessoa = profissionalSistema
            };
            return !titulo.EstadoValido(DataInicioOperacao) ? titulo : AdicionarGuiaExercicioConversaoProrrogacao(titulo, profissionalSistema, mes, valorAnuidade, criterioCobranca, dataVencimento, exercicioAnuidade, usuarioID);
        }
        private Titulo AdicionarGuiaExercicioConversaoProrrogacao(Titulo titulo, ProfissionalSistema profissionalSistema, EMes mes, decimal valorAnuidade, CriterioCobranca criterioCobranca, DateTime dataVencimento, int exercicio, int usuarioID)
        {
            var exercicioLimiteDescontoEmpresarioIndividual = ObterExercicioLimiteDescontoEmpresarioIndividual();
            var guia = new Guia().GerarGuiaAtribuindoAcrescimoDecrescimoDeDesconto90PorCentoQuandoHouver(criterioCobranca, profissionalSistema, exercicio, valorAnuidade, dataVencimento, ParcelaUnica, DataInicioOperacao, usuarioID, exercicioLimiteDescontoEmpresarioIndividual);
            if (mes == EMes.JANEIRO) guia.ValorDesconto = criterioCobranca.CalculaValorDeDesconto(valorAnuidade, DataInicioOperacao);

            titulo.AdicionarGuia(guia,DataInicioOperacao);
            return titulo;
        }
    }
}