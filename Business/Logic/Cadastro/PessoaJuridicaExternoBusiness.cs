namespace Business.Logic.Cadastro
{
    using Autenticacao;
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Autenticacao;
    using System;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public class PessoaJuridicaExternoBusiness : PessoaJuridicaBusiness
    {
        protected UsuarioEmpresaBusiness usuarioEmpresaBusiness;
        public Usuario UsuarioNovoParaEnviarSenhaPorEmail;
        public string MensagemCadastroExternoJafoiConcluido => mensagemCadastroExternoJafoiConcluido;
        private const string mensagemCadastroExternoJafoiConcluido = @"Empresa não pode ser mais editada nesse cadastro externo, pois o usuário foi criado com SUCESSO! Caso ainda não possua senha de acesso, recupere a senha na página de login para ter acesso as funcionalidades e atualização cadastral!";

        public void ValidarRegistro(string cnpj)
        {
            cnpj = cnpj.RemoveMascara();

            if (cnpj == null || cnpj.Equals("99999999999") || !Funcoes.ValidarCNPJ(cnpj))
            {
                AdicionarMensagem("CNPJ inválido", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            var pessoa = ObterPorCNPJ(cnpj);
            if (pessoa == null) return;

            if (pessoa.SituacaoValorID != ESituacaoPessoa.PRÉ_CADASTRO) //  213
            {
                AdicionarMensagem(MensagemCadastroExternoJafoiConcluido, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            EhValido = true;
        }

        public void SalvarPasso1Externo()
        {
            try
            {
                validarPasso1 = true;
                validarPasso2 = false;
                Entidade.ConfiguraPropriedadeEhMatriz();

                if (Entidade.PessoaID == 0)
                    Inserir(UsuarioSistemaID);
                else
                    Editar();
            }
            catch (Exception ex)
            {
                AdicionarMensagem("Não foi possível salvar a Pessoa Jurídica!", ETipoMensagem.ERRO);
                EhValido = false;
                new NLogLogger().Error(ex);
            }
        }

        public void InserirMatrizParcial()
        {
            validarPasso1 = true;
            validarPasso2 = false;

            Entidade.ConfigurarParaInsercao(UsuarioSistemaID);

            if (!EstadoValido()) return;

            if (repository.Inserir(Entidade))
            {
                AdicionarMensagem("MATRIZ cadastrada com sucesso! Agora você já pode começar a cadastrar a FILIAL!", ETipoMensagem.SUCESSO);
                EhValido = true;
            }
            else
            {
                AdicionarMensagem("Não foi possível cadastrar a Matriz!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void SalvarPasso2Externo()
        {
            try
            {
                if (Entidade == null || Entidade.PessoaID == 0)
                {
                    AdicionarMensagem("Informe a Pessoa Jurídica!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                    return;
                }

                var pessoaJuridicaBD = Obter(Entidade.PessoaID);
                if (pessoaJuridicaBD.SituacaoValorID != ESituacaoPessoa.PRÉ_CADASTRO)
                {
                    AdicionarMensagem(MensagemCadastroExternoJafoiConcluido, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                    return;
                }

                Entidade.SituacaoValorID = pessoaJuridicaBD.SituacaoValorID;
                Entidade.Nome = pessoaJuridicaBD.Nome;
                Entidade.RazaoSocial = pessoaJuridicaBD.RazaoSocial;
                Entidade.PossuiEngenhariaOuAgronomiaNaRazaoSocial = pessoaJuridicaBD.PossuiEngenhariaOuAgronomiaNaRazaoSocial;
                Entidade.Email = pessoaJuridicaBD.Email;
                Entidade.InscricaoMunicipal = pessoaJuridicaBD.InscricaoMunicipal;
                Entidade.InscricaoEstadual = pessoaJuridicaBD.InscricaoEstadual;
                Entidade.TipoEmpresaValorID = pessoaJuridicaBD.TipoEmpresaValorID;
                Entidade.CapitalSocial = pessoaJuridicaBD.CapitalSocial;
                Entidade.DataAbertura = pessoaJuridicaBD.DataAbertura;
                Entidade.DataFechamento = pessoaJuridicaBD.DataFechamento;

                pessoaJuridicaBD.AtualizarDadosPasso2(Entidade, UsuarioSistemaID);
                if (!pessoaJuridicaBD.EhValido)
                {
                    AdicionarMensagens(pessoaJuridicaBD.ObterMensagens());
                    EhValido = false;
                    return;
                }

                Entidade = pessoaJuridicaBD;
                validarPasso1 = false;
                validarPasso2 = true;
                if (!EstadoValido()) return;

                pessoaJuridicaBD.DataAtualizacao = Now;
                pessoaJuridicaBD.UsuarioAtualizacaoID = UsuarioSistemaID;
                if (repository.Atualizar(pessoaJuridicaBD))
                {
                    AdicionarMensagem("Pessoa Jurídica atualizada com sucesso!", ETipoMensagem.SUCESSO);
                    EhValido = true;
                }
                else
                {
                    AdicionarMensagem("Não foi possível atualizar a Pessoa Jurídica!", ETipoMensagem.ERRO);
                    EhValido = false;
                }

            }
            catch (Exception ex)
            {
                AdicionarMensagem("Não foi possível salvar a Pessoa Jurídica!", ETipoMensagem.ERRO);
                EhValido = false;
                new NLogLogger().Error(ex);
            }
        }

        public void ConcluirCadastroExterno(string usuarioCpf, string usuarioNome, string usuarioEmail)
        {
            UsuarioNovoParaEnviarSenhaPorEmail = null;

            if (Entidade == null || Entidade.PessoaID == 0)
            {
                AdicionarMensagem("Informe a Pessoa Jurídica!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            validarPasso1 = true;
            validarPasso2 = true;
            if (!EstadoValido()) return;

            using (var transacao = new TransactionScope())
            {
                usuarioEmpresaBusiness = new UsuarioEmpresaBusiness();
                usuarioEmpresaBusiness.InsereUsuarioEGrupo(Entidade.PessoaID, usuarioCpf, usuarioNome, usuarioEmail);
                if (!usuarioEmpresaBusiness.EhValido)
                {
                    AdicionarMensagens(usuarioEmpresaBusiness.ObterMensagens());
                    EhValido = false;
                    return;
                }

                Entidade.SituacaoValorID = ESituacaoPessoa.PENDENTE;
                Entidade.DataAtualizacao = Now;
                Entidade.UsuarioAtualizacaoID = UsuarioSistemaID;

                if (repository.Atualizar(Entidade))
                {
                    transacao.Complete();
                    UsuarioNovoParaEnviarSenhaPorEmail = usuarioEmpresaBusiness.UsuarioNovoParaEnviarSenhaPorEmail;
                    AdicionarMensagem("Parabéns! A Pessoa Jurídica foi cadastrada com sucesso!", ETipoMensagem.SUCESSO);
                    EhValido = true;
                }
                else
                {
                    AdicionarMensagem("Erro ao finalizar o cadasto da Pessoa Jurídica!", ETipoMensagem.ERRO);
                    EhValido = false;
                }
            }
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

        private void Editar()
        {
            using (var transacao = new TransactionScope())
            {
                var pessoaJuridicaBD = Obter(Entidade.PessoaID);
                if (pessoaJuridicaBD.SituacaoValorID != ESituacaoPessoa.PRÉ_CADASTRO)
                {
                    AdicionarMensagem(MensagemCadastroExternoJafoiConcluido, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                    return;
                }

                Entidade.SituacaoValorID = pessoaJuridicaBD.SituacaoValorID;
                pessoaJuridicaBD.AdicionarMovimento(EOrigemCadastroPJ.Passo_1, pessoaJuridicaBD, Entidade, UsuarioSistemaID);
                if (!pessoaJuridicaBD.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(pessoaJuridicaBD.ObterMensagens());
                    return;
                }

                foreach (var atividadeEconomicaPessoaJuridica in Entidade.AtividadesEconomicas.Where(x => x.AtividadeEconomicaPessoaJuridicaID == 0))
                {
                    atividadeEconomicaPessoaJuridica.Cnae = _caneRepository.ObterPorID(atividadeEconomicaPessoaJuridica.CnaeID);
                }

                pessoaJuridicaBD.AtualizarDadosPasso1(Entidade, UsuarioSistemaID);
                if (!pessoaJuridicaBD.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(pessoaJuridicaBD.ObterMensagens());
                    return;
                }

                Entidade = pessoaJuridicaBD;

                //validarPasso1 = true;
                if (!EstadoValido()) return;

                if (repository.Atualizar(pessoaJuridicaBD))
                {
                    AdicionarMensagem("Pessoa Jurídica atualizada com sucesso!", ETipoMensagem.SUCESSO);
                    EhValido = true;
                    transacao.Complete();
                }
                else
                {
                    AdicionarMensagem("Não foi possível atualizar a Pessoa Jurídica!", ETipoMensagem.ERRO);
                    EhValido = false;
                    transacao.Dispose();
                }
            }
        }
    }
}