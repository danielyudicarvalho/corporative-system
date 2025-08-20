using Business.Architecture;
using Commons.Util;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Financeiro;
using LinqKit;
using Repository.Logic.Modules.Financeiro;
using Repository.Logic.Modules.IFinanceiro;
using System;
using System.Linq;
using System.Linq.Expressions;

namespace Business.Logic.Financeiro
{
    public class INPCBusiness : BaseBusiness<INPC>
    {
        private readonly IINPCRepository repository;

        private Expression<Func<INPC, bool>> predicado;
        public IQueryable<INPC> INPCs { get; set; }

        public INPCBusiness()
        {
            repository = new INPCRepository();
        }

        public override void ConsultarPaginacao()
        {
            PrepararParametrosDaConsulta();

            QtdtItens = ContarPaginacao();
            QtdPaginas = (QtdtItens > (int)ELimite.MAXIMO_POR_PAGINA ? (QtdtItens / (int)ELimite.MAXIMO_POR_PAGINA) : 0);

            if ((QtdtItens % (int)ELimite.MAXIMO_POR_PAGINA) > 0)
                QtdPaginas++;
            if (QtdtItens > 0)
            {
                int inicioPesquisa = (PaginaAtual > 0) ? (PaginaAtual - 1) * (int)ELimite.MAXIMO_POR_PAGINA : 0;
                INPCs = repository.ObterUtlilizandoPredicadoPaginandoDecrescenteAnoMes(predicado, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        public bool ExisteAtivo(int ano, int mes)
        {
            return repository.Existe(x => x.AnoReferencia == ano && x.MesReferencia == mes && x.SituacaoValorID == ESituacaoINPC.ATIVO);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<INPC>();
            predicado = c => true;

            if (Entidade.SituacaoValorID != 0)
                predicado = predicado.And(e => e.SituacaoValorID == Entidade.SituacaoValorID);

            if (Entidade.AnoReferencia != 0)
                predicado = predicado.And(e => e.AnoReferencia == Entidade.AnoReferencia);

            if (Entidade.MesReferencia != 0)
                predicado = predicado.And(e => e.MesReferencia == Entidade.MesReferencia);
        }

        protected override bool EstadoValido()
        {
            if (Entidade.SituacaoValorID == 0)
            {
                AdicionarMensagem("Informe a situação!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.MesReferencia == 0)
            {
                AdicionarMensagem("Informe o Mês!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.AnoReferencia == 0)
            {
                AdicionarMensagem("Informe o Ano!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.MesReferencia <= 0 || Entidade.MesReferencia > 12)
            {
                AdicionarMensagem("Mês inválido!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.AnoReferencia < 1979) // ano de criacao do crea
            {
                AdicionarMensagem("Ano inválido!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.INPCID == 0)
            {
                // nao lança do mes atual e nem mes futuro
                if (new DateTime(Entidade.AnoReferencia, Entidade.MesReferencia, 1) >= new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1))
                {
                    AdicionarMensagem("Não é permitido lançar INPC para período atual e nem para período futuro!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return EhValido = false;
                }

                if (ExisteAtivo(Entidade.AnoReferencia, Entidade.MesReferencia))
                {
                    AdicionarMensagem("Já existe essa combinação (Ano Mês) ativa cadastrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return EhValido = false;
                }
            }

            if (Entidade.Porcentagem < -100)
            {
                AdicionarMensagem("Porcentagem não pode ser menor que -100%!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.Porcentagem > 100)
            {
                AdicionarMensagem("Porcentagem não pode ser maior que 100%!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido = true;
        }

        private decimal ObterFatorMultiplicacao(DateTime dataInicio, DateTime dataFinal)
        {
            var indices = repository.ObterSomente(x => x.SituacaoValorID == ESituacaoINPC.ATIVO &&
                                                       (dataInicio.Month <= x.MesReferencia && dataInicio.Year <= x.AnoReferencia) &&
                                                       (x.MesReferencia <= dataFinal.Month && x.AnoReferencia <= dataFinal.Year)).ToList();

            if (!indices.Any())
            {
                int monthsApart = 12 * (dataInicio.Year - dataFinal.Year) + dataInicio.Month - dataFinal.Month;
                var qtdMes = Math.Abs(monthsApart);

                qtdMes = qtdMes != 0 ? qtdMes : 1;

                var ultimoInpc = repository.ObterUltimo(x => x.SituacaoValorID == ESituacaoINPC.ATIVO);

                for (int i = 0; i < qtdMes; i++)
                {
                    indices.Add(ultimoInpc);
                }
            }

            decimal? fatorMultiplicacao = null;

            if (indices != null && indices.Count > 0)
            {
                foreach (var item in indices)
                {
                    if (item.Porcentagem != 0)
                    {
                        var f = 1 + (item.Porcentagem / 100);

                        if (item.Porcentagem > 0)
                            fatorMultiplicacao = fatorMultiplicacao == null ? f : f*fatorMultiplicacao;
                        else
                            fatorMultiplicacao = fatorMultiplicacao == null ? f : fatorMultiplicacao/f;
                    }
                }
            }

            if (fatorMultiplicacao == 0)
                fatorMultiplicacao = 1;

            return fatorMultiplicacao ?? 1;
        }

        public decimal CalcularINPC(DateTime dataInicial, DateTime dataFinal, decimal valor)
        {
            if (dataInicial == null || dataInicial == new DateTime())
            {
                EhValido = false;
                AdicionarMensagem("Informe a Data Inicial!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return 0;
            }

            if (dataFinal == null || dataFinal == new DateTime())
            {
                EhValido = false;
                AdicionarMensagem("Informe a Data Final!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return 0;
            }

            // todo: denny - adicionar validacao de quantidade de indices ... para ver se ta faltando algum no periodo.

            var fatorMultiplicacao = ObterFatorMultiplicacao(dataInicial, dataFinal);
            return decimal.Round(valor * fatorMultiplicacao - valor,2);
        }

        public void Salvar()
        {
            if (Entidade.INPCID == 0)
                Inserir();
            else
                Editar();
        }

        private void Inserir()
        {
            Entidade.SituacaoValorID = ESituacaoINPC.ATIVO;
            if (!EstadoValido()) return;

            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.DataCadastro = DateTime.Now;

            if (repository.Inserir(Entidade))
            {
                AdicionarMensagem("INPC cadastrado com sucesso!", ETipoMensagem.SUCESSO);
            }
            else
            {
                AdicionarMensagem("Não foi possível cadastrar o INPC!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        private void Editar()
        {
            if (Entidade == null || Entidade.INPCID == 0)
            {
                AdicionarMensagem("Informe o INPC!", ETipoMensagem.ERRO);
                EhValido = false;
                return;
            }

            var i = Obter(Entidade.INPCID);

            if (i == null)
            {
                AdicionarMensagem("INPC não encontrado!", ETipoMensagem.ERRO);
                EhValido = false;
                return;
            }

            if (i.SituacaoValorID != ESituacaoINPC.ATIVO)
            {
                AdicionarMensagem("Esse INPC não pode ser alterado, pois não está ativo!", ETipoMensagem.ERRO);
                EhValido = false;
                return;
            }

            // só pode editar o mes anterior
            if (new DateTime(i.AnoReferencia, i.MesReferencia, 1) != new DateTime(DateTime.Now.AddMonths(-1).Year, DateTime.Now.AddMonths(-1).Month, 1))
            {
                AdicionarMensagem("Só é permitido alterar o índice do mês anterior!", ETipoMensagem.ERRO);
                EhValido = false;
                return;
            }
                                    
            i.Porcentagem = Entidade.Porcentagem;
            i.DataAtualizacao = DateTime.Now;
            i.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;

            Entidade = i;
            if (!EstadoValido()) return;

            if (repository.Atualizar(i))
            {
                AdicionarMensagem("INPC Atualizado com sucesso!", ETipoMensagem.SUCESSO);
            }
            else
            {
                AdicionarMensagem("Não foi possível atualizar o INPC!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public INPC Obter(int id)
        {
            return repository.Obter(x => x.INPCID == id);
        }

        public IQueryable<int> ObterAnosCadastrados()
        {
            return repository.ObterTodos().Select(x => x.AnoReferencia).Distinct();
        }

        public void Cancelar(int id)
        {
            var i = Obter(id);

            if (i == null)
            {
                AdicionarMensagem("INPC não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (i.SituacaoValorID == ESituacaoINPC.CANCELADO)
            {
                AdicionarMensagem("INPC já está cancelado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            i.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            i.DataAtualizacao = DateTime.Now;
            i.SituacaoValorID = ESituacaoINPC.CANCELADO;

            if (repository.Atualizar(i))
                AdicionarMensagem("INPC cancelado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cancelar o INPC!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }
    }
}
