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
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    public partial class GeraAnuidadeEmpresaService
    {
        public Titulo GerarAnuidadeCancelamento(int empresaSistemaID, int exercicioGerarAnuidade, EMes eMesCancelamento, UsuarioLogado usuarioLogado)
        {
            return GerarAnuidadeCancelamento(empresaSistemaRepository.ObterEmpresaPorID(empresaSistemaID), exercicioGerarAnuidade, eMesCancelamento, usuarioLogado);
        }

        public Titulo GerarAnuidadeCancelamento(EmpresaSistema empresaSistema, int exercicioGerarAnuidade, EMes eMesCancelamento, UsuarioLogado usuarioLogado)
        {
            var titulo = new Titulo();

            if (!ValidarEmpresaParaCancelamentoDeRegistro(ref empresaSistema, exercicioGerarAnuidade, eMesCancelamento))
            {
                titulo.AdicionarMensagens(empresaSistema.ObterMensagens());
                titulo.EhValido = empresaSistema.EhValido;
                return titulo;
            }

            using (var transacao = new TransactionScope())
            {
                CancelarRenegociacaoDeAnuidade(empresaSistema, exercicioGerarAnuidade, titulo, usuarioLogado);
                if (!titulo.EhValido) return titulo;

                empresaSistema.CancelarAnuidadeEmpresaParaCancelamentoRegistro(exercicioGerarAnuidade, usuarioLogado.UsuarioID);
                if (!empresaSistema.EhValido)
                {
                    titulo.AdicionarQuebrasDeRegra(empresaSistema.ObterMensagens());
                    return titulo;
                }

                var criterioCobranca = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(ETipoCriterioCobranca.Anuidade_PJ, exercicioGerarAnuidade);
                if (criterioCobranca == null)
                {
                    titulo.AdicionarQuebraDeRegra("Critério cobrança não encontrado!");
                    return titulo;
                }

                //Renegociação não entra pq a consulta é feita na guia
                var tipoCriterioAnuidade = new List<ETipoCriterioCobranca> { ETipoCriterioCobranca.Anuidade_PJ, ETipoCriterioCobranca.Anuidade_PJ________Solicitação_Registro };
                var anuidadeExercicio = repository.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(empresaSistema.PessoaID, exercicioGerarAnuidade, tipoCriterioAnuidade);

                //se a anuidade do exercicio já tiver sido paga o boleto de anuidade proporcional não precisa ser gerado.
                if (anuidadeExercicio != null && anuidadeExercicio.Saldo <= 0) return titulo;

                var dataVencimento = feriadoRepository.ObterDiaUtilMaisProximo(DataInicioOperacao.LastDayOfMonth());
                var dataCancelamento = new DateTime(exercicioGerarAnuidade, (int)eMesCancelamento, 1);
                var valorAnuidade = new AnuidadeEmpresa().CalculaValorAnuidadeCancelamento(empresaSistema, criterioCobranca, dataCancelamento, eMesCancelamento);

                //subtrai o valor da anuidade, caso o mesmo tenha pago um valor menor que o duodécimo
                var valorPagoSemDescontoDasGuiasDeMulta = anuidadeExercicio?.ObterValorPagoSemDescontoDasGuiasDeMulta();
                var valorPagoSemDescontoDasGuiasQueNaoSejamDeMulta = anuidadeExercicio?.ObterValorPagoSemDescontoDasGuiasQueNaoSejamDeMulta();
                valorAnuidade -= (valorPagoSemDescontoDasGuiasDeMulta ?? 0) + (valorPagoSemDescontoDasGuiasQueNaoSejamDeMulta ?? 0);

                if (anuidadeExercicio != null && valorAnuidade <= 0)
                {
                    AtualizaAnuidadeExercicioParaCancelamentoDoRegistroQuandoJaEstaPagoDuodecimo(anuidadeExercicio, usuarioLogado.UsuarioID);
                    if (anuidadeExercicio.EhValido) anuidadeEmpresaService.AtualizarAnuidadeEParcelas(anuidadeExercicio, ETipoAnuidade.Proporcional_de_Interrupção, usuarioLogado);

                    titulo = anuidadeExercicio;
                }
                else
                {
                    titulo = new Titulo(ETipoTitulo.À_Receber, (ETipoCriterioCobranca)criterioCobranca.TipoCriterioCobrancaID, empresaSistema.PessoaID, valorAnuidade, dataVencimento, usuarioLogado.UsuarioID)
                    {
                        Pessoa = empresaSistema
                    };
                    if (!titulo.EstadoValido()) return titulo;

                    valorAnuidade = new AnuidadeEmpresa().CalculaValorAnuidadeCancelamentoSemMulta(empresaSistema, criterioCobranca, dataCancelamento, eMesCancelamento);
                    var naturezaFinanceira = criterioCobranca.ObterFaixaPeloIntervalo(empresaSistema.CapitalSocialAnuidade).NaturezaFinanceira;

                    var guia = new Guia().GerarGuiaAtribuindoAcrescimoDecrescimoDeDesconto50PorCentoQuandoHouver(criterioCobranca, naturezaFinanceira, empresaSistema, exercicioGerarAnuidade, valorAnuidade, dataVencimento, ParcelaUnica, usuarioLogado.UsuarioID);
                    guia.ValorDesconto = valorPagoSemDescontoDasGuiasQueNaoSejamDeMulta;
                    if (!titulo.AdicionarGuia(guia)) return titulo;

                    if (criterioCobranca.ExisteMultaNoPeriodo(dataCancelamento))
                    {
                        var guiaMulta = GerarGuiaMultaAnuidadeEmpresa(criterioCobranca, dataVencimento, valorAnuidade, exercicioGerarAnuidade, usuarioLogado.UsuarioID);
                        guiaMulta.ValorDesconto = valorPagoSemDescontoDasGuiasDeMulta;
                        if (!titulo.AdicionarGuia(guiaMulta)) return titulo;
                    }

                    if (anuidadeExercicio != null && anuidadeExercicio.EstaComASituacao(ESituacaoTitulo.ATIVO))
                    {
                        AtualizaAnuidadeExercicioParaCancelamentoDoRegistroQuandoJaEstaPagoDuodecimo(anuidadeExercicio, usuarioLogado.UsuarioID);

                        if (anuidadeExercicio.EhValido) anuidadeEmpresaService.AtualizarAnuidadeEParcelas(anuidadeExercicio, ETipoAnuidade.Complementar, usuarioLogado);

                        if (!anuidadeExercicio.EhValido)
                        {
                            titulo.AdicionarQuebrasDeRegra(anuidadeExercicio.ObterMensagens());
                            return titulo;
                        }
                    }

                    titulo.EhValido = repository.Inserir(titulo);
                    if (titulo.EhValido) anuidadeEmpresaService.InserirPorTitulo(titulo, ETipoAnuidade.Proporcional_de_Interrupção, usuarioLogado);

                }

                if (titulo.EhValido)
                {
                    titulo.AnuidadesEmpresaAtivas.Last(x => x.Ano == exercicioGerarAnuidade).InformarQuantidadeDuodecimoEDataSolicitacao(eMesCancelamento.ToInt32(), dataCancelamento);
                    titulo.EhValido = repository.Atualizar(titulo);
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
            var titulo = repository.ObterPorID(tituloID);

            if (titulo == null)
            {
                titulo = new Titulo();
                titulo.AdicionarQuebraDeRegra("Anuidade não encontrada!");
                return titulo;
            }

            titulo.VerificaSePodeGerarSegundaViaDeAnuidadeDeInterrupcaoEmpresa();

            if (!titulo.EhValido) return titulo;

            var anuidadeInterrupcao = titulo.AnuidadesEmpresaAtivas
                .Last(x => x.EhDoTipo(ETipoAnuidade.Proporcional_de_Interrupção));

            var empresa = anuidadeInterrupcao.EmpresaSistema;

            var criterioCobranca = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(ETipoCriterioCobranca.Anuidade_PJ, DateTime.Today.Year);

            if (criterioCobranca == null)
            {
                titulo.AdicionarQuebraDeRegra("Critério cobrança não encontrado!");
                return titulo;
            }

            var dataVencimento = feriadoRepository.ObterDiaUtilMaisProximo(DateTime.Today.LastDayOfMonth());
            var exercicio = anuidadeInterrupcao.Ano;
            var valorAnuidade = new AnuidadeEmpresa().CalculaValorAnuidadeCancelamentoSemMulta(empresa, criterioCobranca, anuidadeInterrupcao.DataSolicitacao.Value, (EMes)anuidadeInterrupcao.QuantidadeDuodecimo);
            var naturezaFinanceira = criterioCobranca.ObterFaixaPeloIntervalo(empresa.CapitalSocialAnuidade).NaturezaFinanceira;
            var parcelaAnuidade = anuidadeInterrupcao.ParcelasAtivas.Last(x => !x.ParcelaEstaPaga);
            var valorPagoSemDescontoDasGuiasDeMulta = empresa.AnuidadesEmpresaValidas.Where(x => x.Ano == exercicio)
                .Sum(x => x.Titulo?.ObterValorPagoSemDescontoDasGuiasDeMulta() ?? 0);
            var valorPagoSemDescontoDasGuiasQueNaoSejamDeMulta = empresa.AnuidadesEmpresaValidas.Where(x => x.Ano == exercicio)
                .Sum(x => x.Titulo?.ObterValorPagoSemDescontoDasGuiasQueNaoSejamDeMulta() ?? 0);

            titulo.CancelarGuiasSemPagamento(usuarioLogado.UsuarioID);

            if (!titulo.EhValido) return titulo;

            var guia = new Guia().GerarGuiaAtribuindoAcrescimoDecrescimoDeDesconto50PorCentoQuandoHouver(criterioCobranca, naturezaFinanceira, empresa, anuidadeInterrupcao.Ano, valorAnuidade, dataVencimento, parcelaAnuidade.NumeroParcela, usuarioLogado.UsuarioID);
            guia.ValorDesconto = valorPagoSemDescontoDasGuiasQueNaoSejamDeMulta;
            if (!titulo.AdicionarGuia(guia)) return titulo;

            parcelaAnuidade.AdicionarGuia(guia, usuarioLogado.UsuarioID);

            if (criterioCobranca.AnoReferencia > exercicio || criterioCobranca.ExisteMultaNoPeriodo(DateTime.Today))
            {
                var guiaMulta = GerarGuiaMultaAnuidadeEmpresa(criterioCobranca, dataVencimento, valorAnuidade, anuidadeInterrupcao.Ano, usuarioLogado.UsuarioID);
                guiaMulta.NumeroParcela = parcelaAnuidade.NumeroParcela;
                guiaMulta.ValorDesconto = valorPagoSemDescontoDasGuiasDeMulta;
                if (!titulo.AdicionarGuia(guiaMulta)) return titulo;

                parcelaAnuidade.AdicionarGuia(guiaMulta, usuarioLogado.UsuarioID);
            }

            titulo.ConfigurarSaldoEValorDoTitulo();

            if (repository.Atualizar(titulo))
                titulo.AdicionarMensagemDeSucesso($"Anuidade de interrupção de registro do exercíco {exercicio} atualizada com sucesso!");
            else
                titulo.AdicionarQuebraDeRegra($"Não foi possível atualizar a anuidade de interrupção de registro do exercíco {exercicio}!");


            return titulo;
        }

        public bool ValidarEmpresaParaCancelamentoDeRegistro(ref EmpresaSistema empresaSistema, int exercicioGerarAnuidade, EMes eMesCancelamento)
        {
            if (empresaSistema == null)
            {
                empresaSistema = new EmpresaSistema();
                empresaSistema.AdicionarQuebraDeRegra("Obrigatório informar a Empresa!");
                return false;
            }

            if (empresaSistema.QuitouAnuidade(exercicioGerarAnuidade))
            {
                empresaSistema.AdicionarMensagem("A empresa já possui anuidade Gerada e Paga para o exercício", ETipoMensagem.INFORMATIVO);
                return false;
            }

            if (eMesCancelamento == EMes.DEZEMBRO && empresaSistema.AnuidadeEstaParcelada(exercicioGerarAnuidade))
            {
                empresaSistema.AdicionarMensagem($"O Empresa está com a anuidade do exercício {exercicioGerarAnuidade} parcelada deve continuar seu pagamento!", ETipoMensagem.INFORMATIVO);
                return false;
            }


            if (empresaSistema.AnuidadeDoExercicioEstaRenegociadaComPagamento(exercicioGerarAnuidade))
            {
                empresaSistema.AdicionarMensagem($"O Empresa está com a anuidade do exercício {exercicioGerarAnuidade} renegociada deve continuar seu pagamento!", ETipoMensagem.INFORMATIVO);
                return false;
            }

            var titulo = new Titulo();

            ValidarEmpresa(empresaSistema, titulo);
            ValidaRestricao(empresaSistema, titulo);

            if (titulo.EhValido) return true;

            empresaSistema.AdicionarQuebrasDeRegra(titulo.ObterMensagens());
            return empresaSistema.EhValido;
        }

        private void CancelarRenegociacaoDeAnuidade(EmpresaSistema empresaSistema, int exercicioGerarAnuidade, Titulo titulo, UsuarioLogado usuarioLogado)
        {
            if (!empresaSistema.AnuidadeDoExercicioEstaRenegociadaSemPagamento(exercicioGerarAnuidade)) return;

            var anuidadeRenegociada = empresaSistema.ObterAnuidadeAtivaPorExercicio(exercicioGerarAnuidade);

            titulo = renegociacaoAnuidadeService.CancelarRenegociacao(anuidadeRenegociada.TituloID, usuarioLogado);
        }
        private void AtualizaAnuidadeExercicioParaCancelamentoDoRegistro(Titulo anuidadeExercicio, Titulo anuidadeGerada, int usuarioID)
        {
            if (anuidadeExercicio == null) return;

            anuidadeExercicio.CancelarGuiasSemPagamento(usuarioID);
            if (anuidadeExercicio.EhValido)
            {
                var maiorParcela = anuidadeExercicio.Guias.OrderByDescending(p => p.NumeroParcela).FirstOrDefault(x => x.SituacaoValorID == ESituacaoGuia.ATIVO)?.NumeroParcela ?? 0;
                maiorParcela++;

                foreach (var guia in anuidadeGerada.Guias) guia.NumeroParcela = maiorParcela;

                anuidadeExercicio.Guias = anuidadeExercicio.Guias.Union(anuidadeGerada.Guias).ToList();
                anuidadeExercicio.Valor = anuidadeExercicio.Guias.Where(g => g.SituacaoValorID == ESituacaoGuia.ATIVO).Sum(g => g.Valor);
                anuidadeExercicio.Saldo = anuidadeGerada.Valor;
            }

            if (!anuidadeExercicio.EhValido) return;

            anuidadeExercicio.EhValido = repository.Atualizar(anuidadeExercicio);
        }
        private void AtualizaAnuidadeExercicioParaCancelamentoDoRegistroQuandoJaEstaPagoDuodecimo(Titulo anuidadeExercicio, int usuarioID)
        {
            anuidadeExercicio.CancelarGuiasSemPagamento(usuarioID);
            if (!anuidadeExercicio.EhValido) return;

            anuidadeExercicio.Saldo = 0;
            anuidadeExercicio.Valor = anuidadeExercicio.ValorPagoComArquivoDeRetornoSemDesconto;
            anuidadeExercicio.EhValido = repository.Atualizar(anuidadeExercicio);
        }
    }
}