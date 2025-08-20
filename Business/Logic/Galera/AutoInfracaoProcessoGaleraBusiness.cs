namespace Business.Logic.Galera
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Galera;
    using Domain.Logic.Entities.Galera;
    using Repository.Logic.Modules.Galera;
    using Repository.Logic.Modules.IGalera;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class AutoInfracaoProcessoGaleraBusiness : BaseBusiness<AutoInfracaoProcessoGaleraPoco>
    {
        private IAutoInfracaoProcessoGaleraRepository _repository;
        private IProcessoJuridicoGaleraRepository _processoJuridicoGaleraRepository;

        private IAutoInfracaoProcessoGaleraRepository repository { get { return _repository ?? (_repository = new AutoInfracaoProcessoGaleraRepository()); } }
        private IProcessoJuridicoGaleraRepository processoJuridicoGaleraRepository { get { return _processoJuridicoGaleraRepository ?? (_processoJuridicoGaleraRepository = new ProcessoJuridicoGaleraRepository()); } }

        public AutoInfracaoProcessoGaleraBusiness()
        {
        }

        public AutoInfracaoProcessoGaleraPoco Obter(int nrnai)
        {
            return repository.Obter(x => x.NumeroAIProcesso == nrnai);
        }

        public IQueryable<AutoInfracaoProcessoGaleraPoco> ObterTodos()
        {
            return repository.ObterTodos();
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
        /// Verifica no banco galerainformática se existe Auto de Infração não regularizado para o CPF/CNPJ informado
        /// </summary>
        /// <param name="cpfcnpj"></param>
        /// <returns></returns>
        public bool ExisteAINaoRegularizado(string cpfcnpj)
        {
            //0 = 'Não Regularizado' e 1 = 'Regularizado'
            List<AutoInfracaoProcessoGaleraPoco> autosInfracao = repository.ObterSomente(n => n.CpfCnpj == cpfcnpj && n.Regularizado == "0").ToList();
            autosInfracao = autosInfracao.FindAll(n => (!n.Arquivada.HasValue || n.Arquivada == DateTime.MinValue)
                && (!n.DataCancelamento.HasValue || n.DataCancelamento == DateTime.MinValue) && (!n.EntregaCamara.HasValue || n.EntregaCamara == DateTime.MinValue)
                && (!n.EntregaPlenario.HasValue || n.EntregaPlenario == DateTime.MinValue) && (!n.EntregaConfea.HasValue || n.EntregaConfea == DateTime.MinValue)
                && (!n.EntregaJuridico.HasValue || n.EntregaJuridico == DateTime.MinValue));

            return autosInfracao.Any();
        }

        /// <summary>
        /// Verifica no banco galerainformática se existe Processoativo para o CPF/CNPJ informado
        /// </summary>
        /// <param name="cpfcnpj"></param>
        /// <returns></returns>
        public bool ExisteProcessoNaoRegularizado(string cpfcnpj)
        {
            //0 = 'Não Regularizado' e 1 = 'Regularizado'
            List<AutoInfracaoProcessoGaleraPoco> processos = repository.ObterSomente(p => p.CpfCnpj == cpfcnpj && p.Regularizado == "0"
            && ((p.EntregaCamara.HasValue && p.EntregaCamara != DateTime.MinValue) || (p.EntregaPlenario.HasValue && p.EntregaPlenario != DateTime.MinValue)
             || (p.EntregaConfea.HasValue && p.EntregaConfea != DateTime.MinValue) || (p.EntregaJuridico.HasValue && p.EntregaJuridico != DateTime.MinValue))).ToList();

            processos = processos.FindAll(p => p.Localizacao != null && ((!p.DataArquivamento.HasValue || p.DataArquivamento == DateTime.MinValue) && (ELocalizacaoAutoInfracaoProcesso)p.Localizacao != ELocalizacaoAutoInfracaoProcesso.ARQUIVO_MORTO));

            bool existeProcessoAtivo = processos.Any();
            if (!existeProcessoAtivo)
            {
                List<ProcessoJuridicoGaleraPoco> processosJuridicos = processoJuridicoGaleraRepository.ObterSomente(pj => pj.CpfCnpj == cpfcnpj
                && !new[] { ESituacaoProcessoJuridico.ARQUIVADO, ESituacaoProcessoJuridico.PRESCRITO, ESituacaoProcessoJuridico.PAGO, ESituacaoProcessoJuridico.CANCELADO }.Contains((ESituacaoProcessoJuridico)pj.SituacaoID)).ToList();

                existeProcessoAtivo = processosJuridicos.Any();
            }
            return existeProcessoAtivo;
        }
    }
}
