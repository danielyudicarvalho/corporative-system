namespace Domain.Logic.Services.Cadastro.Pessoa.Simplificada
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Cadastro.PJ;
    using System.Linq;

    public partial class PessoaSimplificadaService
    {
        public PessoaJuridica VerificaSeCnpjEstaValidoOuSeExistePessoaComCnpj(string cnpj)
        {
            var pessoaJuridica = new PessoaJuridica();
            cnpj = cnpj.RemoveMascara();
            if (!cnpj.ValidarCnpj())
            {
                pessoaJuridica.AdicionarQuebraDeRegra($"CNPJ {cnpj.FormatarCNPJ()} inválido!");
                return pessoaJuridica;
            }

            if (!repository.ExistePessoaCadastradaComCpfOuCnpj(cnpj)) return pessoaJuridica;

            pessoaJuridica.AdicionarQuebraDeRegra($"Já existe uma Pessoa Jurídica com o CNPJ {cnpj.FormatarCNPJ()}!");
            return pessoaJuridica;
        }

        public PessoaJuridica NovaPJ(PessoaJuridica pessoaJuridica, UsuarioLogado usuarioLogado)
        {
            pessoaJuridica = EstadoValidoCadastroSimplificado(pessoaJuridica, usuarioLogado.UsuarioID);
            if (!pessoaJuridica.EhValido) return pessoaJuridica;

            pessoaJuridica.EhValido = repository.Inserir(pessoaJuridica);
            pessoaJuridica.AdicionarMensagem(pessoaJuridica.EhValido ? "Pessoa Jurídica cadastrada com sucesso!" : "Não foi possível cadastrar a Pessoa Jurídica!", pessoaJuridica.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return pessoaJuridica;
        }

        public PessoaJuridica ObterPJParaEditar(int pessoaID)
        {
            var pessoa = repository.ObterPorID(pessoaID);
            if (pessoa is PessoaJuridica pessoaJuridica) return pessoaJuridica;

            pessoaJuridica = new PessoaJuridica();
            pessoaJuridica.AdicionarQuebraDeRegra("Não foi possível obter a Pessoa Jurídica!");
            return pessoaJuridica;
        }

        public PessoaJuridica EditarPJ(PessoaJuridica pessoaJuridica, UsuarioLogado usuarioLogado)
        {
            var pessoaJuridicaBD = ObterPJParaEditar(pessoaJuridica.PessoaID);
            if (!pessoaJuridicaBD.EhValido) return pessoaJuridicaBD;

            pessoaJuridica = EstadoValidoEditarSimplificado(pessoaJuridica);
            if (!pessoaJuridica.EhValido) return pessoaJuridica;

            pessoaJuridicaBD.EditarPessoaSimplificada(pessoaJuridica, usuarioLogado.UsuarioID);
            if (!pessoaJuridicaBD.EhValido) return pessoaJuridicaBD;

            pessoaJuridicaBD.EstadoValidoEditarSimplificado();
            if (!pessoaJuridicaBD.EhValido) return pessoaJuridicaBD;

            //Auditoria
            pessoaJuridicaBD.UsuarioLogado = usuarioLogado;
            if (repository.Atualizar(pessoaJuridicaBD))
                pessoaJuridicaBD.AdicionarMensagem("Pessoa Jurídica atualizada com sucesso!", ETipoMensagem.SUCESSO);
            else
                pessoaJuridicaBD.AdicionarQuebraDeRegra("Não foi possível atualizar a Pessoa Jurídica!");

            return pessoaJuridicaBD;
        }

        private PessoaJuridica EstadoValidoCadastroSimplificado(PessoaJuridica pessoaJuridica, int usuarioID)
        {
            if (pessoaJuridica == null)
            {
                pessoaJuridica = new PessoaJuridica();
                pessoaJuridica.AdicionarQuebraDeRegra("Obrigatório informar a Pessoa Jurídica!");
                return pessoaJuridica;
            }

            pessoaJuridica.ConfigurarPJParaInserirSimplificado(usuarioID);
            pessoaJuridica.EstadoValidoCadastroSimplificado();
            if (!pessoaJuridica.EhValido) return pessoaJuridica;

            if (!string.IsNullOrWhiteSpace(pessoaJuridica.Email))
            {
                var pessoa = repository.ObterPorEmail(pessoaJuridica.Email, pessoaJuridica.PessoaID);
                if (pessoa != null)
                {
                    pessoaJuridica.AdicionarQuebraDeRegra($"O e-mail {pessoaJuridica.Email} está sendo utilizado por {pessoa.Nome}!");
                    return pessoaJuridica;
                }
            }

            if (pessoaJuridica.Telefones.Any())
            {
                foreach (var telefone in pessoaJuridica.Telefones)
                {
                    if (telefone.EstadoValido()) continue;

                    pessoaJuridica.AdicionarMensagens(telefone.ObterMensagens());
                    pessoaJuridica.EhValido = false;
                }
            }

            var validarCnpj = VerificaSeCnpjEstaValidoOuSeExistePessoaComCnpj(pessoaJuridica.CpfCnpj);
            if (validarCnpj.EhValido) return pessoaJuridica;

            pessoaJuridica.EhValido = false;
            pessoaJuridica.AdicionarMensagens(validarCnpj.ObterMensagens());
            return pessoaJuridica;
        }
        private PessoaJuridica EstadoValidoEditarSimplificado(PessoaJuridica pessoaJuridica)
        {
            if (pessoaJuridica == null)
            {
                pessoaJuridica = new PessoaJuridica();
                pessoaJuridica.AdicionarQuebraDeRegra("Obrigatório informar a Pessoa Jurídica!");
                return pessoaJuridica;
            }

            if (string.IsNullOrWhiteSpace(pessoaJuridica.Email)) return pessoaJuridica;

            var pessoa = repository.ObterPorEmail(pessoaJuridica.Email, pessoaJuridica.PessoaID);
            if (pessoa == null) return pessoaJuridica;

            pessoaJuridica.AdicionarQuebraDeRegra($"O e-mail {pessoaJuridica.Email} está sendo utilizado por {pessoa.Nome}!");
            return pessoaJuridica;
        }
    }
}