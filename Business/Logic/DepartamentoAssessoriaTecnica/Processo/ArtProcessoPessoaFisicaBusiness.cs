namespace Business.Logic.DepartamentoAssessoriaTecnica.Processo
{
    using Architecture;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using Repository.Logic.Modules.DepartamentoAssessoriaTecnica;
    using Repository.Logic.Modules.IDepartamentoAssessoriaTecnica;
    using System;

    public class ArtProcessoPessoaFisicaBusiness : BaseBusiness<ArtProcessoPessoaFisica>
    {
        private IArtProcessoPessoaFisicaRepository _repository;
        private IArtProcessoPessoaFisicaRepository repository => _repository ?? (_repository = new ArtProcessoPessoaFisicaRepository());
        
        public bool Excluir(int id)
        {
            return repository.Remover(repository.Obter(x => x.ArtProcessoPessoaFisicaID == id));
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
    }
}
