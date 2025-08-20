namespace Domain.Logic.Services.Diaria
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Diaria.DeslocamentoTerrestre;
    using Interfaces.Repository.Modules.Cadastro.Municipio;
    using Interfaces.Repository.Modules.Diaria;
    using Interfaces.Service.Modules.Diaria;
    using System.Transactions;

    public class DiariaDeslocamentoTerrestreService : BaseService<DiariaDeslocamentoTerrestre>, IDiariaDeslocamentoTerrestreService
    {
        private new readonly IDiariaDeslocamentoTerrestreRepository _repository;
        private readonly IMunicipioRepository _municipioRepository;

        public DiariaDeslocamentoTerrestreService(IDiariaDeslocamentoTerrestreRepository repository, IMunicipioRepository municipioRepository) : base(repository)
        {
            _repository = repository;
            _municipioRepository = municipioRepository;
        }

        public DiariaDeslocamentoTerrestre Inserir(DiariaDeslocamentoTerrestre deslocamentoTerrestre, bool cadastrarRetornoInvertendoMunicipio, UsuarioLogado usuarioLogado)
        {
            deslocamentoTerrestre.ConfigurarCamposInsercao(usuarioLogado.UsuarioID);
            deslocamentoTerrestre.EstadoValido();
            if (!deslocamentoTerrestre.EhValido) return deslocamentoTerrestre;

            deslocamentoTerrestre = VerificaSeExistaDeslocamentoTerrestreAtivo(deslocamentoTerrestre);
            if (!deslocamentoTerrestre.EhValido) return deslocamentoTerrestre;

            if (cadastrarRetornoInvertendoMunicipio)
                deslocamentoTerrestre = InserirComRetornoInvertendoMunicipio(deslocamentoTerrestre);
            else
                deslocamentoTerrestre.EhValido = _repository.Inserir(deslocamentoTerrestre);

            if (deslocamentoTerrestre.EhValido)
                deslocamentoTerrestre.AdicionarMensagemDeSucesso("Deslocamento terrestre cadastrado com sucesso!");
            else
                deslocamentoTerrestre.AdicionarQuebraDeRegra("Não foi possível cadastrar o deslocamento terrestre!");

            return deslocamentoTerrestre;
        }

        public DiariaDeslocamentoTerrestre ObterPorID(int diariaDeslocamentoTerrestreID)
        {
            var deslocamentoTerrestre = _repository.ObterPorID(diariaDeslocamentoTerrestreID);
            if (deslocamentoTerrestre != null) return deslocamentoTerrestre;

            deslocamentoTerrestre = new DiariaDeslocamentoTerrestre();
            deslocamentoTerrestre.AdicionarQuebraDeRegra("Não foi possível obter o deslocamento terrestre!");
            return deslocamentoTerrestre;
        }

        public DiariaDeslocamentoTerrestre Ativar(int diariaDeslocamentoTerrestreID, UsuarioLogado usuarioLogado)
        {
            var deslocamentoTerrestre = ObterPorID(diariaDeslocamentoTerrestreID);
            if (!deslocamentoTerrestre.EhValido) return deslocamentoTerrestre;

            deslocamentoTerrestre = VerificaSeExistaDeslocamentoTerrestreAtivo(deslocamentoTerrestre);
            if (!deslocamentoTerrestre.EhValido) return deslocamentoTerrestre;

            deslocamentoTerrestre.Ativar(usuarioLogado.UsuarioID);
            if (!deslocamentoTerrestre.EhValido) return deslocamentoTerrestre;

            if (_repository.Atualizar(deslocamentoTerrestre))
                deslocamentoTerrestre.AdicionarMensagemDeSucesso("Deslocamento terrestre ativado com sucesso!");
            else
                deslocamentoTerrestre.AdicionarQuebraDeRegra("Não foi possível ativar o deslocamento terrestre!");

            return deslocamentoTerrestre;
        }

        public DiariaDeslocamentoTerrestre Cancelar(int diariaDeslocamentoTerrestreID, UsuarioLogado usuarioLogado)
        {
            var deslocamentoTerrestre = ObterPorID(diariaDeslocamentoTerrestreID);
            if (!deslocamentoTerrestre.EhValido) return deslocamentoTerrestre;

            deslocamentoTerrestre.Cancelar(usuarioLogado.UsuarioID);
            if (!deslocamentoTerrestre.EhValido) return deslocamentoTerrestre;

            if(_repository.Atualizar(deslocamentoTerrestre))
            deslocamentoTerrestre.AdicionarMensagemDeSucesso("Deslocamento terrestre cancelado com sucesso!");
            else
                deslocamentoTerrestre.AdicionarQuebraDeRegra("Não foi possível cancelar o deslocamento terrestre!");

            return deslocamentoTerrestre;
        }

        private DiariaDeslocamentoTerrestre InserirComRetornoInvertendoMunicipio(DiariaDeslocamentoTerrestre deslocamentoTerrestre)
        {
            using (var transacao = new TransactionScope())
            {
                deslocamentoTerrestre.EhValido = _repository.Inserir(deslocamentoTerrestre);
                if (!deslocamentoTerrestre.EhValido) return deslocamentoTerrestre;

                var deslocamentoTerrestreRetorno = deslocamentoTerrestre.ClonarInvertendoMunicipio();
                deslocamentoTerrestreRetorno.ConfigurarCamposInsercao(deslocamentoTerrestre.UsuarioCadastroID);

                deslocamentoTerrestreRetorno = VerificaSeExistaDeslocamentoTerrestreAtivo(deslocamentoTerrestreRetorno);
                if (!deslocamentoTerrestreRetorno.EhValido) return deslocamentoTerrestreRetorno;

                deslocamentoTerrestre.EhValido = _repository.Inserir(deslocamentoTerrestreRetorno);
                if (deslocamentoTerrestre.EhValido) transacao.Complete();
            }

            return deslocamentoTerrestre;
        }
        private DiariaDeslocamentoTerrestre VerificaSeExistaDeslocamentoTerrestreAtivo(DiariaDeslocamentoTerrestre deslocamentoTerrestre)
        {
            if (!_repository.ExisteDeslocamentoTerrestreAtivo(deslocamentoTerrestre.MunicipioOrigemID, deslocamentoTerrestre.MunicipioDestinoID, deslocamentoTerrestre.DiariaDeslocamentoTerrestreID)) return deslocamentoTerrestre;

            var municipioOrigem = _municipioRepository.ObterPorID(deslocamentoTerrestre.MunicipioOrigemID)?.Nome;
            var municipioDestino = _municipioRepository.ObterPorID(deslocamentoTerrestre.MunicipioDestinoID)?.Nome;
            deslocamentoTerrestre.AdicionarQuebraDeRegra($"O deslocamento terrestre do município {municipioOrigem} para {municipioDestino} já foi cadastrado!");
            return deslocamentoTerrestre;
        }
    }
}