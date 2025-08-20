namespace Business.Logic.Cadastro
{
    using Application.Interfaces.Modules.Cadastro;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;
    using prof = Domain.Logic.Entities.Cadastro.PF.Profissional;

    public class PessoaFisicaBusiness : PessoaBusiness
    {
        protected readonly IPessoaFisicaRepository PessoaFisicaRepository;

        public PessoaFisicaBusiness()
        {
            PessoaFisicaRepository = new PessoaFisicaRepository();
        }

        public PessoaFisica Obter(string cpf)
        {
            if (!Funcoes.ValidarCpfCnpj(cpf)) return null;

            cpf = cpf.RemoveMascara();
            return PessoaFisicaRepository.Obter(x => x.CpfCnpj == cpf);
        }

        public void Editar(IPessoaApplication pessoaApp)
        {
            using (var transacao = new TransactionScope())
            {
                var pessoaBD = PessoaFisicaRepository.Obter(x => x.PessoaID == Entidade.PessoaID);
                if (pessoaBD == null)
                {
                    AdicionarQuebraDeRegra("Pessoa não encontrada!");
                    transacao.Dispose();
                    return;
                }

                pessoaBD.Editar((PessoaFisica)Entidade, UsuarioLogado.UsuarioID);
                if (pessoaBD is prof.ProfissionalSistema)
                {
                    var registroBusiness = new RegistroPessoaFisicaBusiness { Entidade = pessoaBD };
                    EhValido = registroBusiness.ValidarPessoa();

                    if (!EhValido)
                    {
                        AdicionarMensagens(registroBusiness.ObterMensagens());
                        transacao.Dispose();
                        return;
                    }
                }
                else if (!ValidarPessoaFisica(pessoaBD)) return;

                if (Entidade.Email != pessoaBD.Email)
                {
                    pessoaApp.GerarLogEmail(pessoaBD, Entidade.Email, UsuarioLogado);
                    AdicionarMensagens(pessoaApp.Entidade.ObterMensagens());
                    if (!pessoaApp.Entidade.EhValido)
                    {
                        EhValido = false;
                        transacao.Dispose();
                        return;
                    }
                }

                pessoaBD.UsuarioLogado = UsuarioLogado;
                pessoaBD.Ativar(UsuarioLogado.UsuarioID);
                EhValido = PessoaFisicaRepository.Atualizar(pessoaBD);

                if (EhValido)
                {
                    AdicionarMensagem("Pessoa física atualizada com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                {
                    AdicionarQuebraDeRegra("Não foi possível atualizar a pessoa física!");
                    transacao.Dispose();
                }
            }
        }

        public void EditarMeusDados(IPessoaApplication pessoaApp)
        {
            ValidarEmail();
            ValidarEndereco();
            ValidarTelefone();
            if (!EhValido) return;

            var pessoaBD = PessoaFisicaRepository.Obter(x => x.PessoaID == Entidade.PessoaID);
            if (pessoaBD == null)
            {
                AdicionarQuebraDeRegra("Pessoa não encontrada!");
                return;
            }

            if (Entidade.Email != pessoaBD.Email)
            {
                pessoaApp.GerarLogEmail(pessoaBD, Entidade.Email, UsuarioLogado);
                AdicionarMensagens(pessoaApp.Entidade.ObterMensagens());
                if (!pessoaApp.Entidade.EhValido)
                {
                    EhValido = false;
                    return;
                }
            }

            if (!pessoaBD.AdicionarExcluirEnderecos(Entidade, UsuarioLogado.UsuarioID))
            {
                AdicionarMensagens(pessoaBD.ObterMensagens());
                EhValido = false;
                return;
            }

            if (!pessoaBD.AdicionarExcluirTelefones(Entidade, UsuarioLogado.UsuarioID))
            {
                AdicionarMensagens(pessoaBD.ObterMensagens());
                EhValido = false;
                return;
            }

            //TODO atualizar somente após a confirmação
            //pessoaBD.Email = Entidade.Email;

            pessoaBD.UsuarioLogado = UsuarioLogado;
            pessoaBD.ConfigurarCamposAtualizacao(UsuarioLogado.UsuarioID);
            EhValido = PessoaFisicaRepository.Atualizar(pessoaBD);

            if (EhValido)
                AdicionarMensagem("Seu cadastro foi atualizado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível atualizar o seu cadastro!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void Ativar()
        {
            Entidade = Obter(Entidade.PessoaID);
            if (Entidade == null)
            {
                AdicionarMensagem("Pessoa não encontrada.", ETipoMensagem.AVISO);
                return;
            }

            if (Entidade.SituacaoValorID == ESituacaoPessoa.ATIVO) return;

            Entidade.Ativar(UsuarioLogado.UsuarioID);
            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Pessoa ativa com sucesso.", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possivel ativar a pessoa.", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public IQueryable<PessoaFisica> ObterFiscaisQuePreencheramFichaDeVisita()
        {
            return PessoaFisicaRepository.ObterSomente(x => x.FichasDeVisitasFiscalizadas.Any()).OrderBy(u => u.Nome);
        }

        public IQueryable<PessoaFisica> ObterFiscaisQueApontaramDenuncias()
        {
            return PessoaFisicaRepository.ObterSomente(x => x.Denuncias.Any()).OrderBy(u => u.Nome);
        }

        public override IQueryable<Pessoa> ObterTodos()
        {
            return PessoaFisicaRepository.ObterTodos();
        }

        public bool ValidarPessoaFisica()
        {
            return ValidarPessoaFisica((PessoaFisica)Entidade);
        }

        public bool ValidarPessoaFisica(PessoaFisica pessoaFisica)
        {
            var pessoa = pessoaFisica;
            if (string.IsNullOrEmpty(pessoa.CpfCnpj) || !pessoa.CpfCnpj.ValidarCPF())
            {
                AdicionarMensagem("O CPF não foi informado ou está incorreto!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (string.IsNullOrEmpty(pessoa.Nome))
            {
                AdicionarMensagem("Informe o nome completo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            ValidarEmail();

            if (string.IsNullOrEmpty(pessoa.RG))
            {
                AdicionarMensagem("Informe o RG!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (pessoa.OrgaoEmissorID == null || pessoa.OrgaoEmissorID == 0)
            {
                AdicionarMensagem("Informe o orgão emissor do RG!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (pessoa.UFRG == null || pessoa.UFRG == 0)
            {
                AdicionarMensagem("Informe a UF do RG!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (pessoa.DataNascimento == null || pessoa.DataNascimento == new DateTime())
            {
                AdicionarMensagem("Informe a data de nascimento!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            else if (pessoa.DataNascimento.Value >= Today)
            {
                AdicionarMensagem("A data de nascimento não pode ser superior a data atual!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            ValidarTelefone();
            ValidarEndereco();

            return EhValido;
        }
    }
}