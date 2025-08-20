namespace Business.Logic.Mobile
{
    using Architecture;
    using Domain.Logic.Entities.Cadastro;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Linq;

    public class PessoaBusiness : BaseBusiness<Pessoa>
    {
        public PessoaBusiness()
        {
            pessoaRepository = new PessoaRepository();
        }

        private IPessoaRepository pessoaRepository { get; set; }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }
        public IQueryable<Pessoa> ObterTodos(string filtro = null)
        {
            return pessoaRepository.ObterSomente(p => filtro != null && (p.Nome.Contains(filtro) || p.CpfCnpj.Contains(filtro)));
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
