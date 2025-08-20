namespace Business.Logic.Cadastro
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;

    public class ProtocoloBusiness : BaseBusiness<Protocolo>
    {
        private readonly IProtocoloRepository _repository;

        public ProtocoloBusiness()
        {
            _repository = new ProtocoloRepository();
        }

        public void GerarProtocolo(ETipoProtocolo tipo)
        {
            GerarProtocolo(null, tipo);
        }

        public void GerarProtocolo(ETipoProtocolo tipo, long protocoloPaiID)
        {
            GerarProtocolo(protocoloPaiID, tipo);
        }

        private void GerarProtocolo(long? protocoloPaiID, ETipoProtocolo tipo)
        {
            Entidade = protocoloPaiID.HasValue ? new Protocolo(tipo, protocoloPaiID.Value) : new Protocolo(tipo);
            if (!EstadoValido()) return;

            EhValido = _repository.Inserir(Entidade);
            if (!EhValido) AdicionarMensagem("Não foi possível gerar o número de protocolo.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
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
            if (Entidade.EstadoValido()) return EhValido;

            AdicionarMensagens(Entidade.ObterMensagens());
            EhValido = false;
            return EhValido;
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        public Protocolo ObterPorNumero(string numeroProtocolo)
        {
            numeroProtocolo = numeroProtocolo.RemoveMascara();
            return _repository.Obter(x => x.NumeroProtocolo == numeroProtocolo);
        }
    }
}