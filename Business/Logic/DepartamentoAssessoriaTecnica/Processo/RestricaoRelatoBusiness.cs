namespace Business.Logic.DepartamentoAssessoriaTecnica.Processo
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using Repository.Logic.Modules.DepartamentoAssessoriaTecnica;
    using Repository.Logic.Modules.IDepartamentoAssessoriaTecnica;
    using System;

    public class RestricaoRelatoBusiness : BaseBusiness<RestricaoRelato>
    {
        private IRestricaoRelatoRepository _repository;
        private IRestricaoRelatoRepository repository { get { return _repository ?? (_repository = new RestricaoRelatoRepository()); } }
        
        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        public bool Validar()
        {            
            return EstadoValido();
        }

        public bool ValidarSemRelatoID()
        {
            return EstadoValidoSemRelatoID();
        }

        protected override bool EstadoValido()
        {
            if (Entidade.RelatoID == 0)
            {
                AdicionarMensagem("Informe o Relato!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EstadoValidoSemRelatoID();
        }

        protected bool EstadoValidoSemRelatoID()
        {
            if (Entidade.AtividadeArtID == 0)
            {
                AdicionarMensagem("Informe a Atividade!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.TipoObraServicoComplementoArtID != null && Entidade.TipoObraServicoComplementoArtID == 0)
            {
                AdicionarMensagem("Complemento não existente!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (string.IsNullOrEmpty(Entidade.Motivo))
            {
                AdicionarMensagem("Informe o Motivo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido = true;
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        public bool Excluir(int id)
        {
            var r = repository.Obter(x => x.RestricaoRelatoID == id);
            return repository.Remover(r);
        }
    }
}
