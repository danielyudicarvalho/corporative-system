namespace Business.Logic.Cadastro
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.ConstantTypes;
    using LinqKit;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using Domain.Logic.Entities;

    public class InstituicaoCampusBusiness : BaseBusiness<InstituicaoCampus>
    {
        private IInstituicaoCampusRepository _repository;
        private IInstituicaoCampusRepository repository => _repository ?? (_repository = new InstituicaoCampusRepository());

        private IPessoaJuridicaRepository _pessoaJuridicaRepository;
        private IPessoaJuridicaRepository pessoaJuridicaRepository => _pessoaJuridicaRepository ?? (_pessoaJuridicaRepository = new PessoaJuridicaRepository());

        private Expression<Func<InstituicaoCampus, bool>> predicado;

        public IQueryable<InstituicaoCampus> InstituicoesCampus { get; set; }

        public override void ConsultarPaginacao()
        {
            PrepararParametrosDaConsulta();

            QtdtItens = ContarPaginacao();
            QtdPaginas = (QtdtItens > (int)ELimite.MAXIMO_POR_PAGINA ? (QtdtItens / (int)ELimite.MAXIMO_POR_PAGINA) : 0);

            if ((QtdtItens % (int)ELimite.MAXIMO_POR_PAGINA) > 0)
                QtdPaginas++;
            if (QtdtItens > 0)
            {
                int inicioPesquisa = (PaginaAtual > 0) ? (PaginaAtual - 1) * (int)ELimite.MAXIMO_POR_PAGINA : 0;
                InstituicoesCampus = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.Nome, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        public InstituicaoCampus Obter(int id)
        {
            return repository.Obter(x => x.InstituicaoCampusID == id);
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        protected override bool EstadoValido()
        {
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Instituição não foi informada!");
                return false;
            }

            if (Entidade.EstadoValido()) return true;

            AdicionarMensagens(Entidade.ObterMensagens());
            EhValido = false;

            return false;
        }


        private void ConfigarPessoaJuridica()
        {
            Entidade.Instituicao.CpfCnpj = Entidade.Instituicao.CpfCnpj.RemoveMascara();

            var pessoaJuridica = pessoaJuridicaRepository.Obter(pj => pj.CpfCnpj == Entidade.Instituicao.CpfCnpj);

            if (pessoaJuridica == null) return;
            
            Entidade.InformarPessoaJuridica(pessoaJuridica, UsuarioLogado.UsuarioID);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<InstituicaoCampus>();
            predicado = c => true;

            if (Entidade == null)
                return;

            if (!string.IsNullOrWhiteSpace(Entidade.Nome))
                predicado = predicado.And(e => e.Nome.ToLower().Contains(Entidade.Nome.ToLower()));

            if (!string.IsNullOrWhiteSpace(Entidade.Email))
                predicado = predicado.And(e => e.Email.ToLower().Contains(Entidade.Email.ToLower()));

            if (Entidade.MunicipioID != 0)
                predicado = predicado.And(e => e.MunicipioID == Entidade.MunicipioID);

            if (Entidade.PessoaJuridicaID != 0)
                predicado = predicado.And(e => e.PessoaJuridicaID == Entidade.PessoaJuridicaID);

            if (Entidade.Instituicao != null)
            {
                Entidade.Instituicao.CpfCnpj = Entidade.Instituicao.CpfCnpj.RemoveMascara();
                if (!string.IsNullOrWhiteSpace(Entidade.Instituicao.CpfCnpj))
                    predicado = predicado.And(e => e.Instituicao.CpfCnpj.StartsWith(Entidade.Instituicao.CpfCnpj));

                if (!string.IsNullOrWhiteSpace(Entidade.Instituicao.Nome))
                    predicado = predicado.And(e => e.Instituicao.Nome.ToLower().Contains(Entidade.Instituicao.Nome.ToLower()));

                if (!string.IsNullOrWhiteSpace(Entidade.Instituicao.Email))
                    predicado = predicado.And(e => e.Instituicao.Email.ToLower().Contains(Entidade.Instituicao.Email.ToLower()));
            }
        }

        public void Inserir()
        {
            Entidade.AtribuirSituacaoUsuarioDataCadastro(UsuarioLogado.UsuarioID);
            ConfigarPessoaJuridica();
            if (!Entidade.EstadoValido())
            {
                AdicionarMensagens(Entidade.ObterMensagens());
                EhValido = false;
                return;
            }

            if (repository.Inserir(Entidade))
                AdicionarMensagem("Instituição cadastrada com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarQuebraDeRegra("Não foi possível cadastrar a instituição!");
        }

        public void Editar()
        {
            var instituicaoBD = Obter(Entidade.InstituicaoCampusID);
            if (instituicaoBD.SituacaoValorID == ESituacao.EXCLUÍDO)
            {
                EhValido = false;
                AdicionarMensagem("A Instituição não pode ser editada, porque já foi excluída!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            ConfigarPessoaJuridica();
            instituicaoBD.Editar(Entidade, UsuarioLogado.UsuarioID);

            if (!Entidade.EstadoValido())
            {
                AdicionarMensagens(Entidade.ObterMensagens());
                EhValido = false;
                return;
            }

            if (repository.Atualizar(instituicaoBD))
                AdicionarMensagem("Instituição alterada com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarQuebraDeRegra("Não foi possível alterar a instituição!");

        }

        public void Excluir()
        {
            if (Entidade == null || Entidade.InstituicaoCampusID == 0)
            {
                EhValido = false;
                AdicionarMensagem("Informe a Instituição!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            Entidade = Obter(Entidade.InstituicaoCampusID);

            if (Entidade.SituacaoValorID == ESituacao.EXCLUÍDO)
            {
                EhValido = false;
                AdicionarMensagem("A Instituição já foi excluída!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            Entidade.Excluir(UsuarioLogado.UsuarioID);

            EhValido = repository.Atualizar(Entidade);
            if (EhValido)
                AdicionarMensagem("Instituição excluída com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível excluir a instituição!", ETipoMensagem.ERRO);
        }

        public IEnumerable<Select2> Select2QueryInstituicaoCampus(Select2Query query)
        {
            IEnumerable<Select2> retorno = Enumerable.Empty<Select2>();
            query.q = query.q.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(query?.q))
                retorno = repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && (x.Instituicao.Nome.Contains(query.q.ToLower()) || x.Instituicao.CpfCnpj.StartsWith(query.q))).OrderBy(x => x.Instituicao.Nome).AsEnumerable().Select(x => new Select2 { id = x.InstituicaoCampusID.ToString(), text = $"Instituição:{x.Instituicao.Nome}/Campus:{x.Nome} - {x.Municipio.Nome}/{x.Municipio.UnidadeFederativa.UF}" });

            return retorno;
        }
    }
}
