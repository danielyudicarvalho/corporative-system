namespace Business.Logic.Atendimento.Certidao.PJ
{
    using Architecture;
    using Domain.Logic.Entities.Atendimento.Certidao.PJ;
    using Repository.Logic.Modules.Atendimento;
    using Repository.Logic.Modules.IAtendimento;
    using System;

    public class CertidaoPessoaJuridicaBusiness : BaseBusiness<CertidaoPessoaJuridica>
    {
        private readonly ICertidaoPessoaJuridicaRepository repository;
        public CertidaoPessoaJuridicaBusiness()
        {
            repository = new CertidaoPessoaJuridicaRepository();
        }
        public CertidaoPessoaJuridica ObterPorChave(string id)
        {
            Guid guid = new Guid(id);
            return repository.Obter(x => x.Numero == guid);
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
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
    }
}