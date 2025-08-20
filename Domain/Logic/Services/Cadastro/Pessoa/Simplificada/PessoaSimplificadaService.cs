namespace Domain.Logic.Services.Cadastro.Pessoa.Simplificada
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Autenticacao.GovBr;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Cadastro.PF;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using Interfaces.Service.Modules.Autenticacao;
    using Interfaces.Service.Modules.Cadastro;
    using System.Transactions;

    public partial class PessoaSimplificadaService : BaseService<Pessoa>, IPessoaSimplificadaService
    {
        private readonly IPessoaRepository repository;
        private readonly IPessoaFisicaRepository pessoaFisicaRepository;
        private readonly IUsuarioService usuarioService;
        private readonly IPessoaService pessoaService;

        public PessoaSimplificadaService(IPessoaRepository repository, IUsuarioService usuarioService, IPessoaFisicaRepository pessoaFisicaRepository, IPessoaService pessoaService)
            : base(repository)
        {
            this.repository = repository;
            this.usuarioService = usuarioService;
            this.pessoaFisicaRepository = pessoaFisicaRepository;
            this.pessoaService = pessoaService;
        }

        public bool ExistePessoa(string cpfCnpj)
        {
            return repository.ExistePessoaCadastradaComCpfOuCnpj(cpfCnpj);
        }

        public PessoaFisica NovaPF(PessoaFisica pessoaFisica, bool novoUsuario, UsuarioLogado usuarioLogado)
        {
            if (pessoaFisica == null)
            {
                pessoaFisica = new PessoaFisica();
                pessoaFisica.AdicionarQuebraDeRegra("Pessoa não informada!");
                return pessoaFisica;
            }

            ConfigurarEValidarPF(pessoaFisica, usuarioLogado);

            if (!pessoaFisica.EhValido) return pessoaFisica;

            using (var transacao = new TransactionScope())
            {
                if (repository.Inserir(pessoaFisica))
                {
                    if (novoUsuario)
                    {
                        var usuario = usuarioService.NovoUsuarioLeigo(pessoaFisica.PessoaID, EOrigemCadastro.ECrea, usuarioLogado);
                        pessoaFisica.EhValido = usuario.EhValido;
                        pessoaFisica.AdicionarMensagens(usuario.ObterMensagens());
                    }
                }
                else
                    pessoaFisica.EhValido = false;

                if (pessoaFisica.EhValido)
                {
                    pessoaFisica.AdicionarMensagem($"{pessoaFisica.Nome}  cadastrado(a) com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                {
                    pessoaFisica.AdicionarQuebraDeRegra($"Não foi possível cadastrar o(a) {pessoaFisica.Nome}!");
                    transacao.Dispose();
                }
            }

            return pessoaFisica;
        }

        public PessoaFisica NovaPF(PessoaFisica pessoaFisica, string senhaUsuarioGovBr, UsuarioLogado usuarioLogado)
        {
            if (pessoaFisica == null)
            {
                pessoaFisica = new PessoaFisica();
                pessoaFisica.AdicionarQuebraDeRegra("Pessoa não informada!");
                return pessoaFisica;
            }

            ConfigurarEValidarPF(pessoaFisica, usuarioLogado);

            if (!pessoaFisica.EhValido) return pessoaFisica;

            using (var transacao = new TransactionScope())
            {
                if (repository.Inserir(pessoaFisica))
                {
                    var usuario = usuarioService.NovoUsuarioLeigo(pessoaFisica.PessoaID, EOrigemCadastro.GovBr, usuarioLogado);
                    usuario     = usuarioService.AlterarSenha(usuario.NovaSenhaGerada, senhaUsuarioGovBr, usuario.UsuarioID);
                    pessoaFisica.EhValido = usuario.EhValido;

                    pessoaFisica.AdicionarMensagens(usuario.ObterMensagens());
                }
                else
                    pessoaFisica.EhValido = false;

                if (pessoaFisica.EhValido)
                {
                    pessoaFisica.AdicionarMensagem($"{pessoaFisica.Nome}  cadastrado(a) com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                {
                    pessoaFisica.AdicionarQuebraDeRegra($"Não foi possível cadastrar o(a) {pessoaFisica.Nome}!");
                    transacao.Dispose();
                }
            }
            return pessoaFisica;
        }

        private void ConfigurarEValidarPF(PessoaFisica pessoaFisica, UsuarioLogado usuarioLogado)
        {
            pessoaFisica.ConfigurarParaInserirSimplificado(usuarioLogado.UsuarioID);

            if (repository.ExistePessoaCadastradaComCpfOuCnpj(pessoaFisica.Cpf))
                pessoaFisica.AdicionarQuebraDeRegra($"O CPF {pessoaFisica.Cpf.FormatarCPF()} já está cadastrado!");

            ValidarEmailExistentePessoaFisica(pessoaFisica);

            pessoaFisica.ValidarPessoaFisicaSimplificada();
        }

        public PessoaFisica ObterPFParaEdicao(int pessoaID)
        {
            var pessoaFisica = pessoaFisicaRepository.ObterPorID(pessoaID);

            if (pessoaFisica != null) return pessoaFisica;


            pessoaFisica = new PessoaFisica();
            pessoaFisica.AdicionarQuebraDeRegra("Pessoa não encontrada!");

            return pessoaFisica;

        }

        private bool ValidarEmailExistentePessoaFisica(PessoaFisica pessoaFisica)
        {
            if (string.IsNullOrEmpty(pessoaFisica.Email)) return true;

            var pessoaFisicaPorEmail = pessoaFisicaRepository.ObterPorEmail(pessoaFisica.Email, pessoaFisica.PessoaID);
            if (pessoaFisicaPorEmail == null) return true;

            pessoaFisica.AdicionarQuebraDeRegra($"O e-mail {pessoaFisica.Email} está sendo utilizado por {pessoaFisicaPorEmail.Nome}!");
            return pessoaFisica.EhValido;
        }

        public PessoaFisica EditarPF(PessoaFisica pessoaFisica, bool novoUsuario, UsuarioLogado usuarioLogado)
        {
            if (pessoaFisica == null || pessoaFisica.PessoaID <= 0)
            {
                pessoaFisica = new PessoaFisica();
                pessoaFisica.AdicionarQuebraDeRegra("Pessoa não informada!");
                return pessoaFisica;
            }

            var pessoaPFBd = ObterPFParaEdicao(pessoaFisica.PessoaID);

            if (!pessoaPFBd.EhValido) return pessoaPFBd;

            if (!ValidarEmailExistentePessoaFisica(pessoaFisica)) return pessoaFisica;

            pessoaPFBd.EditarPessoaSimplificada(pessoaFisica, usuarioLogado.UsuarioID);

            if (!pessoaPFBd.EhValido) return pessoaPFBd;

            using (var transacao = new TransactionScope())
            {
                pessoaPFBd.ValidarEdicaoPessoaSimplificada();

                if (!pessoaPFBd.EhValido) return pessoaPFBd;
                //Auditoria
                pessoaPFBd.UsuarioLogado = usuarioLogado;

                pessoaPFBd.EhValido = pessoaFisicaRepository.Atualizar(pessoaPFBd);

                GerarLogEmail(pessoaPFBd, usuarioLogado);

                if (novoUsuario && pessoaPFBd.EhValido)
                    GerarUsuarioLeigo(pessoaPFBd, usuarioLogado);

                if (pessoaPFBd.EhValido)
                {
                    pessoaPFBd.AdicionarMensagem($"O cadastro da pessoa {pessoaPFBd.Nome} foi atualizado com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                {
                    pessoaPFBd.AdicionarQuebraDeRegra($"Não foi possível atualizar o cadastro da pessoa {pessoaPFBd.Nome}!");
                    transacao.Dispose();
                }
            }

            return pessoaPFBd;
        }

        private void GerarUsuarioLeigo(PessoaFisica pessoaPFBd, UsuarioLogado usuarioLogado)
        {
            if (!pessoaPFBd.EhProfissionalDoSistemaConfeaCrea())
            {
                var usuario = usuarioService.NovoUsuarioLeigo(pessoaPFBd.PessoaID, EOrigemCadastro.ECrea, usuarioLogado);
                pessoaPFBd.EhValido = usuario.EhValido;
                pessoaPFBd.AdicionarMensagens(usuario.ObterMensagens());
            }
            else
            {
                pessoaPFBd.AdicionarMensagem($"O cadastro do usuário do Profissional do sistema {pessoaPFBd.Nome} deve ser feito na (Manutenção de Profissional do Sistema)!", ETipoMensagem.INFORMATIVO);
            }
        }

        private void GerarLogEmail(PessoaFisica pessoaPFBd, UsuarioLogado usuarioLogado)
        {
            if (!pessoaPFBd.EnviarEmailConfirmacao()) return;

            var pessoa = pessoaService.GerarLogEmail(pessoaPFBd, pessoaPFBd.NovoEmail, usuarioLogado);

            if (pessoa.EhValido) return;

            pessoaPFBd.AdicionarMensagens(pessoa.ObterMensagens());
            pessoaPFBd.EhValido = false;
        }

        public PessoaFisica ValidarCpfParaCadastro(string cpf)
        {
            var pessoaFisica = new PessoaFisica();
            cpf = cpf.RemoveMascara();

            if (string.IsNullOrEmpty(cpf))
            {
                pessoaFisica.AdicionarQuebraDeRegra("CPF não foi informado!");
                return pessoaFisica;
            }

            if (!cpf.ValidarCPF())
            {
                pessoaFisica.AdicionarQuebraDeRegra($"O CPF {cpf} não é valido!");
                return pessoaFisica;
            }

            if (repository.ExistePessoaCadastradaComCpfOuCnpj(cpf))
                pessoaFisica.AdicionarQuebraDeRegra($"O CPF {cpf.FormatarCPF()} já foi cadastrado!");

            return pessoaFisica;
        }
    }
}