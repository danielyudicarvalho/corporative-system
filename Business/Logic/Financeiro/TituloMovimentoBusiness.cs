namespace Business.Logic.Financeiro
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Financeiro;
    using Repository.Logic.Modules.Financeiro;
    using Repository.Logic.Modules.IFinanceiro;
    using System;
    using System.Linq;
    using System.Transactions;

    public class TituloMovimentoBusiness : BaseBusiness<TituloMovimento>
    {
        private readonly ITituloMovimentoRepository repository;

        private TituloBusiness _tituloBusiness;
        private TituloBusiness tituloBusiness => _tituloBusiness ?? (_tituloBusiness = new TituloBusiness());

        private PlanoContasContabilBusiness _planoContasContabilBusiness;
        private PlanoContasContabilBusiness planoContasContabilBusiness => _planoContasContabilBusiness ?? (_planoContasContabilBusiness = new PlanoContasContabilBusiness());

        public TituloMovimentoBusiness()
        {
            repository = new TituloMovimentoRepository();
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="valor"></param>
        /// <param name="dataCredito"></param>
        /// <param name="situacaoTituloMovimento"></param>
        /// <param name="tipoMovimentoTitulo"></param>
        /// <param name="formaPagamento"></param>
        /// <param name="now"></param>
        /// <param name="usuarioCadastroID"></param>
        /// <param name="tipoBaixaTitulo"></param>
        /// <param name="descricao"></param>
        /// <param name="debitoPlanoContasContabilID"></param>
        /// <param name="creditoPlanoContasContabilID"></param>
        /// <param name="guiaID"></param>
        /// <param name="dataPagamento"></param>
        /// <param name="tarifa"></param>
        /// <param name="tituloMovimentoIDPai"></param>
        /// <returns></returns>
        public TituloMovimento MontarTituloMovimento(decimal valor, DateTime dataCredito, ESituacaoTituloMovimento situacaoTituloMovimento,
            ETipoMovimentoTitulo tipoMovimentoTitulo, EFormaPagamento formaPagamento, DateTime now, int usuarioCadastroID, ETipoBaixaTitulo? tipoBaixaTitulo = null, string descricao = null,
            int? debitoPlanoContasContabilID = null, int? creditoPlanoContasContabilID = null, int? guiaID = null, DateTime? dataPagamento = null, decimal?
            tarifa = null, int? tituloMovimentoIDPai = null, decimal? valorParticionadoCrea = null)
        {
            return new TituloMovimento
            {
                TipoMovimentoTituloValorID = tipoMovimentoTitulo,
                TipoBaixaValorID = tipoBaixaTitulo,
                Tarifa = tarifa,
                Valor = valor,
                ValorParticionadoCrea = valorParticionadoCrea,
                DataCredito = dataCredito,
                DataPagamento = dataPagamento,
                Descricao = descricao,
                DebitoPlanoContasContabilID = debitoPlanoContasContabilID,
                CreditoPlanoContasContabilID = creditoPlanoContasContabilID,
                GuiaID = guiaID,
                SituacaoValorID = situacaoTituloMovimento,
                FormaPagamentoValorID = formaPagamento,
                TituloMovimentoIDPai = tituloMovimentoIDPai,
                DataCadastro = now,
                UsuarioCadastroID = usuarioCadastroID
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tituloMovimento"></param>
        /// <param name="now"></param>
        /// <param name="usuarioID"></param>
        /// <returns></returns>
        public TituloMovimento MontarTituloMovimentoEstorno(TituloMovimento tituloMovimento, DateTime now, int usuarioID)
        {
            var tarifa = tituloMovimento.Tarifa.HasValue ? tituloMovimento.Tarifa * -1 : null;
            var valorParticionadoCrea = tituloMovimento.ValorParticionadoCrea.HasValue ? tituloMovimento.ValorParticionadoCrea * -1 : null;

            var tituloMovimentoEstorno = MontarTituloMovimento(tituloMovimento.Valor * -1, now, tituloMovimento.SituacaoValorID,
                tituloMovimento.TipoMovimentoTituloValorID == ETipoMovimentoTitulo.Crédito ? ETipoMovimentoTitulo.Débito : ETipoMovimentoTitulo.Crédito,
                tituloMovimento.FormaPagamentoValorID, now, usuarioID, tituloMovimento.TipoBaixaValorID, $"{tituloMovimento.SituacaoValorID.Descricao()} (Cancelamento)",
                tituloMovimento.CreditoPlanoContasContabilID, tituloMovimento.DebitoPlanoContasContabilID, tituloMovimento.GuiaID, tituloMovimento.DataPagamento,
                tarifa, tituloMovimento.TituloMovimentoID, valorParticionadoCrea);

            tituloMovimentoEstorno.TituloID = tituloMovimento.TituloID;
            return tituloMovimentoEstorno;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tituloMovimento"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        public TituloMovimento MontarEstornoDoTituloMovimento(TituloMovimento tituloMovimento, DateTime now, int usuarioID)
        {
            var tituloMovimentoEstorno = MontarTituloMovimentoEstorno(tituloMovimento, now, usuarioID);

            tituloMovimentoEstorno.Guia = tituloMovimento.Guia;
            tituloMovimentoEstorno.Titulo = tituloMovimento.Titulo;

            tituloMovimento.Titulo.Saldo += tituloMovimento.Valor;
            return tituloMovimentoEstorno;
        }

        public TituloMovimento Obter(int id)
        {
            return repository.Obter(x => x.TituloMovimentoID == id);
        }

        public bool ExisteMovimentoComTituloMovimentoOriginal(int tituloMovimentoID)
        {
            return repository.Existe(tm => tm.TituloMovimentoIDPai == tituloMovimentoID);
        }

        public void Cancelar(int id)
        {
            Entidade = Obter(id);
            if (Entidade == null)
            {
                AdicionarMensagem("Baixa de Título não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (Entidade.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
            {
                AdicionarMensagem("Não é permitido cancelar título baixado automaticamente!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (ExisteMovimentoComTituloMovimentoOriginal(Entidade.TituloMovimentoID))
            {
                AdicionarMensagem("Já foi realizado o cancelamento desta baixa de título!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            using (var transacao = new TransactionScope())
            {
                var now = DateTime.Now;
                var tituloMovimentoEstorno = MontarEstornoDoTituloMovimento(Entidade, now, UsuarioLogado.UsuarioID);
                Entidade.Titulo.Movimentos.Add(tituloMovimentoEstorno);
                EhValido = repository.Atualizar(Entidade);

                if (EhValido)
                {
                    if (tituloMovimentoEstorno.Guia?.Boleto != null && tituloMovimentoEstorno.Guia.Boleto.Valor == tituloMovimentoEstorno.Guia.Boleto.Guias.Sum(g => g.SaldoGuia))
                        tituloMovimentoEstorno.Guia.Boleto.SituacaoValorID = ESituacaoBoleto.PENDENTE;

                    if (Entidade.CreditoPlanoContasContabilID.HasValue && Entidade.ContaContabilCredito == null)
                    {
                        planoContasContabilBusiness.Obter(Entidade.CreditoPlanoContasContabilID.Value);
                        Entidade.ContaContabilCredito = planoContasContabilBusiness.Entidade;
                    }

                    if (Entidade.DebitoPlanoContasContabilID.HasValue && Entidade.ContaContabilDebito == null)
                    {
                        planoContasContabilBusiness.Obter(Entidade.DebitoPlanoContasContabilID.Value);
                        Entidade.ContaContabilDebito = planoContasContabilBusiness.Entidade;
                    }

                    tituloBusiness.UsuarioLogado = UsuarioLogado;
                    tituloBusiness.Entidade = Entidade.Titulo;
                    tituloBusiness.AtualizarSituacao(true);
                    EhValido = tituloBusiness.EhValido;

                    if (!tituloBusiness.EhValido) AdicionarMensagens(tituloBusiness.ObterMensagens());

                    if (EhValido)
                    {
                        AdicionarMensagem("Baixa de Título cancelada com sucesso!", ETipoMensagem.SUCESSO);
                        transacao.Complete();
                    }
                }
            }

            if (!EhValido)
                AdicionarMensagem("Não foi possível cancelar a Baixa do Título!", ETipoMensagem.ERRO);
        }
    }
}