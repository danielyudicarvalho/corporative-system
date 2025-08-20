namespace Business.Logic.Financeiro
{
    using Architecture;
    using Cadastro;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Financeiro.Poco;
    using LinqKit;
    using Repository.Logic.Modules.Financeiro;
    using Repository.Logic.Modules.IFinanceiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Transactions;
    using static System.DateTime;

    public class RemessaBusiness : BaseBusiness<Remessa>
    {
        private readonly IRemessaRepository _repository;
        private Expression<Func<Remessa, bool>> _predicado;

        public IQueryable<Remessa> Remessas { get; set; }

        public RemessaBusiness()
        {
            _repository = new RemessaRepository();
        }

        public IQueryable<Remessa> Obter(List<int> ids)
        {
            return _repository.ObterSomente(_ => ids.Contains(_.RemessaID));
        }

        public void GerarRemessa(GrupoParticionamento grupoParticionamento, RemessaQuantidade remessaQuantidade)
        {
            var boletoBusiness = new BoletoBusiness();

            var convenio = grupoParticionamento.Convenios.FirstOrDefault(x => x.SituacaoValorID == ESituacaoContaBancaria.ATIVA);

            if (convenio == null) return;

            var boletos = boletoBusiness.ObterBoletosSemRemessa(convenio.Codigo, remessaQuantidade);

            if (!boletos.Any())
            {
                EhValido = false;
                return;
            }

            GeraEntidadeRemssa(grupoParticionamento.GrupoParticionamentoID);
            if (!EstadoValido()) return;

            foreach (var b in boletos) Entidade.Boletos.Add(b);

            Entidade.QuantidadeBoleto = Entidade.Boletos.Count;
        }

        public List<RemessaQuantidade> CalculaRemessa(RemessaQuantidade remessaQuantidade)
        {
            var lista = new List<RemessaQuantidade>();
            var boletoBusiness = new BoletoBusiness();
            var grupos = new GrupoParticionamentoBusiness().ObterTodos().ToList();

            foreach (var grupo in grupos)
            {
                var convenio = grupo.Convenios.FirstOrDefault(x => x.SituacaoValorID == ESituacaoContaBancaria.ATIVA);

                if(convenio == null) continue;

                var r = new RemessaQuantidade();
                var boletos = boletoBusiness.ObterBoletosSemRemessa(convenio.Codigo, remessaQuantidade);
                r.Quantidade = boletos.Count();
                r.Valor = boletos.Any() ? boletos.Sum(x => x.Valor) : 0;
                r.GrupoParticionamento = grupo.Nome;
                r.CodigoCedente = convenio.Codigo;

                lista.Add(r);
            }

            return lista;
        }

        public void Inserir(string nomeBanco)
        {
            var anexoBusiness = new AnexoBusiness();

            using (var transacao = new TransactionScope())
            {
                EhValido = _repository.Inserir(Entidade);
                if (EhValido)
                {
                    anexoBusiness.UsuarioLogado = UsuarioLogado;
                    Entidade.Anexo.NomeTabela = typeof(Remessa).FullName;
                    Entidade.Anexo.ChavePrimariaTabela = Entidade.RemessaID;
                    anexoBusiness.Entidade = Entidade.Anexo;
                    anexoBusiness.Inserir(nomeBanco);
                    if (!anexoBusiness.EhValido)
                    {
                        AdicionarMensagens(anexoBusiness.ObterMensagens());
                        EhValido = false;
                    }
                }

                if (EhValido)
                {
                    AdicionarMensagem("Remessa salva com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                {
                    AdicionarMensagem("Não foi possível salvar a remessa!", ETipoMensagem.ERRO);
                    EhValido = false;
                    transacao.Dispose();
                }
            }
        }

        private void GeraEntidadeRemssa(int grupoParticionamentoID)
        {
            var numero = _repository.ObterProximoNumero(grupoParticionamentoID);
            var data = DateTime.Now;
            var str = $@"{"E"}{data:dd}{numero.ToString().PadLeft(5, '0')}";

            Entidade = new Remessa
            {
                NumeroRemessa = str,
                DataCadastro = DateTime.Now,
                UsuarioCadastroID = UsuarioLogado.UsuarioID,
                Numero = numero,
                GrupoParticionamentoID = grupoParticionamentoID
            };
        }

        public override void ConsultarPaginacao()
        {
            LimitePorPagina = (int)ELimite.MAXIMO_POR_PAGINA;
            PrepararParametrosDaConsulta();
            QtdtItens = ContarPaginacao();
            QtdPaginas = (QtdtItens > LimitePorPagina ? (QtdtItens / LimitePorPagina) : 0);

            if ((QtdtItens % LimitePorPagina) > 0)
                QtdPaginas++;

            if (QtdtItens > 0)
            {
                int inicioPesquisa = (PaginaAtual > 0) ? (PaginaAtual - 1) * LimitePorPagina : 0;
                Remessas = _repository.ObterUtlilizandoPredicadoPaginandoDecrescente(_predicado, r => r.RemessaID, inicioPesquisa, LimitePorPagina);
            }
        }

        protected override int ContarPaginacao()
        {
            return _repository.ContarUtilizandoPredicado(_predicado);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            _predicado = PredicateBuilder.New<Remessa>();
            _predicado = c => true;

            if (Entidade.BoletosParaImpressaoCaixa)
                _predicado = _predicado.And(e => e.Boletos.Any(b => b.NossoNumero.StartsWith("11")));

            if (!string.IsNullOrEmpty(Entidade.NumeroRemessa))
                _predicado = _predicado.And(e => e.NumeroRemessa == Entidade.NumeroRemessa);

            if (Entidade.DataCadastro != MinValue)
                _predicado = _predicado.And(e => e.DataCadastro >= Entidade.DataCadastro);

            if (Entidade.DataFim != null)
            {
                var df = Entidade.DataFim.Value.AddDays(1);
                _predicado = _predicado.And(e => e.DataCadastro < df);
            }
        }

        protected override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Entidade.NumeroRemessa))
            {
                AdicionarMensagem("Informe o número da remessa", ETipoMensagem.ERRO);
                EhValido = false;
            }
            return EhValido;
        }
    }
}