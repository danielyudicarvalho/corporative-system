namespace Business.Logic.DepartamentoAssessoriaTecnica.Processo
{
    using Architecture;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using Repository.Logic.Modules.DepartamentoAssessoriaTecnica;
    using Repository.Logic.Modules.IDepartamentoAssessoriaTecnica;
    using System;
    using Commons.Util;

    public class ResponsavelTecnicoProcessoPessoaJuridicaBusiness : BaseBusiness<ResponsavelTecnicoProcessoPessoaJuridica>
    {
        private IResponsavelTecnicoProcessoPessoaJuridicaRepository _repository;
        private IResponsavelTecnicoProcessoPessoaJuridicaRepository repository => _repository ?? (_repository = new ResponsavelTecnicoProcessoPessoaJuridicaRepository());

        public bool Excluir(int id)
        {
            return repository.Remover(repository.Obter(x => x.ResponsavelTecnicoProcessoPessoaJuridicaID == id));
        }

        public void Obter(int id)
        {
            Entidade = repository.Obter(x => x.ResponsavelTecnicoProcessoPessoaJuridicaID == id);
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        public bool ValidarResponsavel(ResponsavelTecnicoProcessoPessoaJuridica responsavel)
        {
            Entidade = responsavel;
            return EstadoValido();
        }

        protected override bool EstadoValido()
        {
            DateTime data;
            if (Entidade.DataInicio != null && !DateTime.TryParse(Entidade.DataInicio.ToString(), out data))
            {
                AdicionarMensagem("A data de iníco inválida!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.DataFinal != null && !DateTime.TryParse(Entidade.DataFinal.ToString(), out data))
            {
                AdicionarMensagem("A data de final inválida!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.DataInicio != null && Entidade.DataInicio > DateTime.Today)
            {
                AdicionarMensagem("A data de iníco não pode ser maior que a data atual!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.DataFinal != null && Entidade.DataFinal > DateTime.Today)
            {
                AdicionarMensagem("A data de final não pode ser maior que a data atual!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            return EhValido;
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }
    }
}
