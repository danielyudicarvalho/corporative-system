namespace Domain.Logic.Services.Cadastro
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using Entities.Cadastro;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Service.Modules.Cadastro;

    public class ProtocoloService : BaseService<Protocolo>, IProtocoloService
    {
        private new readonly IProtocoloRepository _repository;

        public ProtocoloService(IProtocoloRepository repository) : base(repository)
        {
            _repository = repository;
        }

        public Protocolo GerarProtocolo(ETipoProtocolo tipo)
        {
            return GerarProtocolo(null, tipo);
        }

        public Protocolo GerarProtocolo(ETipoProtocolo tipo, long protocoloPaiID)
        {
            return GerarProtocolo(protocoloPaiID, tipo);
        }

        public Protocolo ObterPorNumeroParaApresentarDefesaRecurso(string numeroProtocolo, string cpfCnpj)
        {
            var protocolo = _repository.ObterPorNumero(numeroProtocolo);
            if (protocolo != null)
            {
                protocolo.PertenceAPessoaComOCpfCnpj(cpfCnpj);
                return protocolo;

            }

            protocolo = new Protocolo();
            protocolo.AdicionarQuebraDeRegra($"Protocolo com o número {numeroProtocolo.FormatarProtocolo()} não foi encontrado!");
            return protocolo;
        }

        public Protocolo ObterPorNumeroParaApresentarDefesaRecurso(string numeroProtocolo, string cpfCnpj, string captchaSessao, string valorCaptcha)
        {
            var protocolo = new Protocolo { ValorCaptcha = valorCaptcha, ValorCaptchaSessao = captchaSessao };
            protocolo.ValidarCaptcha();

            return !protocolo.EhValido ? protocolo : ObterPorNumeroParaApresentarDefesaRecurso(numeroProtocolo, cpfCnpj);
        }

        private Protocolo GerarProtocolo(long? protocoloPaiID, ETipoProtocolo tipo)
        {
            var protocolo = protocoloPaiID.HasValue ? new Protocolo(tipo, protocoloPaiID.Value) : new Protocolo(tipo);
            protocolo.EstadoValido();
            if (!protocolo.EhValido) return protocolo;

            if (_repository.Inserir(protocolo)) return protocolo;

            protocolo.AdicionarQuebraDeRegra("Não foi possível gerar o número de protocolo!");
            return protocolo;
        }
    }
}