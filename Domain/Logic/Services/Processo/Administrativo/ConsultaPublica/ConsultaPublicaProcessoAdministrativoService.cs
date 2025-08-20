namespace Domain.Logic.Services.Processo.Administrativo.ConsultaPublica
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Processo.Administrativo;
    using Entities.Processo.Administrativo;
    using Interfaces.Repository.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Processo.Administrativo.ConsultaPublica;
    using System.Linq;

    public class ConsultaPublicaProcessoAdministrativoService : BaseService<ProcessoAdministrativo>, IConsultaPublicaProcessoAdministrativoService
    {
        private new readonly IProcessoAdministrativoRepository _repository;

        public ConsultaPublicaProcessoAdministrativoService(IProcessoAdministrativoRepository repository) : base(repository)
        {
            _repository = repository;
        }

        public ProcessoAdministrativo ConsultaProcessoPublicoExterno(string numeroProtocolo)
        {
            return ConsultaProcessoPublicoExternoOuInterno(numeroProtocolo, ENivelAcessoProcessoAdministrativo.Público________Externo, null);
        }

        public ProcessoAdministrativo ConsultaProcessoPublicoInterno(string numeroProtocolo, string cpfCnpj)
        {
            return ConsultaProcessoPublicoExternoOuInterno(numeroProtocolo, ENivelAcessoProcessoAdministrativo.Público________Interno, cpfCnpj);
        }

        public ProcessoAdministrativo ObterPorNumeroProtocoloTipoPublicacao(string numeroProtocolo)
        {
            var processoAdministrativo = ObterPorNumeroProtocolo(numeroProtocolo);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativo.VerificaSeEstaComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Externo);
            return processoAdministrativo;
        }

        private ProcessoAdministrativo ConsultaProcessoPublicoExternoOuInterno(string numeroProtocolo, ENivelAcessoProcessoAdministrativo nivelAcessoProcessoAdministrativo, string cpfCnpj)
        {
            var processoAdministrativo = EstadoValidoConsulta(numeroProtocolo, nivelAcessoProcessoAdministrativo, cpfCnpj);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativo = ObterPorNumeroProtocolo(numeroProtocolo);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            if (processoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ANEXADO)
            {
                processoAdministrativo.EhValido = false;
                processoAdministrativo.AdicionarMensagem($"O processo {processoAdministrativo.NumeroProtocoloFormatado} foi anexado ao processo {processoAdministrativo.ProcessoAdministrativoAnexado.NumeroProtocoloFormatado}, utilize o novo protocolo na consulta!", ETipoMensagem.INFORMATIVO);
                return processoAdministrativo;
            }

            if (ENivelAcessoProcessoAdministrativo.Restrito == nivelAcessoProcessoAdministrativo)
            {
                processoAdministrativo.AdicionarQuebraDeRegra($"O processo {processoAdministrativo.NumeroProtocoloFormatado} está restrito!");
                return processoAdministrativo;
            }

            processoAdministrativo.VerificaSeEstaComNivelAcesso(nivelAcessoProcessoAdministrativo);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            if (nivelAcessoProcessoAdministrativo == ENivelAcessoProcessoAdministrativo.Público________Interno)
                processoAdministrativo.VerificaSePossuiInteressadoAtivoPorCpfCnpj(cpfCnpj);

            return processoAdministrativo;
        }
        private ProcessoAdministrativo EstadoValidoConsulta(string numeroProtocolo, ENivelAcessoProcessoAdministrativo nivelAcessoProcessoAdministrativo, string cpfCnpj)
        {
            var processoAdministrativo = new ProcessoAdministrativo();

            if (string.IsNullOrWhiteSpace(numeroProtocolo.RemoveMascara()))
                processoAdministrativo.AdicionarQuebraDeRegra("Informe o Número do Protocolo!");

            if (nivelAcessoProcessoAdministrativo != ENivelAcessoProcessoAdministrativo.Público________Interno) return processoAdministrativo;

            cpfCnpj = cpfCnpj.RemoveMascara();
            if (string.IsNullOrWhiteSpace(cpfCnpj))
                processoAdministrativo.AdicionarQuebraDeRegra("Informe o CPF/CNPJ!");

            return processoAdministrativo;
        }
        private ProcessoAdministrativo ObterPorNumeroProtocolo(string numeroProtocolo)
        {
            var processoAdministrativo = _repository.ObterProcessoPorNumeroDeProtocolo(numeroProtocolo);
            if (processoAdministrativo != null && !processoAdministrativo.DividasAtiva.Any() && !processoAdministrativo.Diarias.Any()) return processoAdministrativo;

            processoAdministrativo = new ProcessoAdministrativo();
            processoAdministrativo.AdicionarQuebraDeRegra($"Não foi encontrado nenhum processo com o número de protocolo {numeroProtocolo}!");
            return processoAdministrativo;
        }
    }
}