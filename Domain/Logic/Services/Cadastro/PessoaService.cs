namespace Domain.Logic.Services.Cadastro
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Financeiro;
    using Interfaces.Infra.Architecture;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.Cadastro;
    using System.Linq;
    using static System.DateTime;

    public class PessoaService : BaseService<Entities.Cadastro.Pessoa>, IPessoaService
    {

        private readonly IPessoaFisicaRepository _pessoaFisicaRepository;
        private readonly IEnviarEmail _enviarEmail;
        private readonly IPessoaLogEmailRepository _pessoaLogEmailRepository;
        private readonly IBancoRepository _bancoRepository;

        public PessoaService(IPessoaRepository repository, IEnviarEmail enviarEmail, IPessoaLogEmailRepository pessoaLogEmailRepository, IBancoRepository bancoRepository,
            IPessoaFisicaRepository pessoaFisicaRepository) : base(repository)
        {
            _enviarEmail = enviarEmail;
            _pessoaLogEmailRepository = pessoaLogEmailRepository;
            _bancoRepository = bancoRepository;
            _pessoaFisicaRepository = pessoaFisicaRepository;
        }

        public Entities.Cadastro.Pessoa GerarLogEmail(Entities.Cadastro.Pessoa pessoa, string novoEmail, UsuarioLogado usuarioLogado)
        {
            ValidarGeracaoDeLogEmail(pessoa, novoEmail);
            if (!pessoa.EhValido) return pessoa;

            pessoa.GerarNovoLogDeEmail(novoEmail, usuarioLogado.UsuarioID);

            if (pessoa.EhValido) pessoa.EhValido = _repository.Atualizar(pessoa);

            if (pessoa.EhValido)
            {
                _enviarEmail.TrocaEmail(novoEmail, $"Pessoa/ConfirmarTrocaEmail?chave={pessoa.LogEmails.LastOrDefault()?.Chave}");
                if (!_enviarEmail.EhValido)
                {
                    pessoa.EhValido = false;
                    pessoa.AdicionarMensagens(_enviarEmail.ObterMensagens());
                }
            }

            if (pessoa.EhValido)
                pessoa.AdicionarMensagemDeSucesso($"Um e-mail de confirmação foi enviado para {novoEmail} para a troca do e-mail!");
            else
                pessoa.AdicionarQuebraDeRegra("Não foi possível realizar a troca de e-mail!");

            return pessoa;
        }

        public PessoaLogEmail ConfirmarTrocaEmail(string chave)
        {
            var pessoaLogEmail = _pessoaLogEmailRepository.ObterPorChave(chave);
            if (pessoaLogEmail == null)
            {
                pessoaLogEmail = new PessoaLogEmail();
                pessoaLogEmail.AdicionarQuebraDeRegra("Não foi possível ativar o e-mail!");
            }
            else
            {
                if (pessoaLogEmail.SituacaoEmailValorID != ESituacaoEmail.PENDENTE)
                {
                    pessoaLogEmail.EhValido = false;
                    pessoaLogEmail.AdicionarMensagem($"Este link foi {pessoaLogEmail.SituacaoEmailValorID.Descricao()}!", ETipoMensagem.INFORMATIVO);
                    return pessoaLogEmail;
                }

                pessoaLogEmail.Pessoa.Email = pessoaLogEmail.EmailNovo;
                pessoaLogEmail.SituacaoEmailValorID = ESituacaoEmail.ATIVO;
                pessoaLogEmail.DataConfirmacao = Now;

                if (pessoaLogEmail.Pessoa is Entities.Cadastro.PF.PessoaFisica pessoaFisica && pessoaFisica.Usuarios.Any())
                    pessoaFisica.Usuarios.First().Email = pessoaLogEmail.EmailNovo;

                pessoaLogEmail.EhValido = _pessoaLogEmailRepository.Atualizar(pessoaLogEmail);
                if (pessoaLogEmail.EhValido)
                    pessoaLogEmail.AdicionarMensagemDeSucesso($"Troca realizada com sucesso, seu novo e-mail é {pessoaLogEmail.EmailNovo} para acessar o e-Crea!");
                else
                    pessoaLogEmail.AdicionarQuebraDeRegra($"Não foi possível realizar a troca para o e-mail {pessoaLogEmail.EmailNovo}!");
            }

            return pessoaLogEmail;
        }

        public Entities.Cadastro.Pessoa ObterPorID(int pessoaID)
        {
            var pessoa = _repository.ObterPorID(pessoaID);
            if (pessoa != null) return pessoa;

            pessoa = new Entities.Cadastro.Pessoa();
            pessoa.AdicionarQuebraDeRegra("Não foi possível obter a pessoa!");
            return pessoa;
        }

        public Entities.Cadastro.Pessoa CancelarContaBancaria(int pessoaID, int contaBancariaID, UsuarioLogado usuarioLogado)
        {
            var pessoa = ObterPorID(pessoaID);
            if (!pessoa.EhValido) return pessoa;

            pessoa.CancelarContaBancaria(contaBancariaID, usuarioLogado.UsuarioID);
            if (!pessoa.EhValido) return pessoa;

            if (_repository.Atualizar(pessoa))
                pessoa.AdicionarMensagemDeSucesso("Conta bancária cancelada com sucesso!");
            else
                pessoa.AdicionarQuebraDeRegra("Não foi possível cancelar a conta bancária!");

            return pessoa;
        }

        public Entities.Cadastro.Pessoa AdicionarContaBancaria(ContaBancaria contaBancaria, UsuarioLogado usuarioLogado)
        {
            var pessoa = ObterPorID(contaBancaria.PessoaID);
            if (!pessoa.EhValido) return pessoa;

            contaBancaria.Banco = _bancoRepository.ObterPorID(contaBancaria.BancoID);
            pessoa.AdicionarContaBancaria(contaBancaria, usuarioLogado.UsuarioID);
            if (!pessoa.EhValido) return pessoa;

            if (_repository.Atualizar(pessoa))
                pessoa.AdicionarMensagemDeSucesso("Conta bancária adicionada com sucesso!");
            else
                pessoa.AdicionarQuebraDeRegra("Não foi possível adicionar a conta bancária!");

            return pessoa;
        }

        public Entities.Cadastro.Pessoa CancelarChavePix(int pessoaID, string chave, UsuarioLogado usuarioLogado)
        {
            var pessoa = ObterPorID(pessoaID);
            if (!pessoa.EhValido) return pessoa;

            pessoa.CancelarChavePix(chave, usuarioLogado.UsuarioID);
            if (!pessoa.EhValido) return pessoa;

            if (_repository.Atualizar(pessoa))
                pessoa.AdicionarMensagemDeSucesso($"Chave pix {chave} cancelada com sucesso!");
            else
                pessoa.AdicionarQuebraDeRegra($"Não foi possível cancelar a chave pix {chave}!");

            return pessoa;
        }

        public Entities.Cadastro.Pessoa AdicionarChavePix(ChavePix chavePixTela, UsuarioLogado usuarioLogado)
        {
            var pessoa = ObterPorID(chavePixTela.PessoaID);
            if (!pessoa.EhValido) return pessoa;

            pessoa.AdicionarChavePix(chavePixTela, usuarioLogado.UsuarioID);
            if (!pessoa.EhValido) return pessoa;

            if (_repository.Atualizar(pessoa))
                pessoa.AdicionarMensagemDeSucesso($"Chave pix {chavePixTela.Chave} adicionada com sucesso!");
            else
                pessoa.AdicionarQuebraDeRegra($"Não foi possível adicionar a chave pix {chavePixTela.Chave}!");

            return pessoa;
        }

        private void ValidarGeracaoDeLogEmail(Entities.Cadastro.Pessoa pessoa, string novoEmail)
        {
            if (pessoa == null || pessoa.PessoaID == 0)
            {
                pessoa = pessoa ?? new Entities.Cadastro.Pessoa();
                pessoa.AdicionarQuebraDeRegra("Informe a pessoa!");
                return;
            }

            if (!novoEmail.ValidaEmail())
            {
                pessoa.AdicionarQuebraDeRegra($"O e-mail {novoEmail} está inválido!");
                return;
            }

            var pessoaFisica = _pessoaFisicaRepository.ObterPorEmail(novoEmail, pessoa.PessoaID);
            if (pessoaFisica == null) return;

            pessoa.AdicionarQuebraDeRegra($"O e-mail {novoEmail} está sendo utilizado pelo usuário {pessoaFisica.Nome}!");
        }
    }
}