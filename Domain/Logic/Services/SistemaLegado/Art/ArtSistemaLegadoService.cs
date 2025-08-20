namespace Domain.Logic.Services.SistemaLegado.Art
{
    using Architecture;
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Galera;
    using Interfaces.Repository.Modules.Art;
    using Interfaces.Repository.Modules.SistemaLegado.Art;
    using Interfaces.Repository.Modules.SistemaLegado.Cadastro;
    using Interfaces.Service.Modules.SistemaLegado.Art;
    using Newtonsoft.Json;
    using System.Linq;
    using System.Transactions;

    public class ArtSistemaLegadoService : BaseService<ArtSistemaLegado>, IArtSistemaLegadoService
    {
        private new readonly IArtSistemaLegadoRepository _repository;
        private readonly IProfissionalSistemaLegadoRepository _profissionalSistemaRepository;
        private readonly IEmpresaSistemaLegadoRepository _empresaSistemaRepository;
        private readonly ITituloProfissionalSistemaLegadoRepository _tituloProfissionalSistemaRepository;
        private readonly IArtCidadeSistemaLegadoRepository _municipioRepository;
        private readonly IArtSistemaLegadoLogRepository _artSistemaLegadoLogRepository;

        public ArtSistemaLegadoService(IArtSistemaLegadoRepository repository, IProfissionalSistemaLegadoRepository profissionalSistemaRepository, IEmpresaSistemaLegadoRepository empresaSistemaRepository,
            ITituloProfissionalSistemaLegadoRepository tituloProfissionalSistemaRepository, IArtCidadeSistemaLegadoRepository municipioRepository, IArtSistemaLegadoLogRepository artSistemaLegadoLogRepository) : base(repository)
        {
            _repository = repository;
            _profissionalSistemaRepository = profissionalSistemaRepository;
            _empresaSistemaRepository = empresaSistemaRepository;
            _tituloProfissionalSistemaRepository = tituloProfissionalSistemaRepository;
            _municipioRepository = municipioRepository;
            _artSistemaLegadoLogRepository = artSistemaLegadoLogRepository;
        }

        public ArtSistemaLegado ObterPorNumeroECpfProfissional(string numero, string cpf)
        {
            cpf = cpf.RemoveMascara();
            return _repository.Obter(x => x.NumeroArt == numero && x.Profissional.CPF == cpf);
        }

        public ArtSistemaLegado ObterPorNumero(string numero)
        {
            return _repository.Obter(x => x.NumeroArt == numero);
        }

        public ArtSistemaLegado ObterPorID(long artID)
        {
            var art = _repository.ObterPorID(artID);
            if (art != null) return art;

            art = new ArtSistemaLegado();
            art.AdicionarQuebraDeRegra("Não foi possível obter a ART!");
            return art;
        }

        public ArtSistemaLegado ObterParaVisualizarPorProfissionalEmpresa(long artID, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(artID);
            if (!art.EhValido) return art;

            art.VerificaSePodeSerVisualizadaPeloProfissionalOuEmpresa(usuarioLogado);
            return art;
        }

        public ArtSistemaLegado ObterParaEditar(long artID)
        {
            return ObterPorID(artID);
        }

        public ArtSistemaLegado Inserir(ArtSistemaLegado artTela, UsuarioLogado usuarioLogado)
        {
            if (!usuarioLogado.EhFuncionarioDoCrea)
            {
                artTela.AdicionarQuebraDeRegra("A ART do sistema legado só pode ser inserida por um funcionário do CREA!");
                return artTela;
            }

            artTela = ConfigurarArtTelaParaInserirOuEditar(artTela);
            artTela.ConfigurarParaInserir(usuarioLogado);
            artTela.EstadoValido();
            if (!artTela.EhValido) return artTela;

            using (var transacao = new TransactionScope())
            {
                var atividades = artTela.Atividades.ToList();
                artTela.Atividades.Clear();

                artTela.EhValido = _repository.Inserir(artTela);

                atividades.ForEach(a => a.ArtID = artTela.ArtID);
                artTela.Atividades = atividades;

                artTela.EhValido = artTela.EhValido && _repository.Atualizar(artTela);

                var log = new ArtSistemaLegadoLog(artTela.ArtID, artTela.Profissional?.CPF.RemoveMascara(), artTela.NumeroArt, GerarJsonLog(artTela), usuarioLogado.UsuarioID);

                if (artTela.EhValido && (!log.EstadoValido() || !_artSistemaLegadoLogRepository.Inserir(log)))
                    artTela.EhValido = false;

                if (artTela.EhValido)
                {
                    artTela.Logs.Add(log);
                    artTela.AdicionarMensagemDeSucesso($"A ART {artTela.NumeroArt} foi inserida com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    artTela.AdicionarQuebraDeRegra($"Não foi possível inserir a ART {artTela.NumeroArt}!");
                    transacao.Dispose();
                }
            }

            return artTela;
        }

        public ArtSistemaLegado Alterar(ArtSistemaLegado artTela, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(artTela.ArtID);
            if (!art.EhValido) return art;

            var jsonOriginal = GerarJsonLog(art);

            art.Alterar(ConfigurarArtTelaParaInserirOuEditar(artTela), usuarioLogado);
            if (!art.EhValido) return art;

            using (var transacao = new TransactionScope())
            {
                art.EhValido = _repository.Atualizar(art);

                var jsonAtualizado = GerarJsonLog(art);
                var log = new ArtSistemaLegadoLog(art.ArtID, art.Profissional?.CPF.RemoveMascara(), art.NumeroArt, jsonOriginal, jsonAtualizado, usuarioLogado.UsuarioID);

                if (art.EhValido && (!log.EstadoValido() || !_artSistemaLegadoLogRepository.Inserir(log)))
                    art.EhValido = false;

                if (art.EhValido)
                {
                    art.Logs.Add(log);
                    art.AdicionarMensagemDeSucesso($"A ART {art.NumeroArt} foi atualizada com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    art.AdicionarQuebraDeRegra($"Não foi possível alterar a ART {art.NumeroArt}!");
                    transacao.Dispose();
                }
            }

            return art;
        }

        private string GerarJsonLog(ArtSistemaLegado art)
        {
            var titulo = art.Titulo;
            var profissional = art.Profissional;
            var empresaContratada = art.EmpresaContratada;
            var municipioContratante = art.MunicipioContratante;
            var municipioEnderecoObra = art.MunicipioEnderecoObra;
            var entidadeClasse = art.EntidadeClasse;

            art.Titulo = null;
            art.Profissional = null;
            art.EmpresaContratada = null;
            art.MunicipioContratante = null;
            art.MunicipioEnderecoObra = null;
            art.EntidadeClasse = null;
            art.Atividades.ToList().ForEach(atividade =>
            {
                atividade.Art = null;
            });

            var json = JsonConvert.SerializeObject(art);

            art.Titulo = titulo;
            art.Profissional = profissional;
            art.EmpresaContratada = empresaContratada;
            art.MunicipioContratante = municipioContratante;
            art.MunicipioEnderecoObra = municipioEnderecoObra;
            art.EntidadeClasse = entidadeClasse;
            art.Atividades.ToList().ForEach(atividade => atividade.Art = art);

            return json;
        }
        private ArtSistemaLegado ConfigurarArtTelaParaInserirOuEditar(ArtSistemaLegado artTela)
        {
            artTela.Profissional = artTela.ProfissionalID > 0 ? _profissionalSistemaRepository.ObterPorID(artTela.ProfissionalID) : null;
            artTela.EmpresaContratada = artTela.EmpresaID > 0 ? _empresaSistemaRepository.ObterPorID(artTela.EmpresaID) : null;
            artTela.Titulo = artTela.TituloProfissionalSistema > 0 ? _tituloProfissionalSistemaRepository.ObterPorID(artTela.TituloProfissionalSistema) : null;
            artTela.MunicipioContratante = artTela.CidadeContratante > 0 ? _municipioRepository.ObterPorID(artTela.CidadeContratante) : null;
            artTela.MunicipioEnderecoObra = artTela.CidadeEnderecoObra > 0 ? _municipioRepository.ObterPorID(artTela.CidadeEnderecoObra) : null;

            return artTela;
        }
    }
}