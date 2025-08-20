namespace Domain.Logic.Services.Fiscalizacao.Ficha
{
    using Architecture;
    using Commons.Util;
    using Entities.Fiscalizacao.FichaVisita;
    using Interfaces.Repository.Modules.Fiscalizacao.Ficha;
    using Interfaces.Service.Modules.Fiscalizacao.Ficha;
    using static System.DateTime;

    public class FichaVisitaMobileLogTransmissaoService : BaseService<FichaVisitaMobileLogTransmissao>, IFichaVisitaMobileLogTransmissaoService
    {
        private new IFichaVisitaMobileLogTransmissaoRepository _repository;

        public FichaVisitaMobileLogTransmissaoService(IFichaVisitaMobileLogTransmissaoRepository repository) : base(repository)
        {
            _repository = repository;
        }

        public FichaVisitaMobileLogTransmissao GravarLog(FichaVisitaMobileLogTransmissao fichaVisitaMobileLogTransmissao)
        {
            if (fichaVisitaMobileLogTransmissao == null)
            {
                fichaVisitaMobileLogTransmissao = new FichaVisitaMobileLogTransmissao { EhValido = false };
                fichaVisitaMobileLogTransmissao.AdicionarMensagem("Informe o log!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            else
            {
                fichaVisitaMobileLogTransmissao.EstadoValido();
                if (!fichaVisitaMobileLogTransmissao.EhValido) return fichaVisitaMobileLogTransmissao;

                fichaVisitaMobileLogTransmissao.DataCadastro = Now;
                fichaVisitaMobileLogTransmissao.EhValido = _repository.Inserir(fichaVisitaMobileLogTransmissao);
                if (fichaVisitaMobileLogTransmissao.EhValido)
                    fichaVisitaMobileLogTransmissao.AdicionarMensagem("Log gravado com sucesso!", ETipoMensagem.SUCESSO);
                else
                    fichaVisitaMobileLogTransmissao.AdicionarMensagem("Não foi possível gravar o log!", ETipoMensagem.ERRO);
            }

            return fichaVisitaMobileLogTransmissao;
        }
    }
}