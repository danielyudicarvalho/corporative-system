namespace Business.Logic.Cadastro.PessoaSimplificada
{
    using System;
    using System.Linq;
    using Architecture;
    using EmpresaSistema;
    using ProfissionalSistema;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    public class PessoaSimplificadaBusiness : BaseBusiness<Pessoa>
    {
        private readonly IPessoaRepository repository;

        public PessoaSimplificadaBusiness()
        {
            repository = new PessoaRepository();
        }

        private EnderecoBusiness _enderecoBusiness;
        protected EnderecoBusiness enderecoBusiness
        {
            get { return _enderecoBusiness ?? (_enderecoBusiness = new EnderecoBusiness()); }
            set { _enderecoBusiness = value; }
        }

        private ProfissionalSistemaBusiness profissionalBusiness;
        protected ProfissionalSistemaBusiness profissionalSistemaBusiness
        {
            get { return profissionalBusiness ?? (profissionalSistemaBusiness = new ProfissionalSistemaBusiness()); }
            set { profissionalBusiness = value; }
        }

        private EmpresaSistemaBusiness empresaBusiness;
        protected EmpresaSistemaBusiness empresaSistemaBusiness
        {
            get { return empresaBusiness ?? (empresaBusiness = new EmpresaSistemaBusiness()); }
            set { empresaBusiness = value; }
        }

        public bool ExistePessoaCadastrada(string cpfCnpj)
        {
            if (!Funcoes.ValidarCpfCnpj(cpfCnpj)) return false;

            cpfCnpj = cpfCnpj.RemoveMascara();
            return repository.Existe(x => x.CpfCnpj == cpfCnpj);
        }

        public Pessoa ObterPorCpfCnpj(string cpfCnpj)
        {
            if (!Funcoes.ValidarCpfCnpj(cpfCnpj)) return null;

            cpfCnpj = cpfCnpj.RemoveMascara();
            return repository.Obter(x => x.CpfCnpj == cpfCnpj);
        }

        public void AtualizarInserirPessoaSimplificada()
        {
            if (!PodeCadastrarEditarPessoaSimplificada()) return;

            if (Entidade != null && Entidade.Enderecos.Any())
            {
                Entidade.Enderecos.First().TipoEnderecoValorID = ETipoEndereco.CORRESPONDÊNCIA;
                Entidade.Enderecos.First().SituacaoValorID = ESituacaoEndereco.ATIVO;
            }

            if (!EstadoValido())
                return;

            var pessoa = repository.Obter(x => x.CpfCnpj == Entidade.CpfCnpj);

            if (pessoa != null)
                AtualizarPessoaSimplificada(pessoa);
            else if (Entidade.CpfCnpj.ValidarCPF())
                InserirPessoaFisicaSimplificada();
            else
                InserirPessoaJuridicaSimplificada();

            MensagemAtualizarInserirPessoaSimplificada();
        }

        public void InserirEnderecoGeracaoBoletoAutoPessoaSimplificada(int pessoaId, Endereco endereco)
        {
            Pessoa pessoa = repository.Obter(x => x.PessoaID == pessoaId);
            Entidade = pessoa;

            endereco.TipoEnderecoValorID = ETipoEndereco.CORRESPONDÊNCIA;
            endereco.SituacaoValorID = ESituacaoEndereco.ATIVO;
            endereco.PaisID = (int)EPais.Brasil;

            pessoa.AdicionarEndereco(endereco, UsuarioLogado.UsuarioID);
            if (!pessoa.EhValido)
            {
                AdicionarMensagens(pessoa.ObterMensagens());
                EhValido = false;
            }

            EhValido = repository.Atualizar(pessoa);
        }

        public bool PodeCadastrarEditarPessoaSimplificada()
        {
            if (Entidade == null)
            {
                AdicionarMensagem("Informe a Pessoa!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            Entidade.CpfCnpj = Entidade.CpfCnpj.RemoveMascara();

            if (string.IsNullOrEmpty(Entidade.CpfCnpj))
            {
                AdicionarMensagem("Informe o CPF/CNPJ!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (!Funcoes.ValidarCpfCnpj(Entidade.CpfCnpj))
            {
                AdicionarMensagem("CPF/CNPJ inválido!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (ExistePessoaCadastrada(Entidade.CpfCnpj))
            {
                if (profissionalSistemaBusiness.EhProfissionalSistema(Entidade.CpfCnpj))
                {
                    AdicionarMensagem("Somente o atendimento pode alterar o cadastro do Profissional do Sistema!",
                        ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return EhValido = false;
                }

                if (empresaSistemaBusiness.EhEmpresaSistema(Entidade.CpfCnpj))
                {
                    AdicionarMensagem("Somente o atendimento pode alterar o cadastro da Empresa do Sistema!",
                        ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return EhValido = false;
                }
            }

            return EhValido;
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

        protected override bool EstadoValido()
        {
            if (!PodeCadastrarEditarPessoaSimplificada()) return EhValido;

            if (string.IsNullOrEmpty(Entidade.Nome))
            {
                AdicionarMensagem("Informe o Nome!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.Enderecos == null || Entidade.Enderecos.All(x => x.TipoEnderecoValorID != ETipoEndereco.CORRESPONDÊNCIA))
            {
                AdicionarMensagem("Informe ao menos um endereço de correspondência!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            foreach (var item in Entidade.Enderecos)
            {
                enderecoBusiness.Entidade = item;
                if (!enderecoBusiness.Validar())
                {
                    AdicionarMensagens(enderecoBusiness.ObterMensagens());
                    EhValido = false;
                }
            }

            return EhValido;
        }

        private void AtualizarPessoaSimplificada(Pessoa pessoa)
        {
            if (pessoa is PessoaFisica pessoaFisica)
            {
                pessoaFisica.EditarPessoaSimplificada((PessoaFisica)Entidade, UsuarioLogado.UsuarioID);
            }
            else if (pessoa is PessoaJuridica pessoaJuridica)
            {
                pessoaJuridica.EditarPessoaSimplificada((PessoaJuridica)Entidade, UsuarioLogado.UsuarioID);
            }

            pessoa.ValidarEdicaoPessoaSimplificada();

            if (!pessoa.EhValido)
            {
                AdicionarMensagens(pessoa.ObterMensagens());
                EhValido = false;
                return;
            }

            EhValido = repository.Atualizar(pessoa);
        }

        private void InserirPessoaFisicaSimplificada()
        {
            var pessoaFisica = new PessoaFisica
            {
                CpfCnpj = Entidade.CpfCnpj,
                Nome = Entidade.Nome,
                SituacaoValorID = ESituacaoPessoa.ATIVO,
                Enderecos = Entidade.Enderecos
            };

            pessoaFisica.ConfigurarParaInserirSimplificado(UsuarioLogado.UsuarioID);

            pessoaFisica.ValidarCadastroPessoaSimplificada();

            if (pessoaFisica.EhValido)
            {
                EhValido = repository.Inserir(pessoaFisica);
                Entidade.PessoaID = pessoaFisica.PessoaID;
            }
            else
            {
                AdicionarMensagens(pessoaFisica.ObterMensagens());
                EhValido = false;
            }
        }

        private void InserirPessoaJuridicaSimplificada()
        {
            var pessoaJuridica = new PessoaJuridica
            {
                CpfCnpj = Entidade.CpfCnpj,
                Nome = Entidade.Nome,
                SituacaoValorID = ESituacaoPessoa.ATIVO,
                RazaoSocial = Entidade.Nome,
                TipoEmpresaValorID = ETipoEmpresa.Leigo,
                PossuiEngenhariaOuAgronomiaNaRazaoSocial = false,
                Enderecos = Entidade.Enderecos
            };

            pessoaJuridica.ConfigurarParaInserirSimplificado(UsuarioLogado.UsuarioID);
            pessoaJuridica.EstadoValidoCadastroSimplificado();

            if (pessoaJuridica.EhValido)
            {
                EhValido = repository.Inserir(pessoaJuridica);
                Entidade.PessoaID = pessoaJuridica.PessoaID;
            }
            else
            {
                AdicionarMensagens(pessoaJuridica.ObterMensagens());
                EhValido = false;
            }
        }

        private void MensagemAtualizarInserirPessoaSimplificada()
        {
            if (EhValido)
                AdicionarMensagem("Pessoa salva com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível salvar a pessoa!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }
    }
}
