namespace Business.Logic.Cadastro
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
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
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Cadastro.PJ;

    public class PessoaBusiness : BaseBusiness<Pessoa>
    {
        protected readonly IPessoaRepository repository;
        protected readonly TelefoneBusiness telefoneBusiness;
        protected readonly EnderecoBusiness enderecoBusiness;

        private Expression<Func<Pessoa, bool>> predicado;

        public IQueryable<Pessoa> Pessoas { get; set; }

        public struct PessoaFiscalizacaoREST
        {
            public string nome { get; set; }
            public string cpfCnpj  { get; set; }
            public string email { get; set; }
        }


        public PessoaBusiness()
        {
            repository = new PessoaRepository();
            enderecoBusiness = new EnderecoBusiness();
            telefoneBusiness = new TelefoneBusiness();
        }

        public Pessoa Obter(int id)
        {
            return repository.Obter(x => x.PessoaID == id);
        }

        public Pessoa ObterPorCpfCnpj(string cpfCnpj)
        {
            if (!Funcoes.ValidarCpfCnpj(cpfCnpj)) return null;

            cpfCnpj = cpfCnpj.RemoveMascara();
            return repository.Obter(x => x.CpfCnpj == cpfCnpj);
        }

        public PessoaFiscalizacaoREST ObterRestPorCpfCnpj(string cpfCnpj)
        {
            var pessoa = ObterPorCpfCnpj(cpfCnpj);

            if (pessoa == null) return new PessoaFiscalizacaoREST();

            return  new PessoaFiscalizacaoREST
                {
                    nome = pessoa is PessoaJuridica ? ((PessoaJuridica) pessoa).RazaoSocial : pessoa.Nome,
                    cpfCnpj = pessoa.CpfCnpj, email = pessoa.Email
                };
        }

        public bool ExistePessoa(string cpfcnpj)
        {
            return repository.Existe(x => x.CpfCnpj == cpfcnpj);
        }

        public virtual IQueryable<Pessoa> ObterTodos()
        {
            return repository.ObterTodos();
        }

        public IQueryable<Pessoa> ObterTodosAtivos()
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacaoPessoa.ATIVO);
        }


        public IEnumerable<Select2> ObterTodosSelect2(string parametro)
        {
            return repository.ObterSomente(p => p.Nome.ToLower().Contains(parametro) || p.CpfCnpj.Contains(parametro)).OrderBy(s => s.Nome).AsEnumerable().Select(p => new Select2 { id = p.PessoaID, text = $"{p.CpfCnpj.FormatarIeCpfCnpj()} - {p.Nome}" });
        }


        public IEnumerable<PessoaFiscalizacaoREST> ObterPessoaPorNomeOuRazaoSocial(string nome)
        {
            return ObterTodosAtivos().Where(p =>
                p is PessoaFisica && p.Nome.StartsWith(nome) ||
                p is PessoaJuridica && ((PessoaJuridica) p).RazaoSocial.StartsWith(nome)).ToList().Select(row=> new PessoaFiscalizacaoREST {nome = row is PessoaJuridica ? ((PessoaJuridica) row).RazaoSocial : row.Nome   ,cpfCnpj = row.CpfCnpj,email = row.Email} );
        }

        public void Salvar(UsuarioLogado usuario)
        {
            if (Entidade.PessoaID == 0)
                Inserir(usuario);
        }

        private void Inserir(UsuarioLogado usuario)
        {
            if (repository.Existe(x => x.CpfCnpj == Entidade.CpfCnpj))
            {
                AdicionarMensagem("Pessoa já cadastrada!", ETipoMensagem.ERRO);
                EhValido = false;
                return;
            }

            Entidade.ConfigurarCamposParaInsercao(usuario.UsuarioID);

            if (!EstadoValido()) return;

            Entidade.SituacaoValorID = Entidade.SituacaoValorID == 0 ? ESituacaoPessoa.ATIVO : Entidade.SituacaoValorID;
            Entidade.ConfigurarCamposParaInsercao(usuario.UsuarioID);
            if (repository.Inserir(Entidade))
            {
                AdicionarMensagem("Pessoa cadastrada com sucesso!", ETipoMensagem.SUCESSO);
            }
            else
            {
                AdicionarMensagem("Não foi possível cadastrar a pessoa!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void Cancelar(int id, UsuarioLogado usuario)
        {
            Entidade = Obter(id);

            if (Entidade == null)
            {
                AdicionarMensagem("Pessoa não encontrado.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }
            Entidade.UsuarioAtualizacaoID = usuario.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.SituacaoValorID = ESituacaoPessoa.CANCELADO;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Pessoa cancelado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi cancelar a Pessoa!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        /// <summary>
        /// setar LimitePorPagina antes de chamar esse método
        /// </summary>
        public override void ConsultarPaginacao()
        {
            PrepararParametrosDaConsulta();
            QtdtItens = ContarPaginacao();
            QtdPaginas = (QtdtItens > LimitePorPagina ? (QtdtItens / LimitePorPagina) : 0);

            if ((QtdtItens % LimitePorPagina) > 0)
                QtdPaginas++;

            if (QtdtItens > 0)
            {
                int inicioPesquisa = (PaginaAtual > 0) ? (PaginaAtual - 1) * LimitePorPagina : 0;
                Pessoas = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.Nome, inicioPesquisa, LimitePorPagina);
            }
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<Pessoa>();
            predicado = c => true;

            if (!string.IsNullOrEmpty(Entidade.CpfCnpj))
                predicado = predicado.And(e => e.CpfCnpj == Entidade.CpfCnpj);

            if (!string.IsNullOrEmpty(Entidade.Nome))
                predicado = predicado.And(e => e.Nome.Contains(Entidade.Nome));

            //Pessoa do sistema
            predicado = predicado.And(e => e.PessoaID != 1);

        }

        protected override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Entidade.Nome))
            {
                AdicionarMensagem("Informe o nome!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            ValidarEmail();

            if (ValidarEndereco())
            {
                foreach (var item in Entidade.Enderecos)
                {
                    enderecoBusiness.Entidade = item;
                    if (!enderecoBusiness.Validar())
                    {
                        AdicionarMensagens(enderecoBusiness.ObterMensagens());
                        EhValido = false;
                    }
                }
            }

            if (ValidarTelefone())
            {
                foreach (var item in Entidade.Telefones)
                {
                    telefoneBusiness.Entidade = item;
                    if (!telefoneBusiness.Validar())
                    {
                        AdicionarMensagens(telefoneBusiness.ObterMensagens());
                        EhValido = false;
                    }
                }
            }

            var fisica = Entidade as PessoaFisica;
            if (fisica != null)
            {
                var pessoafisicaBusiness = new PessoaFisicaBusiness {Entidade = fisica};
                EhValido = pessoafisicaBusiness.ValidarPessoaFisica();
                if (!EhValido)
                    AdicionarMensagens(pessoafisicaBusiness.ObterMensagens());
                return EhValido;
            }
            return ValidarPessoaJuridica();
        }

        private bool ValidarPessoaJuridica()
        {
            if (string.IsNullOrEmpty(Entidade.CpfCnpj))
            {
                AdicionarMensagem("Informe o CNPJ!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            var juridica = (PessoaJuridica)Entidade;

            if (string.IsNullOrEmpty(juridica.RazaoSocial))
            {
                AdicionarMensagem("Informe a razão social!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }

        public IQueryable<Pessoa> ObterPessoasComEnderecoCorrespondencia(string nomeCpfCnpj)
        {
            var cpfCnpj = nomeCpfCnpj.RemoveMascara();
            return repository.ObterSomente(x => (x.CpfCnpj.Contains(cpfCnpj) || x.Nome.Contains(nomeCpfCnpj)) &&
                                                x.Enderecos.Any(e => e.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA && e.SituacaoValorID == ESituacaoEndereco.ATIVO))
                             .OrderBy(x => x.Nome);
        }

        protected bool ValidarEmail()
        {

            if (string.IsNullOrEmpty(Entidade.Email))
            {
                AdicionarMensagem("Informe o e-mail!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            else if (!Entidade.Email.ValidaEmail())
            {
                AdicionarMensagem("Informe um e-mail válido!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }

        protected bool ValidarTelefone()
        {

            if (Entidade.Telefones == null || !Entidade.Telefones.Any())
            {
                AdicionarMensagem("Informe ao menos um telefone.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            return EhValido;
        }

        protected bool ValidarEndereco()
        {

            if (Entidade.Enderecos == null || Entidade.Enderecos.All(x => x.TipoEnderecoValorID != ETipoEndereco.CORRESPONDÊNCIA))
            {
                AdicionarMensagem("Informe ao menos um endereço de correspondência!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            return EhValido;
        }

        public IEnumerable<Select2> Select2QueryPessoa(Select2Query query)
        {
            IEnumerable<Select2> retorno = Enumerable.Empty<Select2>();
            query.q = query.q.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(query?.q))
                retorno = repository.ObterSomente(p => p.Nome.ToLower().Contains(query.q.ToLower()) || p.CpfCnpj.StartsWith(query.q)).AsEnumerable().Select(p => new Select2 { id = p.PessoaID, text = $"{p.CpfCnpj.FormatarIeCpfCnpj()} - {p.Nome}" });

            return retorno;
        }
    }
}