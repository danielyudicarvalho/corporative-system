namespace Domain.Logic.Services.Processo.Administrativo
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Processo.Administrativo;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Processo.Administrativo;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System.Transactions;
    public class NovoProcessoAdministrativoService : BaseService<ProcessoAdministrativo>, INovoProcessoAdministrativoService
    {
        private new readonly IProcessoAdministrativoRepository _repository;
        private readonly IProtocoloService _protocoloService;
        private readonly IAreaRepository _areaRepository;

        public NovoProcessoAdministrativoService(IProcessoAdministrativoRepository repository, IProtocoloService protocoloService, IAreaRepository areaRepository) : base(repository)
        {
            _repository = repository;
            _protocoloService = protocoloService;
            _areaRepository = areaRepository;
        }

        public ProcessoAdministrativo Novo(ProcessoAdministrativo processoAdministrativo, UsuarioLogado usuarioLogado)
        {
            return Novo(usuarioLogado, processoAdministrativo, null);
        }

        public ProcessoAdministrativo Novo(ProcessoAdministrativo processoAdministrativo, Protocolo protocolo, UsuarioLogado usuarioLogado)
        {
            return Novo(usuarioLogado, processoAdministrativo, protocolo);
        }

        private ProcessoAdministrativo Novo(UsuarioLogado usuarioLogado, ProcessoAdministrativo processoAdministrativo, Protocolo protocolo)
        {

            if (!usuarioLogado.PertenceAhArea(processoAdministrativo.AreaOrigemID))
            {
                processoAdministrativo.AdicionarQuebraDeRegra($"O usuário {usuarioLogado.Nome} não pertence a área de origem informada para o novo processo!");
                return processoAdministrativo;
            }

            processoAdministrativo.EstadoValidoNovo(_repository.ExisteProcessoPorNumeroDeProtocolo(processoAdministrativo.NumeroProtocolo, processoAdministrativo.ProcessoAdministrativoID));
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            var areaInteressada = _areaRepository.ObterPorID(processoAdministrativo.AreaInteressadaID);
            processoAdministrativo.Novo(areaInteressada, usuarioLogado.UsuarioID);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            using (var ts = new TransactionScope())
            {
                //Somente gerar protocolo quando o processo for digital
                if (processoAdministrativo.NaturezaProcessoAdministrativo == ENaturezaProcessoAdministrativo.Digital)
                {
                    if (protocolo == null)
                    {
                        protocolo = _protocoloService.GerarProtocolo(ETipoProtocolo.Processo_Administrativo);
                        if (!protocolo.EhValido)
                        {
                            processoAdministrativo.EhValido = false;
                            processoAdministrativo.AdicionarMensagens(protocolo.ObterMensagens());
                            return processoAdministrativo;
                        }
                    }

                    processoAdministrativo.ProtocoloID = protocolo.ProtocoloID;
                    processoAdministrativo.NumeroProtocolo = protocolo.NumeroProtocolo;
                }

                processoAdministrativo.AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(EAcaoProcessoAdministrativo.Novo, usuarioLogado.UsuarioID);
                if (!processoAdministrativo.EhValido) return processoAdministrativo;

                processoAdministrativo.EhValido = _repository.Inserir(processoAdministrativo);

                if (processoAdministrativo.EhValido) ts.Complete();
            }

            if (processoAdministrativo.EhValido)
                processoAdministrativo.AdicionarMensagem("Processo gerado com sucesso!", ETipoMensagem.SUCESSO);
            else
                processoAdministrativo.AdicionarMensagem("Não foi possível gerar o processo!", ETipoMensagem.ERRO);

            return processoAdministrativo;
        }
    }
}