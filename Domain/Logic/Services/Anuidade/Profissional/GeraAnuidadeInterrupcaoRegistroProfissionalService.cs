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
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    public partial class GeraAnuidadeProfissionalService
    {
        public Titulo GerarAnuidadeInterrupcao(int profissionalID, int exercicioGerarAnuidade, EMes eMesInterrupcao, UsuarioLogado usuarioLogado)
        {
            return GerarAnuidadeInterrupcao(_profissionalSistemaRepository.ObterPorID(profissionalID), exercicioGerarAnuidade, eMesInterrupcao, usuarioLogado);
        }
        public Titulo GerarAnuidadeInterrupcao(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, EMes eMesInterrupcao, UsuarioLogado usuarioLogado)
        {
            var titulo = new Titulo();

            if (!ValidarProfissionalParaCancelamentoDeRegistro(ref profissionalSistema, exercicioGerarAnuidade, eMesInterrupcao))
            {
                titulo.AdicionarMensagens(profissionalSistema.ObterMensagens());
                titulo.EhValido = profissionalSistema.EhValido;
                return titulo;
            }

            using (var transacao = new TransactionScope())
            {
                CancelarRenegociacaoDeAnuidade(profissionalSistema, exercicioGerarAnuidade, titulo, usuarioLogado);
                if (!titulo.EhValido) return titulo;

                profissionalSistema.CancelarAnuidadeProfissionalParaInterrupcaoRegistro(exercicioGerarAnuidade, usuarioLogado.UsuarioID);
                if (!profissionalSistema.EhValido)
                {
                    titulo.AdicionarQuebrasDeRegra(profissionalSistema.ObterMensagens());
                    return titulo;
                }

                var criterioCobranca = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio((ETipoCriterioCobranca)profissionalSistema.TipoCriterioCobrancaAnuidade, exercicioGerarAnuidade);
                if (criterioCobranca == null)
                {
                    titulo.AdicionarQuebraDeRegra("Não foi possível obter o critério cobrança!");
                    return titulo;
                }

                //Renegociação não entra pq a consulta é feita na guia
                var tipoCriterioAnuidade = new List<ETipoCriterioCobranca> { ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Superior, ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Técnico, ETipoCriterioCobranca.Anuidade_PF________Nível_Superior, ETipoCriterioCobranca.Anuidade_PF________Nível_Técnico };
                var anuidadeExercicio = _repository.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(profissionalSistema.PessoaID, exercicioGerarAnuidade, tipoCriterioAnuidade);

                //se a anuidade do exercicio já tiver sido paga o boleto de anuidade proporcional não precisa ser gerado.
                if (anuidadeExercicio != null && anuidadeExercicio.Saldo <= 0)
                {
                    transacao.Complete();
                    return titulo;
                }

                var dataVencimento = ObterDataVencimentoGuia(criterioCobranca, DataInicioOperacao); //_feriadoRepository.ObterDiaUtilMaisProximo(DataInicioOperacao.LastDayOfMonth());
                var dataCancelamento = new DateTime(exercicioGerarAnuidade, (int)eMesInterrupcao, 1);
                var exercicioLimiteDescontoEmpresarioIndividual = ObterExercicioLimiteDescontoEmpresarioIndividual();
                var valorAnuidade = new AnuidadeProfissional().CalculaValorAnuidadeInterrupcao(profissionalSistema, criterioCobranca, dataCancelamento, eMesInterrupcao, exercicioLimiteDescontoEmpresarioIndividual);

                //subtrai o valor da anuidade, caso o mesmo tenha pago um valor menor que o duodécimo
                var valorPagoSemDescontoDasGuiasDeMulta = anuidadeExercicio?.ObterValorPagoSemDescontoDasGuiasDeMulta();
                var valorPagoSemDescontoDasGuiasQueNaoSejamDeMulta = anuidadeExercicio?.ObterValorPagoSemDescontoDasGuiasQueNaoSejamDeMulta();
                valorAnuidade -= (valorPagoSemDescontoDasGuiasDeMulta ?? 0) + (valorPagoSemDescontoDasGuiasQueNaoSejamDeMulta ?? 0);

                if (anuidadeExercicio != null && valorAnuidade <= 0)
                {
                    AtualizaAnuidadeExercicioParaInterrupcaoDoRegistroQuandoJaPossuiPagamento(anuidadeExercicio, usuarioLogado.UsuarioID);
                    if (anuidadeExercicio.EhValido) _anuidadeProfissionalService.AtualizarAnuidadeEParcelas(anuidadeExercicio, ETipoAnuidade.Proporcional_de_Interrupção, usuarioLogado);

                    titulo = anuidadeExercicio;
                }
                else
                {
                    titulo = new Titulo(ETipoTitulo.À_Receber, (ETipoCriterioCobranca)criterioCobranca.TipoCriterioCobrancaID, profissionalSistema.PessoaID, valorAnuidade, dataVencimento, usuarioLogado.UsuarioID)
                    {
                        Pessoa = profissionalSistema
                    };
                    if (!titulo.EstadoValido()) return titulo;

                    valorAnuidade = new AnuidadeProfissional().CalculaValorAnuidadeInterrupcaoSemMulta(profissionalSistema, criterioCobranca, dataCancelamento, eMesInterrupcao, exercicioLimiteDescontoEmpresarioIndividual);

                    var guia = new Guia().GerarGuiaAtribuindoAcrescimoDecrescimoDeDesconto90PorCentoQuandoHouver(criterioCobranca, profissionalSistema, exercicioGerarAnuidade, valorAnuidade, dataVencimento, ParcelaUnica, DataInicioOperacao, usuarioLogado.UsuarioID, exercicioLimiteDescontoEmpresarioIndividual);
                    guia.ValorDesconto = valorPagoSemDescontoDasGuiasQueNaoSejamDeMulta;
                    if (!titulo.AdicionarGuia(guia)) return titulo;

                    if (criterioCobranca.ExisteMultaNoPeriodo(dataCancelamento))
                    {
                        var guiaMulta = GerarGuiaMultaAnuidadeProfissional(criterioCobranca, dataVencimento, valorAnuidade, exercicioGerarAnuidade, usuarioLogado.UsuarioID);
                        guiaMulta.ValorDesconto = valorPagoSemDescontoDasGuiasDeMulta;
                        if (!titulo.AdicionarGuia(guiaMulta)) return titulo;
                    }

                    if (anuidadeExercicio != null && anuidadeExercicio.EstaComASituacao(ESituacaoTitulo.ATIVO))
                    {
                        AtualizaAnuidadeExercicioParaInterrupcaoDoRegistroQuandoJaPossuiPagamento(anuidadeExercicio, usuarioLogado.UsuarioID);

                        if (anuidadeExercicio.EhValido)
                            _anuidadeProfissionalService.AtualizarAnuidadeEParcelas(anuidadeExercicio, ETipoAnuidade.Complementar, usuarioLogado);

                        if (!anuidadeExercicio.EhValido)
                        {
                            titulo.AdicionarQuebrasDeRegra(anuidadeExercicio.ObterMensagens());
                            return titulo;
                        }
                    }

                    titulo.EhValido = _repository.Inserir(titulo);
                    if (titulo.EhValido) _anuidadeProfissionalService.InserirPorTitulo(titulo, ETipoAnuidade.Proporcional_de_Interrupção, usuarioLogado);

                }

                if (titulo.EhValido)
                {
                    titulo.AnuidadesProfissionalAtivas.Last(x => x.Ano == exercicioGerarAnuidade && x.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Interrupção).InformarQuantidadeDuodecimoEDataSolicitacao(eMesInterrupcao.ToInt32(), dataCancelamento);
                    titulo.EhValido = _repository.Atualizar(titulo);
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
        public Titulo AtualizarAnuidadeInterrupcao(int tituloID, UsuarioLogado usuarioLogado)
        {
            var titulo = _repository.ObterPorID(tituloID);

            if (titulo == null)
            {
                titulo = new Titulo();
                titulo.AdicionarQuebraDeRegra("Anuidade não encontrada!");
                return titulo;
            }

            titulo.VerificaSePodeGerarSegundaViaDeAnuidadeDeInterrupcaoProfissional();

            if (!titulo.EhValido) return titulo;

            var anuidadeInterrupcao = titulo.AnuidadesProfissionalAtivas
                .Last(x => x.EhDoTipo(ETipoAnuidade.Proporcional_de_Interrupção));

            var profissional = anuidadeInterrupcao.ProfissionalSistema;

            var criterioCobranca = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio((ETipoCriterioCobranca)profissional.TipoCriterioCobrancaAnuidade, DateTime.Today.Year);
            
            if (criterioCobranca == null)
            {
                titulo.AdicionarQuebraDeRegra("Critério cobrança não encontrado!");
                return titulo;
            }

            var dataVencimento = ObterDataVencimentoGuia(criterioCobranca, DateTime.Today);
            var exercicio = anuidadeInterrupcao.Ano;
            var exercicioLimiteDescontoEmpresarioIndividual = ObterExercicioLimiteDescontoEmpresarioIndividual();
            var valorAnuidade = new AnuidadeProfissional().CalculaValorAtualizacaoAnuidadeInterrupcaoSemMulta(profissional, criterioCobranca, DateTime.Today,exercicio, (EMes)anuidadeInterrupcao.QuantidadeDuodecimo, exercicioLimiteDescontoEmpresarioIndividual);
            var valorPagoSemDescontoDasGuiasDeMulta = profissional.AnuidadesProfissionalValidas.Where(x => x.Ano == exercicio)
                .Sum(x => x.Titulo?.ObterValorPagoSemDescontoDasGuiasDeMulta() ?? 0);
            var valorPagoSemDescontoDasGuiasQueNaoSejamDeMulta = profissional.AnuidadesProfissionalValidas.Where(x => x.Ano == exercicio)
                .Sum(x => x.Titulo?.ObterValorPagoSemDescontoDasGuiasQueNaoSejamDeMulta() ?? 0);

            var parcelaAnuidade = anuidadeInterrupcao.ParcelasValidas.Last(x => !x.ParcelaEstaPaga);

            titulo.CancelarGuiasSemPagamento(usuarioLogado.UsuarioID);
            
            if (!titulo.EhValido) return titulo;

            var guia = new Guia().GerarGuiaAtribuindoAcrescimoDecrescimoDeDesconto90PorCentoQuandoHouver(criterioCobranca, profissional, exercicio, valorAnuidade, dataVencimento, parcelaAnuidade.NumeroParcela, DataInicioOperacao, usuarioLogado.UsuarioID, exercicioLimiteDescontoEmpresarioIndividual);
            guia.ValorDesconto = valorPagoSemDescontoDasGuiasQueNaoSejamDeMulta;
            if (!titulo.AdicionarGuia(guia)) return titulo;
            
            parcelaAnuidade.AdicionarGuia(guia,usuarioLogado.UsuarioID);

            if (criterioCobranca.AnoReferencia > exercicio || criterioCobranca.ExisteMultaNoPeriodo(DateTime.Today))
            {
                var guiaMulta = GerarGuiaMultaAnuidadeProfissional(criterioCobranca, dataVencimento, valorAnuidade, exercicio, usuarioLogado.UsuarioID);
                guiaMulta.NumeroParcela = parcelaAnuidade.NumeroParcela;
                guiaMulta.ValorDesconto = valorPagoSemDescontoDasGuiasDeMulta;
                if (!titulo.AdicionarGuia(guiaMulta)) return titulo;

                parcelaAnuidade.AdicionarGuia(guiaMulta,usuarioLogado.UsuarioID);
            }

            titulo.ConfigurarSaldoEValorDoTitulo();

            if (_repository.Atualizar(titulo))
                titulo.AdicionarMensagemDeSucesso($"Anuidade de interrupção de registro do exercíco {exercicio} atualizada com sucesso!");
            else
                titulo.AdicionarQuebraDeRegra($"Não foi possível atualizar a anuidade de interrupção de registro do exercíco {exercicio}!");


            return titulo;
        }
        private void AtualizaAnuidadeExercicioParaInterrupcaoDoRegistroQuandoJaPossuiPagamento(Titulo anuidadeExercicio, int usuarioID)
        {
            anuidadeExercicio.CancelarGuiasSemPagamento(usuarioID);
            if (!anuidadeExercicio.EhValido) return;

            anuidadeExercicio.Saldo = 0;
            anuidadeExercicio.Valor = anuidadeExercicio.ValorPagoComArquivoDeRetornoSemDesconto;
            anuidadeExercicio.EhValido = _repository.Atualizar(anuidadeExercicio);
        }
        private void CancelarRenegociacaoDeAnuidade(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, Titulo titulo, UsuarioLogado usuarioLogado)
        {
            if (!profissionalSistema.AnuidadeDoExercicioEstaRenegociadaSemPagamento(exercicioGerarAnuidade)) return;

            var anuidadeRenegociada = profissionalSistema.ObterAnuidadeAtivaPorExercicio(exercicioGerarAnuidade);
            titulo = _renegociacaoAnuidadeService.CancelarRenegociacao(anuidadeRenegociada.TituloID.Value, usuarioLogado);
        }
        private bool ValidarProfissionalParaCancelamentoDeRegistro(ref ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade,EMes eMesInterrupcao)
        {
            if (profissionalSistema == null)
            {
                profissionalSistema = new ProfissionalSistema();
                profissionalSistema.AdicionarQuebraDeRegra("Obrigatório informar o Profissional!");
                return false;
            }

            if (profissionalSistema.QuitouAnuidade(exercicioGerarAnuidade))
            {
                profissionalSistema.AdicionarMensagem("O Profissional já possui anuidade Gerada e Paga para o exercício", ETipoMensagem.INFORMATIVO);
                return false;
            }

            if(eMesInterrupcao == EMes.DEZEMBRO && profissionalSistema.AnuidadeEstaParcelada(exercicioGerarAnuidade))
            {
                profissionalSistema.AdicionarMensagem($"O Profissional está com a anuidade do exercício {exercicioGerarAnuidade} parcelada deve continuar seu pagamento!", ETipoMensagem.INFORMATIVO);
                return false;
            }

            if (profissionalSistema.AnuidadeDoExercicioEstaRenegociadaComPagamento(exercicioGerarAnuidade) && profissionalSistema.AnuidadeDoExercicioEstaRenegociadaComPagamento(exercicioGerarAnuidade - 1))
            {
                profissionalSistema.AdicionarMensagem($"O Profissional está com a anuidade do exercício {exercicioGerarAnuidade} renegociada deve continuar seu pagamento!", ETipoMensagem.INFORMATIVO);
                return false;
            }

            var titulo = new Titulo();
            titulo = ValidarProfissionalSistemaAtivo(profissionalSistema, titulo, exercicioGerarAnuidade, false);
            if (titulo.EhValido) return profissionalSistema.EhValido;

            profissionalSistema.AdicionarMensagens(titulo.ObterMensagens());
            return profissionalSistema.EhValido = false;
        }
    }
}