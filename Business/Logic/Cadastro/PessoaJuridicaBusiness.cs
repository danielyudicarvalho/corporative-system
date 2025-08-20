namespace Business.Logic.Cadastro
{
    using Architecture;
    using Autenticacao;
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using EmpresaSistema;
    using ProfissionalSistema;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public class PessoaJuridicaBusiness : BaseBusiness<PessoaJuridica>
    {
        private IPessoaJuridicaRepository _repository;
        protected readonly ICnaeRepository _caneRepository;
        private TelefoneBusiness _telefoneBusiness;
        private EnderecoBusiness _enderecoBusiness;
        private GrupoAcessoBusiness _grupoAcessoBusiness;

        protected IPessoaJuridicaRepository repository { get { return _repository ?? (_repository = new PessoaJuridicaRepository()); } }
        protected TelefoneBusiness telefoneBusiness { get { return _telefoneBusiness ?? (_telefoneBusiness = new TelefoneBusiness()); } }
        protected EnderecoBusiness enderecoBusiness { get { return _enderecoBusiness ?? (_enderecoBusiness = new EnderecoBusiness()); } }
        protected GrupoAcessoBusiness grupoAcessoBusiness { get { return _grupoAcessoBusiness ?? (_grupoAcessoBusiness = new GrupoAcessoBusiness()); } }

        public bool validarPasso1;
        public bool validarPasso2;

        public PessoaJuridicaBusiness()
        {
            validarPasso1 = true;
            validarPasso2 = true;
            _caneRepository = new CnaeRepository();
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        public PessoaJuridica ObterPorCNPJ(string cnpj)
        {
            cnpj = cnpj.RemoveMascara();
            return repository.Obter(x => x.CpfCnpj == cnpj);
        }

        public PessoaJuridica Obter(int id)
        {
            return repository.Obter(x => x.PessoaID == id);
        }

        public PessoaJuridica ObterParaVisualizar(int id, UsuarioLogado usuarioLogado)
        {
            UsuarioLogado = usuarioLogado;

            var pj = Obter(id);

            if (pj != null)
            {
                PodeAcessarInformacao(id);
                if (EhValido) return pj;
            }
            else
                AdicionarQuebraDeRegra("Pessoa Jurídica não encontrada!");

            return null;

        }

        public PessoaJuridica ObterMatriz(string cnpjFilial)
        {
            var matriz = MontarCnpjMatriz(cnpjFilial);
            return repository.Obter(x => x.EhMatriz && x.CpfCnpj == matriz);
        }

        public bool ExisteMatrizCadastrada(string cnpjFilial)
        {
            var matriz = MontarCnpjMatriz(cnpjFilial);
            return repository.Existe(x => x.EhMatriz && x.CpfCnpj == matriz);
        }

        public void ValidarPessoaJuridica()
        {
            EstadoValido();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            if (Entidade == null)
            {
                AdicionarMensagem("Informe a Pessoa Jurídica!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (validarPasso1)
            {
                if (VerificaSeCNPJJaFoiCadastrado()) return EhValido;

                Entidade.ValidarPasso1();
                if (!Entidade.EhMatriz && !ExisteMatrizCadastrada(Entidade.CpfCnpj))
                {
                    AdicionarMensagem("A empresa MATRIZ NÃO está cadastrada! Você deve cadastrar a MATRIZ antes de cadastrar a empresa FILIAL!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return EhValido = false;
                }
            }

            if (validarPasso2)
            {
                ObtemNaturezaJuridicaParaValidacaoCasoPasso2AindaNaoFoiSalvo();
                Entidade.ValidarPasso2();
            }

            if (Entidade.EhValido) return EhValido;

            AdicionarMensagens(Entidade.ObterMensagens());
            EhValido = false;
            return EhValido;
        }

        private bool VerificaSeCNPJJaFoiCadastrado()
        {
            Entidade.CpfCnpj = Entidade.CpfCnpj.RemoveMascara();

            if (!repository.Existe(pj => pj.CpfCnpj == Entidade.CpfCnpj && pj.PessoaID != Entidade.PessoaID)) return false;

            AdicionarMensagem("Já existe uma Pessoa Jurídica cadastrada com o CNPJ informado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            EhValido = false;

            return true;
        }

        public void InativarUsuario(int usuarioID)
        {
            AtivarInativarUsuario(usuarioID, true);
        }

        public void AtivarUsuario(int usuarioID)
        {
            AtivarInativarUsuario(usuarioID);
        }

        public void VincularUsuarios(List<int> usuarios)
        {
            if (Entidade == null)
            {
                EhValido = false;
                AdicionarMensagem("Informe a Pessoa Jurídica!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            grupoAcessoBusiness.UsuarioLogado = UsuarioLogado;
            grupoAcessoBusiness.ObterPorPessoaJuridicaID(Entidade.PessoaID);
            if (grupoAcessoBusiness.Entidade == null)
            {
                var pj = Obter(Entidade.PessoaID);
                grupoAcessoBusiness.Entidade = new GrupoAcesso
                {
                    Nome = pj.Nome,
                    PessoaJuridicaID = pj.PessoaID,
                    GrupoAcessoPerfils = new List<GrupoAcessoPerfil> { new GrupoAcessoPerfil { PerfilID = (int)EPerfil.EMPRESA_DO_SISTEMA, SituacaoValorID = ESituacao.ATIVO } },
                    UsuarioCadastroID = UsuarioLogado.UsuarioID,
                    SituacaoID = ESituacao.ATIVO,
                    DataCadastro = Now
                };
            }
            grupoAcessoBusiness.VincularUsuariosEmpresa(usuarios);
            EhValido = grupoAcessoBusiness.EhValido;
            AdicionarMensagens(grupoAcessoBusiness.ObterMensagens());
        }

        public IQueryable<PessoaJuridica> ObterTodos()
        {
            return repository.ObterTodos();
        }

        public IEnumerable<Select2> Select2QueryPessoaJuridica(Select2Query param)
        {
            var retorno = Enumerable.Empty<Select2>();
            param.q = param.q.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(param.q))
                retorno = repository.ObterSomente(pj => new[] { ESituacaoPessoa.ATIVO, ESituacaoPessoa.PENDENTE }.Contains(pj.SituacaoValorID) && (pj.Nome.ToLower().Contains(param.q.ToLower()) || pj.CpfCnpj.StartsWith(param.q) || pj.Email.ToLower().Contains(param.q.ToLower()))).AsEnumerable().Select(pj => new Select2 { id = pj.PessoaID, text = $"{pj.CpfCnpj.FormatarIeCpfCnpj()} - {pj.Nome} / E-mail: {pj.Email}" });

            return retorno;
        }

        public string GerarDigitoVerificador(string cnpj)
        {
            if (string.IsNullOrEmpty(cnpj))
                return null;

            cnpj = cnpj.RemoveMascara();

            if (cnpj.Length < 12)
                return null;

            cnpj = cnpj.Substring(0, 12);

            var primeiroDigito = CalculoDeDigito(cnpj);
            var segundoDigito = CalculoDeDigito(cnpj + primeiroDigito);
            return primeiroDigito + segundoDigito;
        }

        public bool ExistePessoa(string cpfCnpj)
        {
            return repository.Existe(x => x.CpfCnpj == cpfCnpj);
        }

        public string MontarCnpjMatriz(string cnpj)
        {
            if (string.IsNullOrEmpty(cnpj))
                return null;

            cnpj = cnpj.RemoveMascara();

            if (cnpj.Length < 8)
                return null;

            cnpj = cnpj.Substring(0, 8) + "0001";
            var dv = GerarDigitoVerificador(cnpj);
            cnpj = cnpj + dv;

            return Funcoes.ValidarCNPJ(cnpj) ? cnpj : null;
        }

        public bool EhMatriz(string cnpj)
        {
            cnpj = cnpj.RemoveMascara();
            return cnpj.Substring(8, 4) == "0001";
        }

        protected void ConfigurarFilialCadastro(int usuarioID)
        {
            if (Entidade.EhMatriz) return;

            var matriz = ObterMatriz(Entidade.CpfCnpj);
            Entidade.PessoaPaiID = matriz.PessoaID;
            Entidade.ObjetoSocial = matriz.ObjetoSocial;

            foreach (var componenteEmpresa in matriz.ComponentesAtivos)
            {
                Entidade.AdicionarOuEditarComponente(componenteEmpresa.Clone(), usuarioID);
                if (Entidade.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(Entidade.ObterMensagens());
                return;
            }
        }

        /// <summary>
        /// insere/edita o primeiro passo do cadastro externo
        /// </summary>
        public void SalvarPasso1()
        {
            try
            {
                validarPasso1 = true;
                validarPasso2 = false;

                Entidade.ConfiguraPropriedadeEhMatriz();

                if (Entidade.PessoaID == 0)
                    Inserir(UsuarioLogado.UsuarioID);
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

        public void SalvarPasso2()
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
                Entidade.SituacaoValorID = pessoaJuridicaBD.EhEmpresaDoSistema() ? ESituacaoPessoa.ATIVO : ESituacaoPessoa.PENDENTE;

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

                pessoaJuridicaBD.AtualizarDadosPasso2(Entidade, UsuarioLogado.UsuarioID);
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

                pessoaJuridicaBD.UsuarioLogado = UsuarioLogado;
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
                AdicionarMensagem("Não foi possível atualizar a Pessoa Jurídica!", ETipoMensagem.ERRO);
                EhValido = false;
                new NLogLogger().Error(ex);
            }
        }

        public IEnumerable<QuadroTecnico> ObterResponsaveisTecnicos(int pessoaID)
        {
            return new EmpresaSistemaBusiness().Obter(pessoaID).ProfissionaisQuadroTecnicoValidos;
        }

        public bool EhOrgaoGovernamental(string cnpj)
        {
            return EhOrgaoGovernamental(cnpj, null);
        }

        public bool EhOrgaoGovernamental(int pessoaID)
        {
            return EhOrgaoGovernamental(null, pessoaID);
        }

        protected void Inserir(int usuarioID)
        {
            ConfigurarFilialCadastro(usuarioID);
            Entidade.ConfigurarParaInsercao(usuarioID);

            if (!EstadoValido()) return;

            if (repository.Inserir(Entidade))
            {
                AdicionarMensagem("Pessoa Jurídica cadastrada com sucesso!", ETipoMensagem.SUCESSO);
                EhValido = true;
            }
            else
            {
                AdicionarMensagem("Não foi possível cadastrar a Pessoa Jurídica!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void CancelarComponente(int pessoaJuridicaID, int componenteEmpresaID, int? usuarioID)
        {
            Entidade = Obter(pessoaJuridicaID);
            if (Entidade == null)
            {
                AdicionarMensagem("Pessoa Jurídica não localizada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade.CancelarComponente(componenteEmpresaID, usuarioID ?? UsuarioSistemaID);
            if (!Entidade.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(Entidade.ObterMensagens());
                return;
            }

            EhValido = repository.Atualizar(Entidade);
            AdicionarMensagem(EhValido ? "Componente cancelado com sucesso!" : "Não foi possível cancelar o componente!", EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
        }

        public void AdicionarOuEditarComponente(ComponenteEmpresa componenteEmpresa, int? usuarioID)
        {
            Entidade = Obter(componenteEmpresa.PessoaID);
            if (Entidade == null)
            {
                AdicionarMensagem("Pessoa Jurídica não localizada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            componenteEmpresa.ProfissionalSistema = componenteEmpresa.ProfissionalSistemaID.HasValue ? new ProfissionalSistemaBusiness().Obter(componenteEmpresa.ProfissionalSistemaID.Value) : new ProfissionalSistemaBusiness().Obter(componenteEmpresa.CpfCnpj);
            componenteEmpresa.EmpresaSistema = componenteEmpresa.EmpresaSistemaID.HasValue ? new EmpresaSistemaBusiness().Obter(componenteEmpresa.EmpresaSistemaID.Value) : new EmpresaSistemaBusiness().Obter(componenteEmpresa.CpfCnpj);
            componenteEmpresa.PessoaJuridica = Entidade;
            Entidade.AdicionarOuEditarComponente(componenteEmpresa, usuarioID ?? UsuarioSistemaID);
            if (!Entidade.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(Entidade.ObterMensagens());
                return;
            }

            EhValido = repository.Atualizar(Entidade);
            var mensagemSucesso = componenteEmpresa.ComponenteEmpresaID == 0 ? "Componente cadastrado com sucesso!" : "Componente altualizado com sucesso!";
            var mensagemErro = componenteEmpresa.ComponenteEmpresaID == 0 ? "Não foi possível cadastrar o componente!" : "Não foi possível atualizar o componente!";
            AdicionarMensagem(EhValido ? mensagemSucesso : mensagemErro, EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
        }

        private bool EhOrgaoGovernamental(string cnpj, int? pessoaID)
        {
            PessoaJuridica pj;

            if (pessoaID == null || pessoaID == 0)
                pj = ObterPorCNPJ(cnpj);
            else
                pj = Obter((int)pessoaID);

            if (pj == null)
            {
                AdicionarMensagem("Pessoa Jurídica não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            EhValido = true;
            return pj.TipoEmpresaValorID == ETipoEmpresa.Órgão_Governamental;
        }
        private void AtivarInativarUsuario(int usuarioID, bool ehInativar = false)
        {
            if (Entidade == null)
            {
                EhValido = false;
                AdicionarMensagem("Informe a Pessoa Jurídica!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            grupoAcessoBusiness.UsuarioLogado = UsuarioLogado;
            grupoAcessoBusiness.ObterPorPessoaJuridicaID(Entidade.PessoaID);

            if (ehInativar)
                grupoAcessoBusiness.InativarUsuarioEmpresa(usuarioID);
            else
                grupoAcessoBusiness.AtivarUsuarioEmpresa(usuarioID);

            EhValido = grupoAcessoBusiness.EhValido;
            AdicionarMensagens(grupoAcessoBusiness.ObterMensagens());
        }
        private void Editar()
        {
            using (var transacao = new TransactionScope())
            {
                var pessoaJuridicaBD = Obter(Entidade.PessoaID);

                // faz correção caso a filial não esteja vinculada a matriz
                if (!Entidade.EhMatriz && pessoaJuridicaBD.Matriz == null)
                {
                    var matriz = ObterMatriz(Entidade.CpfCnpj);
                    pessoaJuridicaBD.PessoaPaiID = matriz.PessoaID;
                }

                Entidade.SituacaoValorID = ESituacaoPessoa.PENDENTE;
                pessoaJuridicaBD.UsuarioLogado = UsuarioLogado;

                pessoaJuridicaBD.AdicionarMovimento(EOrigemCadastroPJ.Passo_1, pessoaJuridicaBD, Entidade, UsuarioLogado.UsuarioID);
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

                pessoaJuridicaBD.AtualizarDadosPasso1(Entidade, UsuarioLogado.UsuarioID);
                if (!pessoaJuridicaBD.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(pessoaJuridicaBD.ObterMensagens());
                    return;
                }

                pessoaJuridicaBD.SituacaoValorID = ESituacaoPessoa.PENDENTE;
                Entidade = pessoaJuridicaBD;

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
                }
            }
        }
        private string CalculoDeDigito(string cnpj)
        {
            if (string.IsNullOrEmpty(cnpj))
                return null;

            var pPeso = 2;
            var pSoma = 0;

            for (var i = cnpj.Length - 1; i >= 0; i--)
            {
                pSoma += pPeso * Convert.ToInt32(cnpj[i].ToString());
                pPeso++;

                if (pPeso == 10)
                    pPeso = 2;
            }

            var pNumero = (11 - (pSoma % 11));
            if (pNumero > 9)
                pNumero = 0;

            return pNumero.ToString();
        }
        private void ObtemNaturezaJuridicaParaValidacaoCasoPasso2AindaNaoFoiSalvo()
        {
            if (Entidade.NaturezaJuridicaID.HasValue && Entidade.NaturezaJuridica == null)
                Entidade.NaturezaJuridica = new NaturezaJuridicaBusiness().Obter(Entidade.NaturezaJuridicaID ?? 0);
        }
    }
}