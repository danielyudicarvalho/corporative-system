namespace Business.Logic.Fiscalizacao.FichaVisita
{
    using System;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Repository.Logic.Modules.Fiscalizacao.FichaVisita;
    using Repository.Logic.Modules.IFiscalizacao.FichaVisita;

    public class ArtRrtAtividadeResponsavelFichaVisitaBusiness : BaseBusiness<ArtRrtAtividadeResponsavelFichaVisita>
    {
        private readonly IArtRrtAtividadeResponsavelFichaVisitaRepository repository;

        private FichaVisitaBusiness _fichaVisitaBusiness;
        private FichaVisitaBusiness fichaVisitaBusiness => _fichaVisitaBusiness ?? (_fichaVisitaBusiness = new FichaVisitaBusiness());

        public ArtRrtAtividadeResponsavelFichaVisitaBusiness()
        {
            repository = new ArtRrtAtividadeResponsavelFichaVisitaRepository();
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

        public ArtRrtAtividadeResponsavelFichaVisita Obter(int id)
        {
            return repository.Obter(x => x.ArtRrtAtividadeResponsavelFichaVisitaID == id);
        }

        public void Excluir(int fichaVisitaID, int artAtividadeResponsavelFichaVisitaID)
        {
            var a = Obter(artAtividadeResponsavelFichaVisitaID);
            if (a == null)
            {
                AdicionarMensagem("ART/RRT não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            EhValido = fichaVisitaBusiness.PodeEditar(fichaVisitaID);
            if (!EhValido)
            {
                AdicionarMensagens(fichaVisitaBusiness.ObterMensagens());
                return;
            }

            if (a.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisitaID != fichaVisitaID)
            {
                AdicionarMensagem("ART/RRT não pertence a Ficha de Visita informada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            EhValido = repository.Remover(a);
            if (EhValido)
            {
                AdicionarMensagem("ART/RRT removida com sucesso!", ETipoMensagem.SUCESSO);
            }
            else
            {
                AdicionarMensagem("Não foi possível remover a ART/RRT!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public ArtRrtAtividadeResponsavelFichaVisita Montar(string numero, int? id = null)
        {
            var artAtividade = new ArtRrtAtividadeResponsavelFichaVisita()
            {
                ArtID = id,
                NumeroArtRrt = numero
            };

            return artAtividade;
        }
    }
}