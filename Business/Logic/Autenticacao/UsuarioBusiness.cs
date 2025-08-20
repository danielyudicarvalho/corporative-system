namespace Business.Logic.Autenticacao
{
    using Architecture;
    using Cadastro;
    using Cadastro.ProfissionalSistema;
    using Commons.Util;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using LinqKit;
    using Repository.Logic.Modules.Administracao;
    using Repository.Logic.Modules.Autenticacao;
    using Repository.Logic.Modules.IAutenticacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using static System.DateTime;

    public class UsuarioBusiness : BaseBusiness<Usuario>
    {
        protected readonly IUsuarioRepository repository;
        protected readonly PessoaFisicaBusiness pessoaFisicaBusiness;
        private readonly IConfiguracaoSistemaRepository configuracaoSistemaRepository;

        private ProfissionalSistemaBusiness _profissionalSistemaBusiness;
        private ProfissionalSistemaBusiness profissionalSistemaBusiness => _profissionalSistemaBusiness ?? (_profissionalSistemaBusiness = new ProfissionalSistemaBusiness());

        private Expression<Func<Usuario, bool>> predicado;
        public IQueryable<Usuario> Usuarios { get; set; }

        public UsuarioBusiness()
        {
            repository = new UsuarioRepository();
            pessoaFisicaBusiness = new PessoaFisicaBusiness();
            configuracaoSistemaRepository = new ConfiguracaoSistemaRepository();
        }

        public void Inserir(UsuarioLogado usuario)
        {
            if (!EstadoValido()) return;

            ValidaUsuarioCadastro(Entidade.PessoaFisica.CpfCnpj);
            if (!EhValido) return;

            if (ExisteUsuarioComEmailInformado(Entidade.Email)) return;

            ConfigurarValidadeSenha(Entidade);
            if (!EhValido) return;

            Entidade.DataCadastro = Now;
            Entidade.SituacaoSenhaID = ESituacao.PENDENTE;
            Entidade.SituacaoUsuarioID = ESituacao.ATIVO;
            Entidade.UsuarioCadastroID = usuario.UsuarioID;
            var senha = Entidade.NovaSenhaAleatoria();

            Entidade.AdicionarSenhaNoHistorico(usuario.UsuarioID);

            var pessoa = Entidade.PessoaFisica;

            if (Entidade.PessoaID == 0)
            {
                Entidade.PessoaFisica.DataCadastro = Now;
                Entidade.PessoaFisica.UsuarioCadastroID = usuario.UsuarioID;
                Entidade.PessoaFisica.SituacaoValorID = ESituacaoPessoa.ATIVO;
                Entidade.PessoaFisica.CpfCnpj = Entidade.PessoaFisica.CpfCnpj.RemoveMascara();
            }
            else
                Entidade.PessoaFisica = null;

            if (repository.Inserir(Entidade))
            {
                AdicionarMensagemDeSucesso("Usuário cadastrado com sucesso.");
                AdicionarMensagemDeSucesso("Uma senha foi gerada aleatoriamente pelo sistema e enviada ao e-mail informado.");
                Entidade.Senha = senha;

                if (Entidade.PessoaFisica == null) Entidade.PessoaFisica = pessoa;
            }
            else
                AdicionarQuebraDeRegra("Não foi possível cadastrar o Usuário!");
        }

        public bool ExisteUsuarioComEmailInformado(string email)
        {
            if (!repository.Existe(x => x.Email == email)) return false;

            AdicionarQuebraDeRegra("Já existe usuário cadastrado pare este e-mail: " + email + ".");
            return true;
        }

        public void InserirUsuarioAutomatico(string cpf)
        {
            if (repository.Existe(x => x.PessoaFisica.CpfCnpj == cpf)) return;

            var pessoaFisica = pessoaFisicaBusiness.Obter(cpf);
            if (pessoaFisica == null)
            {
                AdicionarQuebraDeRegra("Pessoa não encontrada!");
                return;
            }

            Entidade = new Usuario { PessoaID = pessoaFisica.PessoaID, PessoaFisica = pessoaFisica, Email = pessoaFisica.Email };
            Inserir(UsuarioLogado);
        }

        public void RedefinirSenha(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                AdicionarQuebraDeRegra("Token não informado.");
                return;
            }

            token = Criptografar.Criptografa(token);
            var str = token.Split('|');
            var data = Convert.ToDateTime(str[0]);

            if (Now > data)
            {
                AdicionarQuebraDeRegra("Token informado venceu, solicite um nova senha.");
                return;
            }

            var email = str[1];
            Entidade = ObterPorEmail(email);
            ValidarUsuarioAutenticacao();
            if (!EhValido) return;

            var senha = Entidade.NovaSenhaAleatoria();
            Entidade.AdicionarSenhaNoHistorico(UsuarioSistemaID);
            Entidade.SituacaoSenhaID = ESituacao.PENDENTE;
            Entidade.DataAtualizacao = Now;

            if (!repository.Atualizar(Entidade))
                AdicionarQuebraDeRegra("Não foi possível gerar nova senha!");
            else
            {
                AdicionarMensagemDeSucesso("Nova senha foi gerada com sucesso e encaminhada ao seu e-mail.");
                Entidade.Senha = senha;
            }
        }

        public void Editar(List<int> grupoAcessoPerfil)
        {
            var usuario = repository.Obter(x => x.PessoaID == Entidade.PessoaID);
            if (usuario == null)
            {
                AdicionarQuebraDeRegra("Usuário não encontrado.");
                return;
            }

            var grupoAcessos = new List<int> { UsuarioLogado.GrupoAcessoID };
            if (UsuarioLogado.PerfilID == (int)EPerfil.ADMINISTRADOR) grupoAcessos.Add((int)EGrupoAcesso.EXTERNO);

            if (grupoAcessoPerfil == null || !grupoAcessoPerfil.Any())
                usuario.UsuarioGrupoAcessoPerfilsAtivos.Where(x => grupoAcessos.Contains(x.GrupoAcessoPerfil.GrupoAcessoID)).ToList().ForEach(ugap => ugap.Cancelar(UsuarioLogado.UsuarioID));
            else
            {
                foreach (var grupoAcesso in grupoAcessoPerfil)
                {
                    var grupoUsuario = usuario.UsuarioGrupoAcessoPerfils.FirstOrDefault(x => x.GrupoAcessoPerfilID == grupoAcesso);

                    if (grupoUsuario == null)
                        usuario.UsuarioGrupoAcessoPerfils.Add(new UsuarioGrupoAcessoPerfil(grupoAcesso, UsuarioLogado.UsuarioID));
                    else if (grupoUsuario.SituacaoID == ESituacao.CANCELADO)
                        grupoUsuario.Ativar(UsuarioLogado.UsuarioID);
                }

                usuario.UsuarioGrupoAcessoPerfilsAtivos.Where(x => !grupoAcessoPerfil.Contains(x.GrupoAcessoPerfilID) && grupoAcessos.Contains(x.GrupoAcessoPerfil.GrupoAcessoID)).ToList().ForEach(ugap => ugap.Cancelar(UsuarioLogado.UsuarioID));
            }

            usuario.Email = Entidade.Email;
            usuario.DataAtualizacao = Now;
            usuario.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            usuario.UsuarioLogado = UsuarioLogado;

            if (!repository.Atualizar(usuario))
                AdicionarQuebraDeRegra("Não foi possível atualizar o usuário!");
            else
                AdicionarMensagemDeSucesso("Usuário atualizado com sucesso.");
        }

        public void Cancelar(int id, UsuarioLogado usuario)
        {
            Entidade = Obter(id);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Usuário não encontrado.");
                return;
            }

            Entidade.UsuarioAtualizacaoID = usuario.UsuarioID;
            Entidade.DataAtualizacao = Now;
            Entidade.SituacaoUsuarioID = ESituacao.CANCELADO;
            Entidade.UsuarioLogado = usuario;
            Entidade.UsuarioGrupoAcessoPerfils.ToList().ForEach(ugap => ugap.Cancelar(UsuarioLogado.UsuarioID));

            if (repository.Atualizar(Entidade))
                AdicionarMensagemDeSucesso("Usuário cancelado com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi cancelar o usuário!");
        }

        public void ValidaUsuarioCadastro(string cpf)
        {
            cpf = cpf.RemoveMascara();

            if (string.IsNullOrEmpty(cpf))
            {
                AdicionarQuebraDeRegra("Informe um CPF.");
                return;
            }

            if (!cpf.ValidarCPF())
            {
                AdicionarQuebraDeRegra("CPF inválido.");
                return;
            }

            if (repository.Existe(x => x.PessoaFisica.CpfCnpj == cpf))
                AdicionarQuebraDeRegra("Já existe usuário cadastrado pare este CPF: " + cpf + ".");
        }

        public Usuario ObterPorCpf(string cpf)
        {
            return repository.Obter(x => x.PessoaFisica.CpfCnpj == cpf);
        }

        public Usuario ObterPorEmail(string email)
        {
            return repository.Obter(x => x.Email == email);
        }

        public Usuario Obter(int id)
        {
            return repository.Obter(x => x.UsuarioID == id);
        }

        public Usuario ObterPorPessoaID(int pessoaID)
        {
            return repository.Obter(x => x.PessoaID == pessoaID);
        }

        public IQueryable<Usuario> ObterUsuariosDaEmpresa(int pessoaJuridicaID)
        {
            return repository.ObterSomente(x => x.UsuarioGrupoAcessoPerfils.Any(g => g.SituacaoID == ESituacao.ATIVO && g.GrupoAcessoPerfil.GrupoAcesso.PessoaJuridicaID == pessoaJuridicaID));
        }

        public void Obter(string cpf, string senha)
        {
            Entidade = repository.Obter(x => x.PessoaFisica.CpfCnpj == cpf && x.Senha == senha);
            ValidarUsuarioAutenticacao();
        }

        public IQueryable<Usuario> ObterTodos()
        {
            return repository.ObterTodos().OrderBy(x => x.PessoaFisica.Nome);
        }

        public IQueryable<Usuario> ObtemUsuariosPorNome(string nome)
        {
            return repository.ObterSomente(x => x.PessoaFisica.Nome.Contains(nome) && x.UsuarioID != 1 && x.SituacaoUsuarioID == ESituacao.ATIVO);
        }

        public override void ConsultarPaginacao()
        {
            PrepararParametrosDaConsulta();

            QtdtItens = ContarPaginacao();
            QtdPaginas = QtdtItens > (int)ELimite.MAXIMO_POR_PAGINA ? QtdtItens / (int)ELimite.MAXIMO_POR_PAGINA : 0;

            if (QtdtItens % (int)ELimite.MAXIMO_POR_PAGINA > 0) QtdPaginas++;

            if (QtdtItens <= 0) return;

            var inicioPesquisa = PaginaAtual > 0 ? (PaginaAtual - 1) * (int)ELimite.MAXIMO_POR_PAGINA : 0;
            Usuarios = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.PessoaFisica.Nome, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<Usuario>();
            predicado = c => true;

            if (!string.IsNullOrEmpty(Entidade.Email))
                predicado = predicado.And(e => e.Email.Contains(Entidade.Email));

            if (Entidade.SituacaoUsuarioID != 0)
                predicado = predicado.And(e => e.SituacaoUsuarioID == Entidade.SituacaoUsuarioID);

            if (!string.IsNullOrEmpty(Entidade.PessoaFisica?.Nome))
                predicado = predicado.And(e => e.PessoaFisica.Nome.Contains(Entidade.PessoaFisica.Nome));

            if (!string.IsNullOrEmpty(Entidade.PessoaFisica?.CpfCnpj))
            {
                Entidade.PessoaFisica.CpfCnpj = Entidade.PessoaFisica.CpfCnpj.RemoveMascara();
                predicado = predicado.And(e => e.PessoaFisica.CpfCnpj.Equals(Entidade.PessoaFisica.CpfCnpj));
            }

            predicado = predicado.And(e => e.UsuarioID != BaseEntity.UsuarioSistemaID);
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        private void ValidarUsuarioAutenticacao()
        {
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("CPF ou senha incorretos.");
                return;
            }

            if (Entidade.SituacaoUsuarioID == ESituacao.CANCELADO)
                AdicionarQuebraDeRegra("Usuário está CANCELADO no sistema. Para mais informações entre em contato com o atendimento.");

            if (Entidade.SituacaoUsuarioID == ESituacao.INATIVO)
                AdicionarQuebraDeRegra("Usuário está INATIVO no sistema. Para mais informações entre em contato com o atendimento.");
        }

        protected override bool EstadoValido()
        {
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Usuário não informado.");
                return false;
            }

            if (Entidade.PessoaID == 0)
            {
                if (string.IsNullOrEmpty(Entidade.PessoaFisica?.CpfCnpj))
                {
                    AdicionarQuebraDeRegra("Informe o CPF da pessoa.");
                    return false;
                }

                if (string.IsNullOrEmpty(Entidade.PessoaFisica?.Nome))
                {
                    AdicionarQuebraDeRegra("Informe o nome da pessoa.");
                    return false;
                }

                if (Entidade.PessoaFisica != null && Entidade.PessoaFisica.DataNascimento == MinValue)
                {
                    AdicionarQuebraDeRegra("Informe a Data de nascimento da pessoa.");
                    return false;
                }
            }

            if (string.IsNullOrEmpty(Entidade.Email) || !Entidade.Email.ValidaEmail())
                AdicionarQuebraDeRegra("Informe um e-mail válido.");

            return EhValido;
        }

        public void InserirUsuarioPelaSolicitacao(int pessoaID)
        {
            var pessoa = pessoaFisicaBusiness.Obter(pessoaID);
            if (pessoa == null)
            {
                AdicionarQuebraDeRegra("Pessoa física informada não possui cadastro no sistema!");
                return;
            }

            Entidade = ObterPorPessoaID(pessoaID) ?? new Usuario
            {
                DataCadastro = Now,
                PessoaID = pessoa.PessoaID,
                Email = pessoa.Email,
                PessoaFisica = new PessoaFisica { CpfCnpj = pessoa.CpfCnpj }
            };

            var grupoAcessoPerfilBusiness = new GrupoAcessoPerfilBusiness();
            GrupoAcessoPerfil grupoAcessoPerfil;

            var profissional = profissionalSistemaBusiness.Obter(pessoaID);

            if (profissional == null)
            {
                Entidade.UsuarioGrupoAcessoPerfils = Entidade.UsuarioGrupoAcessoPerfils ?? new List<UsuarioGrupoAcessoPerfil>();
                if (Entidade.PossuiPerfilAtivo(EGrupoAcesso.EXTERNO, EPerfil.LEIGO)) return;

                grupoAcessoPerfil = grupoAcessoPerfilBusiness.ObterGrupoAcessoPerfilLeigo();
                if (grupoAcessoPerfil == null)
                {
                    AdicionarQuebraDeRegra("Grupo acesso perfil Leigo não encontrado!");
                    return;
                }
            }
            else
            {
                Entidade.UsuarioGrupoAcessoPerfils = Entidade.UsuarioGrupoAcessoPerfils ?? new List<UsuarioGrupoAcessoPerfil>();

                if (Entidade.UsuarioGrupoAcessoPerfils.Any(x => x.GrupoAcessoPerfil.GrupoAcessoID == (int)EGrupoAcesso.EXTERNO && x.GrupoAcessoPerfil.PerfilID == (int)EPerfil.PROFISSIONAL_DO_SISTEMA))
                {
                    if (Entidade.PossuiPerfilAtivo(EGrupoAcesso.EXTERNO, EPerfil.PROFISSIONAL_DO_SISTEMA)) return;

                    if (profissional.EstaInativoPeloMotivo(EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO)) return;

                    Entidade.AtivarUsuarioGrupoAcesso(EGrupoAcesso.EXTERNO, EPerfil.PROFISSIONAL_DO_SISTEMA, UsuarioLogado.UsuarioID);
                    Entidade.CancelarUsuarioGrupoAcesso(EGrupoAcesso.EXTERNO, EPerfil.TÉCNICO, UsuarioLogado.UsuarioID);
                    InsereOuAtualizar();
                    return;
                }

                grupoAcessoPerfil = grupoAcessoPerfilBusiness.ObterGrupoAcessoPerfilDoProfissionalDoSistema();
                if (grupoAcessoPerfil == null)
                {
                    AdicionarQuebraDeRegra("Grupo acesso Profissional do Sistema não encontrado!");
                    return;
                }
            }

            Entidade.AdicionarUsuarioGrupoAcessoPerfil(grupoAcessoPerfil.GrupoAcessoPerfilID, UsuarioLogado.UsuarioID);
            InsereOuAtualizar();
        }

        private void InsereOuAtualizar()
        {
            if (Entidade.UsuarioID == 0)
                Inserir(UsuarioLogado);
            else
            {
                if (Entidade.SituacaoUsuarioID == ESituacao.CANCELADO) Entidade.SituacaoUsuarioID = ESituacao.ATIVO;

                EhValido = repository.Atualizar(Entidade);
            }

            if (EhValido)
                AdicionarMensagemDeSucesso("Acesso atribuído ao usuário com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível dar acesso ao sistema para o usuário!");
        }

        public IQueryable<Usuario> ObterSomente(List<int> usuarios)
        {
            return repository.ObterSomente(u => usuarios.Contains(u.UsuarioID));
        }

        public IEnumerable<Select2> Select2QueryUsuario(Select2Query param)
        {
            var retorno = Enumerable.Empty<Select2>();
            param.q = param.q.RemoveMascara();

            if (!string.IsNullOrWhiteSpace(param.q))
                retorno = repository.ObterSomente(u => u.SituacaoUsuarioID == ESituacao.ATIVO && (u.PessoaFisica.Nome.ToLower().Contains(param.q.ToLower()) || u.PessoaFisica.CpfCnpj.Contains(param.q) || u.Email.ToLower().Contains(param.q.ToLower()))).AsEnumerable().Select(u => new Select2 { id = u.UsuarioID, text = $"{u.PessoaFisica.CpfCnpj.FormatarIeCpfCnpj()} - {u.PessoaFisica.Nome} / E-mail: {u.Email}" });

            return retorno;
        }

        public IEnumerable<Select2> Select2QueryUsuarioParesAvaliacao(Select2Query param)
        {
            var retorno = Enumerable.Empty<Select2>();
            param.q = param.q.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(param.q))
                retorno = repository.ObterSomente(u => u.PessoaFisica.Usuarios.Any() && u.PessoaFisica.PessoasAreas.Any() && (u.PessoaFisica.Nome.ToLower().Contains(param.q.ToLower()) || u.PessoaFisica.CpfCnpj.StartsWith(param.q) || u.PessoaFisica.Email.ToLower().Contains(param.q.ToLower())))
                .AsEnumerable().Select(pa => new Select2 { id = pa.PessoaID, text = $"{pa.PessoaFisica.CpfCnpj.FormatarIeCpfCnpj()} - {pa.PessoaFisica.Nome} / E-mail: {pa.PessoaFisica.Email}" }).Distinct();

            return retorno;
        }

        public IEnumerable<Usuario> UsuariosCadastrarParAvaliacao(EArea? areaID, ECargo? cargoID, string cpfNomeEmail)
        {
            predicado = PredicateBuilder.New<Usuario>();
            predicado = c => true;
            predicado = predicado.And(u => u.PessoaFisica.Usuarios.Any() && u.PessoaFisica.PessoasAreas.Any(pa => pa.DataFinal == null));

            if (!string.IsNullOrWhiteSpace(cpfNomeEmail))
            {
                cpfNomeEmail = cpfNomeEmail.RemoveMascara();
                predicado = predicado.And(u => u.PessoaFisica.Nome.ToLower().Contains(cpfNomeEmail.ToLower()) || u.PessoaFisica.CpfCnpj.StartsWith(cpfNomeEmail) || u.PessoaFisica.Email.ToLower().Contains(cpfNomeEmail.ToLower()));
            }

            if (cargoID.HasValue)
                predicado = predicado.And(u => u.PessoaFisica.PessoasAreas.Any(pa => !pa.DataFinal.HasValue && pa.CargoID == (int)cargoID.Value));

            if (areaID.HasValue)
                predicado = predicado.And(u => u.PessoaFisica.PessoasAreas.Any(pa => !pa.DataFinal.HasValue && pa.AreaID == (int)areaID.Value));

            return repository.ObterSomenteComPredicado(predicado);
        }

        public IQueryable<Usuario> ObterUsuariosQueCadastraramFichaDeVisita()
        {
            return repository.ObterSomente(x => x.FichasVisitaCadastradas.Any()).OrderBy(x => x.PessoaFisica.Nome);
        }

        /// <summary>
        /// Somente usado pelo setor de desenvolvimento
        /// </summary>
        public void RedefinirSenhaDeUsuarioPorFuncionarioDoDTI(bool ehAmbienteDeProducao, string cpf)
        {
            if (ehAmbienteDeProducao || !(UsuarioLogado?.EhFuncionarioDoCrea ?? false)) return;

            if (UsuarioLogado.GrupoPerfilID  != EGrupoPerfil.DTI)
            {
                AdicionarQuebraDeRegra("Usuario não autorizado!");
                return;
            }

            cpf = cpf.RemoveMascara();
            var usuario = ObterPorCpf(cpf);

            if (usuario == null) return;

            usuario.DataAtualizacao = Now;
            usuario.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            usuario.Senha = Util.Md5.Codifique("123456");
            usuario.SituacaoSenhaID = ESituacao.ATIVO;
            usuario.UsuarioLogado = UsuarioLogado;
            usuario.AdicionarSenhaNoHistorico(UsuarioLogado.UsuarioID);

            ConfigurarValidadeSenha(usuario);
            if (!EhValido) return;

            var usuarioGrupoAcessoPerfil = usuario.UsuarioGrupoAcessoPerfils.LastOrDefault(ugap => ugap.GrupoAcessoPerfil.PerfilID == (int)EPerfil.PROFISSIONAL_DO_SISTEMA);
            usuarioGrupoAcessoPerfil?.Ativar(UsuarioLogado.UsuarioID);

            if (repository.Atualizar(usuario))
                AdicionarMensagemDeSucesso("Senha alterada com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível alterar a senha!");
        }

        protected void ConfigurarValidadeSenha(Usuario usuario)
        {
            usuario.ConfigurarValidadeSenha(configuracaoSistemaRepository.ObterConfiguracaoAtiva());
            if (usuario.EhValido) return;

            AdicionarQuebrasDeRegra(usuario.ObterMensagens());
        }
    }
}