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
        public Titulo GerarAnuidadeInclusaoDeTitulo(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, EMes eMesInclusao, UsuarioLogado usuarioLogado)
        {
            var titulo = new Titulo();
            var anuidadeProfissional = new AnuidadeProfissional();
            if (!ValidaGeracaoAnuidadeInclusaoTitulo(ref titulo, anuidadeProfissional, profissionalSistema, exercicioGerarAnuidade)) return titulo;

            var criterioCobranca = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(ETipoCriterioCobranca.Anuidade_PF________Nível_Superior, exercicioGerarAnuidade);
            if (!criterioCobranca.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(criterioCobranca.ObterMensagens());
                return titulo;
            }

            //Renegociação não entra pq a consulta é feita na guia
            var tipoCriterioAnuidade = new List<ETipoCriterioCobranca> { ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Técnico, ETipoCriterioCobranca.Anuidade_PF________Nível_Técnico };
            var anuidadeExercicio = _repository.ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(profissionalSistema.PessoaID, exercicioGerarAnuidade, tipoCriterioAnuidade);
            var anuidadePagaEmOutroCrea = profissionalSistema.AnuidadesProfissionalValidas.FirstOrDefault(x => x.Ano == exercicioGerarAnuidade && (x.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Recebida || x.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Recebida_por_Solicitação_de_Baixa_de_Anuidade) && x.TipoCriterioCobrancaID == ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico);
            var dataVencimento = ObterDataVencimentoGuia(criterioCobranca, DataInicioOperacao);// _feriadoRepository.ObterDiaUtilMaisProximo(DataInicioOperacao.LastDayOfMonth());
            var dataInclusao = new DateTime(exercicioGerarAnuidade, (int)eMesInclusao, 1);
            var exercicioLimiteDescontoEmpresarioIndividual = ObterExercicioLimiteDescontoEmpresarioIndividual();
            var valorAnuidade = anuidadeProfissional.CalculaValorAnuidadeDuodecimo(profissionalSistema, criterioCobranca, dataInclusao, eMesInclusao, exercicioLimiteDescontoEmpresarioIndividual);

            //subtrai o valor da anuidade
            if (anuidadeExercicio != null)
                valorAnuidade -= anuidadeExercicio.Guias.Where(x => tipoCriterioAnuidade.Cast<int>().AsEnumerable().Contains(x.CriterioCobranca.TipoCriterioCobrancaID) && x.SituacaoValorID == ESituacaoGuia.ATIVO).Sum(x => x.Valor);

            else if (anuidadePagaEmOutroCrea != null)
            {
                var criterioCobrancaNivelTecnico = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(ETipoCriterioCobranca.Anuidade_PF________Nível_Técnico, exercicioGerarAnuidade);
                valorAnuidade -= criterioCobrancaNivelTecnico.Valor ?? 0;
            }

            valorAnuidade = decimal.Round(valorAnuidade, 2);
            if (valorAnuidade <= 0)
            {
                titulo.AdicionarMensagem("Não há necessidade de gerar a anuidade nível superior pois a diferença do duodécimo é inferior ao de nível técnico.!", ETipoMensagem.INFORMATIVO);
                return titulo;
            }

            using (var transacao = new TransactionScope())
            {
                titulo = new Titulo(ETipoTitulo.À_Receber, (ETipoCriterioCobranca)criterioCobranca.TipoCriterioCobrancaID, profissionalSistema.PessoaID, valorAnuidade, dataVencimento, usuarioLogado.UsuarioID)
                {
                    Pessoa = profissionalSistema
                };
                if (!titulo.EstadoValido()) return titulo;

                var guia = new Guia().GerarGuiaAtribuindoAcrescimoDecrescimoDeDesconto90PorCentoQuandoHouver(criterioCobranca, profissionalSistema, exercicioGerarAnuidade, valorAnuidade, dataVencimento, ParcelaUnica, DataInicioOperacao, usuarioLogado.UsuarioID, exercicioLimiteDescontoEmpresarioIndividual);
                titulo.AdicionarGuia(guia);
                if (!titulo.EhValido) return titulo;

                //Descontos não são acumulativos
                if (eMesInclusao == EMes.JANEIRO) AtribuirDescontoEmJaneiroOuFevereiroNaGuia(profissionalSistema, exercicioGerarAnuidade, criterioCobranca, titulo.Guias.First(), dataInclusao, exercicioLimiteDescontoEmpresarioIndividual);
                
                if (!titulo.EhValido) return titulo;

                titulo.EhValido = _repository.Inserir(titulo);
                if (titulo.EhValido)
                {
                    _anuidadeProfissionalService.InserirPorTitulo(titulo, ETipoAnuidade.Complementar, usuarioLogado);
                    titulo.AnuidadesProfissionalAtivas.Last(x => x.Ano == exercicioGerarAnuidade && x.TipoAnuidadeValorID == ETipoAnuidade.Complementar).InformarQuantidadeDuodecimoEDataSolicitacao(anuidadeProfissional.DiferencaDeMesesParaCalculoAnuidadeRegistro(eMesInclusao), dataInclusao);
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

        private bool ValidaGeracaoAnuidadeInclusaoTitulo(ref Titulo titulo, AnuidadeProfissional anuidadeProfissional, ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade)
        {
            if (profissionalSistema.TipoFormacaoCriterio != ETipoFormacaoCriterio.GRADUAÇÃO)
            {
                titulo.AdicionarQuebraDeRegra("Profissional não possui Nível Superior para geração de anuidade na inclusão de novo título!");
                return titulo.EhValido;
            }

            if (profissionalSistema.ExisteAnuidadeDoExercicioGeradaEAtivaParaTipoCriterioCobranca( exercicioGerarAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior))
            {
                titulo.AdicionarMensagem("O Profissional já possui anuidade de Nível Superior Gerada!", ETipoMensagem.INFORMATIVO);
                return false;
            }

            titulo = ValidarProfissionalSistemaAtivo(profissionalSistema, titulo, exercicioGerarAnuidade, false);
            return titulo.EhValido;
        }
    }
}