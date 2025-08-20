namespace Business.Logic.Galera
{
    using Architecture;
    using Domain.Logic.Entities.Galera;
    using LinqKit;
    using Repository.Logic.Modules.Galera;
    using Repository.Logic.Modules.IGalera;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using Cadastro.ProfissionalSistema;
    using Commons.Util;
    public class ProfissionalGaleraBusiness : BaseBusiness<ProfissionalSistemaLegado>, IDisposable
    {
        protected readonly IProfissionalGaleraRepository repository;
        private Expression<Func<ProfissionalSistemaLegado, bool>> predicado;
        public int QtdPesquisaSelect2Query { get; set; }

        public ProfissionalGaleraBusiness()
        {
            repository = new ProfissionalGaleraRepository();
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        public ProfissionalSistemaLegado Obter(int id)
        {
            return repository.Obter(x => x.ProfissionalPocoID == id);
        }

        public bool Existe(string cpf)
        {
            return repository.Existe(ps => ps.CPF == cpf);
        }

        public List<ProfissionalSistemaLegado> ObterTodos(string filtro = null)
        {
            List<ProfissionalSistemaLegado> lista = new List<ProfissionalSistemaLegado>();
            if (!string.IsNullOrWhiteSpace(filtro) && filtro.Length >= QtdPesquisaSelect2Query)
            {
                predicado = PredicateBuilder.New<ProfissionalSistemaLegado>();
                predicado = c => true;
                if (!string.IsNullOrWhiteSpace(filtro))
                    predicado = predicado.And(p => !string.IsNullOrEmpty(p.CPF)
                    && (p.CPF.StartsWith(filtro) || p.Nome.ToLower().Contains(filtro.ToLower()) || p.NumeroRegistro.StartsWith(filtro) || p.NumeroVisto.StartsWith(filtro)));

                lista = repository.ObterSomenteComPredicado(predicado).ToList() ?? new List<ProfissionalSistemaLegado>();
            }
            return lista;
        }

        public ProfissionalSistemaLegado ObterPorCpf(string cpf)
        {
            return repository.ObterSomente(ps => ps.CPF == cpf && ps.SituacaoPocoID == 1).FirstOrDefault();
        }

        public ProfissionalSistemaLegado ObterPorCpfIndependenteDeSituacao(string cpf)
        {
            return repository.ObterSomente(ps => ps.CPF == cpf).FirstOrDefault();
        }

        public void GerarAcessoGalera()
        {
            Entidade = ObterPorCpf(UsuarioLogado.CPF);
            if (Entidade == null)
            {
                AdicionarMensagem("Profissional não encontrado no sistema legado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            var data = new ProfissionalSistemaBusiness().Obter(UsuarioLogado.PessoaID).ObterDataValidadeAnuidadeProfissional();
            Entidade.DataValidadeAnuidade = data;
            Entidade.Senha = Guid.NewGuid().ToString();

            EhValido = repository.GerarAcesso(Entidade);

            if (!EhValido)
                AdicionarMensagem("Não foi possível gerar o acesso!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);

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
            predicado = PredicateBuilder.New<ProfissionalSistemaLegado>();
            predicado = c => true;

            if (string.IsNullOrWhiteSpace(Entidade.CPF))
                predicado = predicado.And(p => p.CPF.Equals(Entidade.CPF));

            if (string.IsNullOrWhiteSpace(Entidade.Nome))
                predicado = predicado.And(p => p.Nome.ToLower().StartsWith(Entidade.Nome.ToLower()));

            if (string.IsNullOrWhiteSpace(Entidade.NumeroRegistro))
                predicado = predicado.And(p => p.NumeroRegistro.Equals(Entidade.NumeroRegistro));

            if (string.IsNullOrWhiteSpace(Entidade.NumeroVisto))
                predicado = predicado.And(p => p.NumeroVisto.Equals(Entidade.NumeroVisto));
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}
