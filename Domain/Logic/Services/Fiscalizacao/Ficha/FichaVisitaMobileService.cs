namespace Domain.Logic.Services.Fiscalizacao.Ficha
{
    using Architecture;
    using ConstantTypes;
    using Entities.Fiscalizacao.FichaVisita;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Fiscalizacao.Ficha;
    using Interfaces.Service.Modules.Fiscalizacao.Ficha;
    using System.Linq;
    using static System.DateTime;

    public class FichaVisitaMobileService : BaseService<FichaVisita>, IFichaVisitaMobileService
    {
        private new readonly IFichaVisitaRepository _repository;
        private readonly IAreaRepository _areaRepository;

        public FichaVisitaMobileService(IFichaVisitaRepository repository, IAreaRepository areaRepository) : base(repository)
        {
            _repository = repository;
            _areaRepository = areaRepository;
        }

        public bool InserirFicha(FichaVisita fichaVisita)
        {
            if (!fichaVisita.ValidarFichaMobile()) return false;

            if (_repository.ExisteFichaMobile(fichaVisita.NumeroFichaVisitaMobile)) return true;

            AtribuirDataEUsuarioDeCadastro(fichaVisita);

            fichaVisita.DataTransmissao = Now;
            fichaVisita.SituacaoValorID = ESituacaoFichaVisita.PENDENTE;
            fichaVisita.AdicionarSituacao(fichaVisita.SituacaoValorID, fichaVisita.UsuarioCadastroID);
            if (!fichaVisita.EhValido) return false;

            return _repository.Inserir(fichaVisita);
        }

        private void AtribuirDataEUsuarioDeCadastro(FichaVisita fichaVisita)
        {
            fichaVisita.DataCadastro = Now;
            foreach (var responsavel in fichaVisita.Responsaveis)
            {
                responsavel.DataCadastro = Now;
                responsavel.UsuarioCadastroID = fichaVisita.UsuarioCadastroID;

                foreach (var atividadeResponsavel in responsavel.Atividades)
                {
                    atividadeResponsavel.DataCadastro = Now;
                    atividadeResponsavel.UsuarioCadastroID = fichaVisita.UsuarioCadastroID;
                    atividadeResponsavel.IrregularidadesFiscalizadas.ToList().ForEach(irregularidadeAtividadeResponsavel => irregularidadeAtividadeResponsavel.DeveGerarComunicado = true);
                }
            }

            fichaVisita.TelefonesContratante.ToList().ForEach(telefoneContratante => telefoneContratante.AtribuirSituacaoUsuarioDataCadastro(fichaVisita.UsuarioCadastroID));
            fichaVisita.TelefonesProprietario.ToList().ForEach(telefoneProprietario => telefoneProprietario.AtribuirSituacaoUsuarioDataCadastro(fichaVisita.UsuarioCadastroID));
        }
    }
}