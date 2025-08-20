namespace Business.Logic.Financeiro
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Financeiro;
    using Repository.Logic.Modules.Financeiro;
    using Repository.Logic.Modules.IFinanceiro;
    using System;
    using System.Linq;

    public class CaixaBusiness : BaseBusiness<Caixa>
    {
        private readonly ICaixaRepository repository;

        public CaixaBusiness()
        {
            repository = new CaixaRepository();
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }
        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public Caixa ObterCaixaBoleto()
        {
            var caixas = repository.ObterSomente(x => x.GeraBoleto && x.SituacaoValorID == ESituacao.ATIVO);

            if (caixas == null)
            {
                AdicionarMensagem("Erro ao obter o caixa para gerar boleto!", ETipoMensagem.ERRO);
                EhValido = false;
                return null;
            }

            if (!caixas.Any())
            {
                AdicionarMensagem("Não existe caixa cadastrado para gerar boleto!", ETipoMensagem.ERRO);
                EhValido = false;
                return null;
            }

            if (caixas.Count() > 1)
            {
                AdicionarMensagem("Há um problema com a configuração do caixa para gerar boleto! Existe mais de um configurado!", ETipoMensagem.ERRO);
                EhValido = false;
                return null;
            }

            var caixa = caixas.First();
            
            caixa.ValidarCaixaBoleto();
            if(!caixa.EhValido)
                AdicionarQuebrasDeRegra(caixa.ObterMensagens());

            return caixa;
        }
    }
}
