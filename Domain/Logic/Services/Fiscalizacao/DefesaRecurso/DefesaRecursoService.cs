namespace Domain.Logic.Services.Fiscalizacao.DefesaRecurso
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Fiscalizacao;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Fiscalizacao.DefesaRecurso;
    using Entities.Processo.AutoInfracao;
    using Interfaces.Repository.Modules.Art;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Repository.Modules.Fiscalizacao.DefesaRecurso;
    using Interfaces.Repository.Modules.SistemaLegado.Art;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Interfaces.Service.Modules.Fiscalizacao.DefesaRecurso;
    using System.Linq;
    using static System.DateTime;
    public class DefesaRecursoService : BaseService<DefesaRecurso>, IDefesaRecursoService
    {
        private new readonly IDefesaRecursoRepository _repository;
        private readonly IProfissionalSistemaRepository _profissionalSistemaRepository;
        private readonly IArtRepository _artRepository;
        private readonly IArtSistemaLegadoRepository _artSistemaLegadoRepository;
        private readonly IProtocoloService _protocoloService;
        private readonly IAnexoService _anexoService;

        public DefesaRecursoService(IDefesaRecursoRepository repository, IProfissionalSistemaRepository profissionalSistemaRepository,
            IArtRepository artRepository, IArtSistemaLegadoRepository artSistemaLegadoRepository, IProtocoloService protocoloService,
            IAnexoService anexoService) : base(repository)
        {
            _repository = repository;
            _profissionalSistemaRepository = profissionalSistemaRepository;
            _artRepository = artRepository;
            _artSistemaLegadoRepository = artSistemaLegadoRepository;
            _protocoloService = protocoloService;
            _anexoService = anexoService;
        }

        public bool PodeApresentarDefesa(Protocolo protocolo, string numero)
        {
            protocolo.PodeApresentarDefesaRecurso();
            return protocolo.EhValido;
        }

        public DefesaRecurso ApresentarDefesaRecurso(DefesaRecurso defesaRecurso, Protocolo protocolo, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            usuarioLogado = usuarioLogado ?? new UsuarioLogado { Nome = "CREA-MS", UsuarioID = BaseEntity.UsuarioSistemaID };

            protocolo.PodeApresentarDefesaRecurso();
            if (!protocolo.EhValido)
            {
                defesaRecurso.EhValido = protocolo.EhValido;
                defesaRecurso.AdicionarMensagens(protocolo.ObterMensagens());
                return defesaRecurso;
            }

            defesaRecurso.NomeAutuadoNotificado = protocolo.ObterNomePessoaNotificadaAutuadaDefesaRecurso();
            defesaRecurso.CpfCnpjAutuadoNotificado = protocolo.ObterCpfCnpjPessoaNotificadaAutuadaDefesaRecurso();
            return ApresentarDefesaRecurso(defesaRecurso, nomeDoBancoArquivoAtivo, usuarioLogado, protocolo.ProtocoloID);
        }

        public DefesaRecurso ApresentarRecursoProcessoAI(ProcessoAutoInfracao processoAutoInfracao, DefesaRecurso defesaRecurso, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            defesaRecurso.NomeAutuadoNotificado = processoAutoInfracao.ObterAutuado().Nome;
            defesaRecurso.CpfCnpjAutuadoNotificado = processoAutoInfracao.ObterAutuado().CpfCnpj;
            return ApresentarDefesaRecurso(defesaRecurso, nomeDoBancoArquivoAtivo, usuarioLogado, processoAutoInfracao.ProcessoAdministrativo.ProtocoloID);
        }

        public bool ExisteRelatorio(Relatorio relatorio)
        {
            bool existe = _repository.ExisteRelatorio(relatorio.ID);

            if (!existe)
            {
                relatorio.EhValido = false;
                relatorio.AdicionarMensagem("Não foi possível localizar o relatório!", ETipoMensagem.INFORMATIVO);
            }

            return existe;
        }

        private void ValidarArtsApresentarDefesaRecurso(DefesaRecurso defesaRecurso)
        {
            if (defesaRecurso.TipoRegistroValorID == ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA && defesaRecurso.ProfissionalPessoaID.HasValue)
            {
                var profissional = _profissionalSistemaRepository.ObterPorID(defesaRecurso.ProfissionalPessoaID.Value);
                foreach (var artRrt in defesaRecurso.ArtsRrts)
                {
                    bool existeArt = _artRepository.ExistePorNumeroECpf(artRrt.Numero, profissional.CpfCnpj) || _artSistemaLegadoRepository.ExistePorNumeroECpf(artRrt.Numero, profissional.CpfCnpj);
                    if (!existeArt)
                    {
                        defesaRecurso.EhValido = false;
                        defesaRecurso.AdicionarMensagem($"A art nº {artRrt.Numero} não foi encontrada na base de dados do CREA-MS!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                        return;
                    }

                    var art = _artRepository.ObterPorNumeroECpf(artRrt.Numero, profissional.CpfCnpj);
                    if (art != null)
                    {
                        art.VerificaSePertenceAoProfissional(profissional.PessoaID);
                        if (!art.EhValido)
                        {
                            defesaRecurso.EhValido = art.EhValido;
                            defesaRecurso.AdicionarMensagens(art.ObterMensagens());
                        }

                        artRrt.ArtID = art.ArtID;
                        continue;
                    }

                    var artSistemaLegado = _artSistemaLegadoRepository.ObterPorNumeroECpf(artRrt.Numero, profissional.CpfCnpj);
                    if (artSistemaLegado != null)
                    {
                        artSistemaLegado.PertenceAoProfissional(profissional);
                        if (!artSistemaLegado.EhValido)
                        {
                            defesaRecurso.EhValido = artSistemaLegado.EhValido;
                            defesaRecurso.AdicionarMensagens(artSistemaLegado.ObterMensagens());
                        }
                    }
                }
            }
        }
        private Protocolo GerarProtocoloDefesaRecurso(ETipoProtocolo tipoProtocolo, UsuarioLogado usuarioLogado, long? protocoloPaiID)
        {
            var protocolo = protocoloPaiID.HasValue ? _protocoloService.GerarProtocolo(tipoProtocolo, protocoloPaiID.Value) : _protocoloService.GerarProtocolo(tipoProtocolo);
            return protocolo;
        }
        private void SalvarAnexos(DefesaRecurso defesaRecurso, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            foreach (var anexo in defesaRecurso.Anexos)
            {
                anexo.UsuarioLogado = usuarioLogado;
                anexo.NomeTabela = typeof(DefesaRecurso).FullName;
                anexo.ChavePrimariaTabela = defesaRecurso.DefesaRecursoID;
                _anexoService.Inserir(anexo, nomeBanco, usuarioLogado);

                if (anexo.EhValido) continue;

                defesaRecurso.AdicionarMensagens(anexo.ObterMensagens());
                defesaRecurso.EhValido = false;
            }
        }
        private DefesaRecurso ApresentarDefesaRecurso(DefesaRecurso defesaRecurso, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado, long? protocoloID)
        {
            var profissionalSistema = defesaRecurso.ProfissionalPessoaID.HasValue ? _profissionalSistemaRepository.ObterPorID(defesaRecurso.ProfissionalPessoaID.Value) : null;
            defesaRecurso.EstadoValidoApresentarDefesaRecurso(profissionalSistema, usuarioLogado);
            if (!defesaRecurso.EhValido) return defesaRecurso;

            ValidarArtsApresentarDefesaRecurso(defesaRecurso);
            if (!defesaRecurso.EhValido) return defesaRecurso;

            var novoProtocolo = GerarProtocoloDefesaRecurso(ETipoProtocolo.Defesa_Recurso, usuarioLogado, protocoloID);
            if (!novoProtocolo.EhValido)
            {
                defesaRecurso.EhValido = false;
                defesaRecurso.AdicionarMensagens(novoProtocolo.ObterMensagens());
                return defesaRecurso;
            }

            defesaRecurso.ProtocoloID = novoProtocolo.ProtocoloID;
            defesaRecurso.DataDefesa = Now;
            defesaRecurso.UsuarioCadastroID = usuarioLogado.UsuarioID;

            defesaRecurso.EhValido = _repository.Inserir(defesaRecurso);
            if (!defesaRecurso.EhValido) return defesaRecurso;

            if (defesaRecurso.Anexos.Any())
                SalvarAnexos(defesaRecurso, nomeDoBancoArquivoAtivo, usuarioLogado);

            return defesaRecurso;
        }
    }
}