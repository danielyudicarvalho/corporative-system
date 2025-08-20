namespace Domain.Logic.Entities.Cadastro.PJ
{
    using Processo.Administrativo;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Atendimento;
    using ConstantTypes.Cadastro;
    using Empresa;
    using RenovacaoTerco;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class PessoaJuridica : Pessoa
    {
        public PessoaJuridica() { }
        public PessoaJuridica(ProcessoAdmInteressado interessado)
        {
            CpfCnpj = interessado.CpfCnpj;
            Nome = interessado.Nome;
            RazaoSocial = interessado.Nome;
            Email = interessado.Email;
        }
        public int? PessoaPaiID { get; set; }
        public string RazaoSocial { get; set; }
        public string InscricaoEstadual { get; set; }
        public string InscricaoMunicipal { get; set; }
        public int? NaturezaJuridicaID { get; set; }
        public bool EhMatriz { get; set; }
        public EUF? UnidadeFederativaCartorioJuntaID { get; set; }
        public string ObjetoSocial { get; set; }
        public bool CapitalSocialInformadoNaMatriz { get; set; }
        public decimal? CapitalSocial { get; set; }
        public bool PossuiEngenhariaOuAgronomiaNaRazaoSocial { get; set; }
        public long? QuantidadeCotas { get; set; }
        public ETipoEmpresa TipoEmpresaValorID { get; set; }
        public DateTime? DataAbertura { get; set; }
        public DateTime? DataFechamento { get; set; }

        public virtual PessoaJuridica Matriz { get; set; }
        public virtual NaturezaJuridica NaturezaJuridica { get; set; }

        public virtual ICollection<GrupoAcesso> GrupoAcessos { get; set; } = new List<GrupoAcesso>();
        public virtual ICollection<PessoaJuridica> Filiais { get; set; } = new List<PessoaJuridica>();
        public virtual ICollection<ComponenteEmpresa> Componentes { get; set; } = new List<ComponenteEmpresa>();
        public virtual ICollection<AtividadeEconomicaPessoaJuridica> AtividadesEconomicas { get; set; } = new List<AtividadeEconomicaPessoaJuridica>();
        public virtual ICollection<InstituicaoCampus> Campus { get; set; } = new List<InstituicaoCampus>();
        public virtual ICollection<EntidadeClasseModalidade> Modalidades { get; set; } = new List<EntidadeClasseModalidade>();
        public virtual ICollection<PessoaJuridicaMovimento> Movimentos { get; set; } = new List<PessoaJuridicaMovimento>();

        public IEnumerable<ComponenteEmpresa> ComponentesAtivos => Componentes.Where(c => c.SituacaoValorID == ESituacaoComponenteEmpresa.ATIVO);
        public IEnumerable<AtividadeEconomicaPessoaJuridica> AtividadesEconomicasAtivas => AtividadesEconomicas.Where(ae => ae.SituacaoValorID == ESituacaoAtividadeEconomicaPessoaJuridica.ATIVA);
        public IEnumerable<UsuarioGrupoAcessoPerfil> Usuarios => GrupoAcessos.FirstOrDefault(ga => ga.GrupoAcessoPerfils.Any(gap => gap.PerfilID == (int)EPerfil.EMPRESA_DO_SISTEMA))?.GrupoAcessoPerfils?.FirstOrDefault(gap => gap.PerfilID == (int)EPerfil.EMPRESA_DO_SISTEMA)?.UsuarioGrupoAcessoPerfils ?? Enumerable.Empty<UsuarioGrupoAcessoPerfil>();
        public IEnumerable<UsuarioGrupoAcessoPerfil> UsuariosAtivos => Usuarios.Where(u => u.SituacaoID == ESituacao.ATIVO);
        public bool EmpresaEhConsorcioEContemOProfissionalComoComponente(PessoaJuridica pessoaJuridica) => TipoEmpresaValorID == ETipoEmpresa.Consórcio && pessoaJuridica != null && ComponentesAtivos.Any(c => c.CpfCnpj == pessoaJuridica.CpfCnpj || c.EmpresaSistema?.CpfCnpj == pessoaJuridica.CpfCnpj);
        public bool EmpresaEhOrgaoGovernamental => TipoEmpresaValorID == ETipoEmpresa.Órgão_Governamental;


        public override string ToString()
        {
            return $"{CpfCnpj.FormatarCNPJ()} - {RazaoSocial ?? Nome}";
        }

        internal void VerificaSePossuiUsuarioVinculadoAEmpresa()
        {
            if (GrupoAcessos.Any() && GrupoAcessos.Any(g => g.SituacaoID == ESituacao.ATIVO && g.GrupoAcessoPerfils.Any(gp => gp.SituacaoValorID == ESituacao.ATIVO && gp.UsuarioGrupoAcessoPerfils.Any(ug => ug.SituacaoID == ESituacao.ATIVO)))) return;

            AdicionarQuebraDeRegra($"{Nome} não possui usuário de acesso!");
        }

        internal void VerificaSeUsuarioEstaVinculadoAEmpresa(int usuarioID)
        {
            if (GrupoAcessos.Any() && GrupoAcessos.Any(g => g.SituacaoID == ESituacao.ATIVO && g.GrupoAcessoPerfils.Any(gp => gp.SituacaoValorID == ESituacao.ATIVO && gp.UsuarioGrupoAcessoPerfils.Any(ug => ug.SituacaoID == ESituacao.ATIVO && ug.UsuarioID == usuarioID)))) return;

            AdicionarQuebraDeRegra($"O usuário não pertence ao grupo acesso da empresa {Nome}!");
        }

        public bool PodeSerEditadoPeloUsuarioExterno()
        {
            return !EhEmpresaDoSistema() && !Solicitacoes.Any();
        }

        public bool EhEmpresaDoSistema()
        {
            return this is EmpresaSistema;
        }

        public bool TipoEmpresaJuridicaPermiteGerarAnuidade()
        {
            return new[] { ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA, ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA }.Contains(TipoEmpresaValorID);
        }

        public void ValidarTipoEmpresaJuridicaParaGerarAnuidade()
        {
            if (!TipoEmpresaJuridicaPermiteGerarAnuidade())
                AdicionarQuebraDeRegra($"Empresa {CpfCnpj.FormatarCNPJ()} - {Nome} não é do tipo '{string.Join(",", ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA.Descricao(), ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA.Descricao())}'!");

        }

        public void ValidarCapitalSocial()
        {
            if (EhMatriz && CapitalSocial == null)
                AdicionarQuebraDeRegra("Capital social da Matriz não foi informado!");

            if (EhMatriz) return;

            if (CapitalSocialInformadoNaMatriz && (Matriz?.CapitalSocial == null || Matriz?.CapitalSocial == 0))
                AdicionarQuebraDeRegra("Matriz não informada ou o capital social da matriz não foi informado!");

            if (!CapitalSocialInformadoNaMatriz && (CapitalSocial == null || CapitalSocial == 0))
                AdicionarQuebraDeRegra("Capital social não foi informado!");

        }

        public void ValidarSeFilialTemMatriz()
        {
            if (!EhMatriz && Matriz == null)
                AdicionarQuebraDeRegra("Matriz não foi informada!");
        }

        public bool ValidarPasso1()
        {
            if (string.IsNullOrEmpty(CpfCnpj))
                AdicionarQuebraDeRegra("Informe o CNPJ!");

            if (!CpfCnpj.ValidarCnpj())
                AdicionarQuebraDeRegra("CNPJ inválido!");

            if (string.IsNullOrEmpty(Nome))
                AdicionarQuebraDeRegra("Informe o Nome Fantasia!");

            if (string.IsNullOrEmpty(RazaoSocial))
                AdicionarQuebraDeRegra("Informe a Razão Social!");

            //NomeOuRazaoSocialPossuiPalavraEngenhariaEOuAgronomiaEaPropriedadePossuiEngenhariaOuAgronomiaNaRazaoSocialEhFalsa();

            if (!string.IsNullOrEmpty(Email) && !Email.ValidaEmail())
                AdicionarQuebraDeRegra("Formato do E-mail está inválido!");

            if (TipoEmpresaValorID == 0)
                AdicionarQuebraDeRegra("Informe o Tipo da Empresa!");

            if (AtividadesEconomicasAtivas == null || !AtividadesEconomicasAtivas.Any())
                AdicionarQuebraDeRegra("Informe as Atividades Econômicas! Ao menos uma Primária!");
            else if (!AtividadesEconomicasAtivas.Any(x => x.AtividadePrimaria))
                AdicionarQuebraDeRegra("Informe ao menos uma Atividade Econômica Primária!");

            if (DataAbertura == null || DataAbertura == MinValue)
                AdicionarQuebraDeRegra("Informe a Data da Abertura!");

            if (DataAbertura > Now)
                AdicionarQuebraDeRegra("Data de Abertura não pode ser uma data futura!");

            if (DataFechamento != null)
            {
                if (DataFechamento == MinValue)
                    AdicionarQuebraDeRegra("Data de Fechamento inválida!");

                if (DataFechamento < DataAbertura)
                    AdicionarQuebraDeRegra("Data de Fechamento não pode ser anterior a Data de Abertura!");
            }

            if (EhMatriz && CapitalSocial <= 0)
                AdicionarQuebraDeRegra("Informe o Capital Social!");

            if (Telefones == null || !TelefonesValidos.Any())
                AdicionarQuebraDeRegra("Informe ao menos um Telefone!");
            else
            {
                foreach (var telefone in TelefonesValidos)
                {
                    if (telefone.EstadoValido()) continue;
                    AdicionarMensagens(telefone.ObterMensagens());
                    EhValido = false;
                }
            }

            if (Enderecos == null || !EnderecosValidos.Any())
                AdicionarQuebraDeRegra("Informe ao menos um Endereço Correspondência!");
            else
            {
                if (!PossuiEnderecoCorrespondenciaAtivo())
                {
                    AdicionarQuebraDeRegra("Informe ao menos um Endereço Correspondência!");
                    EhValido = false;
                }

                foreach (var endereco in EnderecosValidos)
                {
                    if (endereco.EstadoValido()) continue;

                    AdicionarMensagens(endereco.ObterMensagens());
                    EhValido = false;
                }
            }
            return EhValido;
        }

        public bool ValidarPasso2()
        {
            if (NaturezaJuridicaID == null || NaturezaJuridicaID <= 0)
                AdicionarMensagem("Informe a Natureza Jurídica!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);

            if (string.IsNullOrEmpty(ObjetoSocial))
                AdicionarMensagem("Informe o Objeto Social!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);

            if (UnidadeFederativaCartorioJuntaID == null)
                AdicionarMensagem("Informe a UF da Junta comercial/Cartório de registro!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);

            if (QuantidadeCotas == null || QuantidadeCotas <= 0)
            {
                if (!NaturezaJuridicaID.HasValue || NaturezaJuridica?.GrupoNaturezaValorID != (int)EGrupoNaturezaJuridica.ADMINISTRAÇÃO_PÚBLICA)
                    AdicionarQuebraDeRegra("Informe a Quantidade de Cotas!");
            }

            ValidaComponentes();
            return EhValido;
        }

        public void ConfiguraPropriedadeEhMatriz()
        {
            EhMatriz = Funcoes.EhMatriz(CpfCnpj);

            if (!EhMatriz && CapitalSocialInformadoNaMatriz)
                CapitalSocial = null;
        }

        public void EstadoValidoCadastroSimplificado()
        {
            ValidarCadastroPessoaSimplificada();
            if (!EhValido) return;

            CpfCnpj = CpfCnpj.RemoveMascara();
            if (!CpfCnpj.ValidarCnpj())
            {
                AdicionarQuebraDeRegra($"CNPJ {CpfCnpj.FormatarCNPJ()} inválido!");
                return;
            }

            if (TipoEmpresaValorID <= 0)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o Tipo da Empresa!");
                return;
            }

            if (!string.IsNullOrWhiteSpace(RazaoSocial)) return;

            AdicionarQuebraDeRegra("Obrigatório informar a Razão Social!");
        }

        public void EstadoValidoEditarSimplificado()
        {
            ValidarEdicaoPessoaSimplificada();
            if (!EhValido) return;

            if (!string.IsNullOrWhiteSpace(RazaoSocial)) return;

            AdicionarQuebraDeRegra("Obrigatório informar a Razão Social!");
        }

        public void ConfigurarPJParaInserirSimplificado(int usuarioID)
        {
            TipoEmpresaValorID = ETipoEmpresa.Leigo;
            ConfigurarParaInserirSimplificado(usuarioID);
        }

        private void ValidaComponentes()
        {
            if (NaturezaJuridica == null)
            {
                AdicionarQuebraDeRegra("Natureza Jurídica não encontrada!");
                return;
            }

            if (NaturezaJuridica.GrupoNaturezaValorID != (int)EGrupoNaturezaJuridica.ADMINISTRAÇÃO_PÚBLICA && !new[] { ENaturezaJuridica.SOCIEDADE_ANÔNIMA_ABERTA, ENaturezaJuridica.SOCIEDADE_ANÔNIMA_FECHADA }.Contains((ENaturezaJuridica)(NaturezaJuridicaID ?? 0)) && !ComponentesAtivos.Any())
            {
                AdicionarQuebraDeRegra("Informe ao menos um Componente!");
                return;
            }

            //Caso for SA não é obrigatório os componentes.
            if (!ComponentesAtivos.Any()) return;

            // a natureza jurídica indica as possíveis qualificações dos componentes (sócios)
            var qualificacoesIDsExistentes = ComponentesAtivos.Where(x => x.QualificacaoPJID != null).Select(x => x.QualificacaoPJID != null ? (int)x.QualificacaoPJID : 0).Distinct().ToList();
            var qualificacoesIDsPermitidas = NaturezaJuridica.Qualificacoes.Select(x => x.QualificacaoPJID).ToList();
            var qualificacoesIDsNaoPermitidas = qualificacoesIDsExistentes.Where(x => !qualificacoesIDsPermitidas.Contains(x)).ToList();
            if (qualificacoesIDsNaoPermitidas.Any())
            {
                var cargos = string.Empty;
                foreach (var item in NaturezaJuridica.Qualificacoes)
                    cargos += item.Nome + "; ";
                var msg = $"A Natureza Jurídica {NaturezaJuridica.Nome} só permite adicionar componentes com o(s) cargo(s): {cargos}";
                AdicionarQuebraDeRegra(msg);
                return;
            }

            var somatorioCotasComponentes = ComponentesAtivos.Sum(x => x.QuantidadeCotas);
            if (QuantidadeCotas != somatorioCotasComponentes)
            {
                AdicionarQuebraDeRegra($"O somatório das COTAS dos Componentes não confere com o total descrito para a Pessoa Jurídica!<br/> Total de Cotas: {QuantidadeCotas} <br/>Somatório das Cotas dos Componentes: {somatorioCotasComponentes}");
                return;
            }

            if (!PossuiEngenhariaOuAgronomiaNaRazaoSocial) return;

            var habilitados = ComponentesAtivos.Where(x => x.ProfissionalSistemaID != null).ToList();
            var naoHabilitados = ComponentesAtivos.Where(x => x.ProfissionalSistemaID == null).ToList();

            //Lei Nº 5.194, de 24 de Dezembro de 1966 - Art. 5º Só poderá ter em sua denominação as palavras engenharia, arquitetura ou agronomia a firma comercial ou industrial cuja diretoria fôr composta, em sua maioria, de profissionais registrados nos Conselhos Regionais.
            //1.Se a qtd de componentes da empresa formada por Profissional habilitado pelo Sistema CONFEA/CREA é maior que o total de Componentes da empresa que não são habilitados;
            if (habilitados.Count < naoHabilitados.Count)
            {
                AdicionarQuebraDeRegra("A quantidade de COMPONENTES HABILITADOS não pode ser menor que a quantidade de COMPONENTES NÃO HABILITADOS!");
                return;
            }

            //2.Se o somatório de cotas dos Componentes da empresa habilitados pelo Sistema CONFEA/CREA é maior que o total de Componentes da empresa que não são habilitados
            var totalCotasHabilitados = habilitados.Sum(x => x.QuantidadeCotas);
            var totalCotasNaoHabilitados = naoHabilitados.Sum(x => x.QuantidadeCotas);
            if (totalCotasHabilitados < totalCotasNaoHabilitados)
                AdicionarQuebraDeRegra("O somatório de COTAS dos COMPONENTES HABILITADOS não pode ser menor que o somatório de COTAS dos COMPONENTES NÃO HABILITADOS! ");
        }

        public void VerificaSeCapitalSocialEhMaiorQue(decimal capitalSocial)
        {
            if (CapitalSocial <= capitalSocial) return;

            AdicionarQuebraDeRegra($"O capital social é maior que {capitalSocial:C}!");
        }

        public void NomeOuRazaoSocialPossuiPalavraEngenhariaEOuAgronomiaEaPropriedadePossuiEngenhariaOuAgronomiaNaRazaoSocialEhFalsa()
        {
            var palavrasReservadas = new[] { "AGRONOMIA", "ENGENHARIA" };

            if ((!string.IsNullOrEmpty(Nome) && palavrasReservadas.Any(_ => Nome.ToUpper().Contains(_)) ||
                !string.IsNullOrEmpty(RazaoSocial) && palavrasReservadas.Any(_ => RazaoSocial.ToUpper().Contains(_))) && !PossuiEngenhariaOuAgronomiaNaRazaoSocial)
                AdicionarQuebraDeRegra("Quando a Razão Social e/ou Nome Fantasia possui em sua denominação a palavra \"Engenharia\" Ou \"Agronomia é obrigado selecionar sim!");
        }

        public void VerificaSeTipoEmpresaPermitiSolicitarServico(EServicoPessoaJuridica servicoPessoaJuridica)
        {
            var tiposEmpresa = new[]
            {
                ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA,
                ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA,
                ETipoEmpresa.Revenda_de_Agrotóxico,
                ETipoEmpresa.Órgão_Governamental
            };

            if (tiposEmpresa.Contains((ETipoEmpresa)TipoEmpresaValorID)) return;

            AdicionarQuebraDeRegra($"O Serviço {servicoPessoaJuridica.Descricao()} não pode ser utilizado por empresas cujo o tipo seja '{((ETipoEmpresa)TipoEmpresaValorID).Descricao()}'!");
        }

        public void VerificaSeEmpresaPossuiEnderecosAtivosParaSolicitarVisto()
        {
            if (EnderecosValidos.Any(e => e.Municipio.UnidadeFederativaID != (int)EUF.MS)) return;

            AdicionarQuebraDeRegra($"A empresa {CpfCnpj.FormatarCNPJ()} - {Nome} não pode pedir visto, pois não é uma empresa de fora do estado MS!");
        }

        public void AtualizarDadosPasso2(PessoaJuridica pessoaJuridicaTela, int usuarioID)
        {
            AdicionarMovimento(EOrigemCadastroPJ.Passo_2, this, pessoaJuridicaTela, usuarioID);
            if (!EhValido) return;

            NaturezaJuridicaID = pessoaJuridicaTela.NaturezaJuridicaID;
            ObjetoSocial = pessoaJuridicaTela.ObjetoSocial;
            QuantidadeCotas = pessoaJuridicaTela.QuantidadeCotas;
            UnidadeFederativaCartorioJuntaID = pessoaJuridicaTela.UnidadeFederativaCartorioJuntaID;
            SituacaoValorID = pessoaJuridicaTela.SituacaoValorID;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        public void AdicionarMovimento(EOrigemCadastroPJ origem, PessoaJuridica pessoaJuridicaBD, PessoaJuridica pessoaJuridicaTela, int usuarioID)
        {
            if (pessoaJuridicaBD != null && !pessoaJuridicaBD.DeveAdicionarMovimento(origem, pessoaJuridicaTela)) return;

            var movimento = new PessoaJuridicaMovimento(origem, pessoaJuridicaBD, pessoaJuridicaTela, usuarioID);
            movimento.EstadoValido();
            if (movimento.EhValido)
            {
                Movimentos.Add(movimento);
                return;
            }

            EhValido = false;
            AdicionarMensagens(movimento.ObterMensagens());
        }

        public void ConfigurarParaInsercao(int usuarioID)
        {
            SituacaoValorID = ESituacaoPessoa.PRÉ_CADASTRO;  // vira pendente depois que concluir o cadastro
            ConfigurarCamposParaInsercao(usuarioID);
            AtividadesEconomicas.ToList().ForEach(x => x.ConfigurarCamposParaInsercao(usuarioID));

            AdicionarMovimento(EOrigemCadastroPJ.Passo_1, null, this, UsuarioSistemaID);
        }

        public void AdicionarAtividadeEconomica(Cnae cnae, bool atividadePrimaria, int usuarioID)
        {
            var atividadeEconomica = new AtividadeEconomicaPessoaJuridica(cnae, atividadePrimaria, usuarioID);
            atividadeEconomica.EstadoValido(AtividadesEconomicasAtivas);
            if (atividadeEconomica.EhValido)
            {
                AtividadesEconomicas.Add(atividadeEconomica);
                return;
            }

            EhValido = false;
            AdicionarMensagens(atividadeEconomica.ObterMensagens());
        }

        private bool DeveAdicionarMovimento(EOrigemCadastroPJ origem, PessoaJuridica pessoaJuridicaTela)
        {
            switch (origem)
            {
                case EOrigemCadastroPJ.Passo_1:
                    return pessoaJuridicaTela.Nome != Nome
                           || pessoaJuridicaTela.RazaoSocial != RazaoSocial
                           || pessoaJuridicaTela.Email != Email
                           || pessoaJuridicaTela.InscricaoEstadual != InscricaoEstadual
                           || pessoaJuridicaTela.InscricaoMunicipal != InscricaoMunicipal
                           || pessoaJuridicaTela.CapitalSocialInformadoNaMatriz != CapitalSocialInformadoNaMatriz
                           || pessoaJuridicaTela.CapitalSocial != CapitalSocial
                           || pessoaJuridicaTela.PossuiEngenhariaOuAgronomiaNaRazaoSocial != PossuiEngenhariaOuAgronomiaNaRazaoSocial
                           || pessoaJuridicaTela.TipoEmpresaValorID != TipoEmpresaValorID
                           || pessoaJuridicaTela.DataAbertura != DataAbertura
                           || pessoaJuridicaTela.DataFechamento != DataFechamento
                           || pessoaJuridicaTela.SituacaoValorID != SituacaoValorID;
                case EOrigemCadastroPJ.Passo_2:
                    return pessoaJuridicaTela.NaturezaJuridicaID != NaturezaJuridicaID
                           || pessoaJuridicaTela.UnidadeFederativaCartorioJuntaID != UnidadeFederativaCartorioJuntaID
                           || pessoaJuridicaTela.ObjetoSocial != ObjetoSocial
                           || pessoaJuridicaTela.QuantidadeCotas != QuantidadeCotas
                           || pessoaJuridicaTela.SituacaoValorID != SituacaoValorID;
                default:
                    return pessoaJuridicaTela.Nome != Nome
                           || pessoaJuridicaTela.RazaoSocial != RazaoSocial
                           || pessoaJuridicaTela.Email != Email;
            }
        }

        public void CancelarAtividadeEconomica(int atividadeEconomicaPessoaJuridicaID, int usuarioID)
        {
            var atividadeEconomica = AtividadesEconomicasAtivas.FirstOrDefault(a => a.AtividadeEconomicaPessoaJuridicaID == atividadeEconomicaPessoaJuridicaID);
            if (atividadeEconomica == null)
            {
                AdicionarQuebraDeRegra("Atividade econômica não localizada!");
                return;
            }

            atividadeEconomica.Cancelar(usuarioID);
            if (atividadeEconomica.EhValido) return;

            EhValido = false;
            AdicionarMensagens(atividadeEconomica.ObterMensagens());
        }

        public void CancelarComponente(int componenteEmpresaID, int usuarioID)
        {
            var componenteEmpresa = ComponentesAtivos.FirstOrDefault(a => a.ComponenteEmpresaID == componenteEmpresaID);
            if (componenteEmpresa == null)
            {
                AdicionarQuebraDeRegra("Componente não localizado!");
                return;
            }

            componenteEmpresa.Cancelar(usuarioID);
            if (componenteEmpresa.EhValido) return;

            EhValido = false;
            AdicionarMensagens(componenteEmpresa.ObterMensagens());
        }

        public void AdicionarOuEditarComponente(ComponenteEmpresa componenteEmpresa, int usuarioID)
        {
            componenteEmpresa.PessoaJuridica = this;
            componenteEmpresa.ConfigurarCamposInsercao(usuarioID);
            componenteEmpresa.EstadoValido();
            if (!componenteEmpresa.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(componenteEmpresa.ObterMensagens());
                return;
            }

            if (componenteEmpresa.ComponenteEmpresaID > 0)
            {
                var componenteEmpresaBD = ComponentesAtivos.FirstOrDefault(a => a.ComponenteEmpresaID == componenteEmpresa.ComponenteEmpresaID);
                if (componenteEmpresaBD == null)
                {
                    AdicionarQuebraDeRegra("Componente não localizado!");
                    return;
                }

                componenteEmpresaBD.Substituir(usuarioID);
                if (!componenteEmpresaBD.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(componenteEmpresaBD.ObterMensagens());
                    return;
                }

                componenteEmpresa.ComponenteEmpresaID = 0;
                componenteEmpresa.ComponenteSubstituido = componenteEmpresaBD;
                componenteEmpresa.ComponenteSubstituidoID = componenteEmpresaBD.ComponenteEmpresaID;
            }

            Componentes.Add(componenteEmpresa);
        }

        public void EditarPessoaSimplificada(PessoaJuridica pessoaJuridica, int usuarioID)
        {
            AdicionarMovimento(EOrigemCadastroPJ.Simplificada, this, pessoaJuridica, usuarioID);

            AdicionarExcluirEnderecos(pessoaJuridica, usuarioID);
            AdicionarExcluirTelefones(pessoaJuridica, usuarioID);

            Email = pessoaJuridica.Email;
            Nome = pessoaJuridica.Nome;
            RazaoSocial = pessoaJuridica.RazaoSocial;
            ConfigurarCamposAtualizacao(usuarioID);
        }

        public void AtualizarDadosPasso1(PessoaJuridica pessoaJuridicaTela, int usuarioID)
        {
            Nome = pessoaJuridicaTela.Nome;
            Email = pessoaJuridicaTela.Email;
            RazaoSocial = pessoaJuridicaTela.RazaoSocial;
            InscricaoEstadual = pessoaJuridicaTela.InscricaoEstadual;
            InscricaoMunicipal = pessoaJuridicaTela.InscricaoMunicipal;
            CapitalSocialInformadoNaMatriz = pessoaJuridicaTela.CapitalSocialInformadoNaMatriz;
            EhMatriz = Funcoes.EhMatriz(CpfCnpj);
            CapitalSocial = pessoaJuridicaTela.CapitalSocial;
            PossuiEngenhariaOuAgronomiaNaRazaoSocial = pessoaJuridicaTela.PossuiEngenhariaOuAgronomiaNaRazaoSocial;
            TipoEmpresaValorID = pessoaJuridicaTela.TipoEmpresaValorID;
            DataAbertura = pessoaJuridicaTela.DataAbertura;
            DataFechamento = pessoaJuridicaTela.DataFechamento;

            foreach (var atividadeEconomicaPessoaJuridicaID in AtividadesEconomicasAtivas.Where(ae => pessoaJuridicaTela.AtividadesEconomicas.All(x => x.AtividadeEconomicaPessoaJuridicaID != ae.AtividadeEconomicaPessoaJuridicaID)).Select(ae => ae.AtividadeEconomicaPessoaJuridicaID))
            {
                CancelarAtividadeEconomica(atividadeEconomicaPessoaJuridicaID, usuarioID);
                if (!EhValido) return;
            }

            foreach (var atividadeEconomicaPessoaJuridica in pessoaJuridicaTela.AtividadesEconomicas.Where(x => x.AtividadeEconomicaPessoaJuridicaID == 0))
            {
                AdicionarAtividadeEconomica(atividadeEconomicaPessoaJuridica.Cnae, atividadeEconomicaPessoaJuridica.AtividadePrimaria, usuarioID);
                if (!EhValido) return;
            }

            if (!AdicionarExcluirTelefones(pessoaJuridicaTela, usuarioID)) return;

            if (!AdicionarExcluirEnderecos(pessoaJuridicaTela, usuarioID)) return;

            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
    }
}