namespace Business.Logic.Atendimento.MontagemProcesso
{
    using Administracao;
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.Interfaces.Modules.Financeiro;
    using Architecture;
    using Business.Logic.Art;
    using Cadastro;
    using Cadastro.EmpresaSistema;
    using Cadastro.ProfissionalSistema;
    using Commons.Log;
    using Commons.Util;
    using DepartamentoAssessoriaTecnica.Processo;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using Domain.Logic.Entities.Galera;
    
    using Repository.Logic.Modules.Art;
    using Repository.Logic.Modules.Atendimento;
    using Repository.Logic.Modules.Galera;
    using Repository.Logic.Modules.IArt;
    using Repository.Logic.Modules.IAtendimento;
    using Repository.Logic.Modules.IGalera;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public class MontagemProcessoBusiness : BaseBusiness<Processo>
    {
        private readonly IProcessoRepository _repository;
        private readonly IArtRepository _artRepository;
        private readonly IArtGaleraRepository _artGaleraRepository;
        private DateTime _dataInicioOperacao;
        private readonly TituloProcessoPessoaFisicaBusiness _tituloProcessoPessoaFisicaBusiness;
        private readonly ArtProcessoPessoaFisicaBusiness _artProcessoPessoaFisicaBusiness;
        private readonly ResponsavelTecnicoProcessoPessoaJuridicaBusiness _responsavelTecnicoProcessoPessoaJuridicaBusiness;
        private readonly AnexoProcessoBusiness _anexoProcessoBusiness;
        private readonly TituloProfissionalBusiness _tituloProfissionalBusiness;
        private readonly ProfissionalSistemaBusiness _profissionalSistemaBusiness;
        private readonly EmpresaSistemaBusiness _empresaSistemaBusiness;
        private readonly AreaBusiness _areaBusiness;

        public PessoaJuridica Instituicao { get; set; }
        public Solicitacao Solicitacao { get; set; }
        public string RegistroNacionalProfissional { get; set; }

        public MontagemProcessoBusiness()
        {
            _repository = new ProcessoRepository();
            _tituloProcessoPessoaFisicaBusiness = new TituloProcessoPessoaFisicaBusiness();
            _artProcessoPessoaFisicaBusiness = new ArtProcessoPessoaFisicaBusiness();
            _responsavelTecnicoProcessoPessoaJuridicaBusiness = new ResponsavelTecnicoProcessoPessoaJuridicaBusiness();
            _anexoProcessoBusiness = new AnexoProcessoBusiness();
            _tituloProfissionalBusiness = new TituloProfissionalBusiness();
            _profissionalSistemaBusiness = new ProfissionalSistemaBusiness();
            _empresaSistemaBusiness = new EmpresaSistemaBusiness();
            _areaBusiness = new AreaBusiness();
            _artRepository = new ArtRepository();
            _artGaleraRepository = new ArtGaleraRepository();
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

        public Processo Obter(int id)
        {
            return _repository.Obter(x => x.ProcessoID == id);
        }

        public Solicitacao ObterSolicitacao(int solicitacaoID)
        {
            var solicitacaoBusiness = new SolicitacaoBusiness();
            solicitacaoBusiness.Obter(solicitacaoID);
            return Solicitacao = solicitacaoBusiness.Entidade;
        }


        public void Cancelar(int id, UsuarioLogado usuarioLogado) 
        {
           var processo = Obter(id);

            if (processo == null) 
            {
                AdicionarQuebraDeRegra("Processo não encontrado!");
                return;
            }

            processo.Cancelar(usuarioLogado.UsuarioID);

            if (!processo.EhValido) 
            {
                AdicionarQuebrasDeRegra(processo.ObterMensagens());
                return;
            }

            if (_repository.Atualizar(processo))
                AdicionarMensagemDeSucesso($"O Processo {processo.ObterNumeroProtocoloFormatado()} foi CANCELADO com sucesso!");
            else
                AdicionarQuebraDeRegra($"Não foi possível cancelar o processo {processo.ObterNumeroProtocoloFormatado()}!");
        
        }

        public void PrepararMontagemProcesso()
        {
            try
            {
                if (Solicitacao == null)
                {
                    AdicionarQuebraDeRegra("Informe a Solicitação!");
                    Entidade = null;
                    return;
                }

                var solicitacao = Solicitacao;
                if (solicitacao.Processo != null)
                {
                    if (solicitacao.Processo.SituacaoValorID != ESituacaoProcessoAtendimento.PRÉ_CADASTRO)
                    {
                        AdicionarQuebraDeRegra("A edição da montagem desse processo não pode mais ser realizada, pois já foi finalizado o processo de montagem!");
                        Entidade = null;
                        return;
                    }

                    Entidade = solicitacao.Processo;
                    return; // já retorna, pq já preparou os registros anteriormente
                }

                _dataInicioOperacao = Now;
                Processo processo;

                // prepara a montagem de processo
                if (solicitacao.Pessoa is PessoaFisica)
                {
                    if (solicitacao.ServicoID == (int)EServicoPF.Visto_Profissional_)
                    {
                        if (string.IsNullOrEmpty(RegistroNacionalProfissional))
                        {
                            AdicionarQuebraDeRegra("Informe o RNP do profissional!");
                            Entidade = null;
                            return;
                        }
                    }

                    processo = new ProcessoPessoaFisica(solicitacao, RegistroNacionalProfissional, UsuarioLogado.UsuarioID);
                }
                else
                {
                    processo = new ProcessoPessoaJuridica(solicitacao, UsuarioLogado.UsuarioID);

                    // se começar a encher muitos tipos de servicos aqui, criar switch
                    if (solicitacao.ServicoID == (int)EServicoPessoaJuridica.Regularização)
                    {
                        var empresaSistema = _empresaSistemaBusiness.Obter(solicitacao.PessoaID);
                        ((ProcessoPessoaJuridica)processo).Restricao = empresaSistema.Restricao;
                        if (empresaSistema.TipoEmpresaValorID == ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA || new[] { ETipoEmpresaSistema.VISTO_LICITAÇÃO, ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO }.Contains(empresaSistema.TipoEmpresaSistemaValorID))
                            ((ProcessoPessoaJuridica)processo).DataValidadeVisto = empresaSistema.DataValidadeVisto;
                    }
                }
                EhValido = _repository.Inserir(processo);

                if (EhValido)
                {
                    Entidade = processo;
                    return;
                }

                AdicionarMensagem("Erro ao carregar a funcionalidade de Montagem de Processo!", ETipoMensagem.ERRO);
                EhValido = false;
                Entidade = null;
            }
            catch (Exception ex)
            {
                AdicionarMensagem("Erro ao preparar a Montagem de Processo!", ETipoMensagem.ERRO);
                Entidade = null;
                EhValido = false;
                new NLogLogger().Error(ex);
            }
        }

        public void SalvarInformacoesComplementares()
        {
            try
            {
                using (var transacao = new TransactionScope())
                {
                    if (Entidade == null || Entidade.ProcessoID == 0)
                    {
                        AdicionarQuebraDeRegra("Informe o Processo!");
                        return;
                    }
                    _dataInicioOperacao = Now;
                    var processo = Obter(Entidade.ProcessoID);

                    if (processo is ProcessoPessoaJuridica processoPessoaJuridica)
                    {
                        PreparaSalvarInformacoesPessoaJuridica(ref processoPessoaJuridica);
                        if (!EhValido) return;
                    }
                    else if (processo is ProcessoPessoaFisica processoPessoaFisica)
                    {
                        PreparaSalvarInformacoesPessoaFisica(ref processoPessoaFisica);

                        if (processoPessoaFisica.Arts.Count(x => x.NumeroArt != null) != processoPessoaFisica.Arts.Where(x => x.NumeroArt != null).Select(x => x.NumeroArt).Distinct().Count())
                        {
                            AdicionarQuebraDeRegra("Existe duplicidade de art!");
                            return;
                        }

                        if (processoPessoaFisica.TitulosAtivos.Count(x => x.TituloProfissionalID != null) != processoPessoaFisica.TitulosAtivos.Where(x => x.TituloProfissionalID != null).Select(x => x.TituloProfissionalID).Distinct().Count())
                        {
                            AdicionarQuebraDeRegra("Existe duplicidade de títulos!");
                            return;
                        }

                        var msgValidacaoTitulosUtilizadosInstancia = string.Empty;
                        foreach (var ar in processoPessoaFisica.AreasResponsaveis)
                            if (ar.TituloProfissionalID != null && processoPessoaFisica.TitulosAtivos.All(x => x.TituloProfissionalID != ar.TituloProfissionalID))
                                msgValidacaoTitulosUtilizadosInstancia += ar.TituloProfissional.ObterDescricaoTitulo((processoPessoaFisica.Solicitacao?.Pessoa as PessoaFisica)?.TipoSexoID) + "; ";

                        if (!string.IsNullOrEmpty(msgValidacaoTitulosUtilizadosInstancia))
                        {
                            AdicionarQuebraDeRegra("Atenção! Houve alteração/remoção de um ou mais títulos que estavam sendo utilizados na aba instâncias! Remova o vínculo antes de efetuar alterações dos títulos! Títulos: " + msgValidacaoTitulosUtilizadosInstancia);
                            return;
                        }
                    }

                    processo.DataAtualizacao = _dataInicioOperacao;
                    processo.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                    EhValido = _repository.Atualizar(processo);
                    if (EhValido)
                    {
                        AdicionarMensagem("Informações complementares salvas com sucesso!", ETipoMensagem.SUCESSO);
                        EhValido = true;
                        transacao.Complete();
                    }
                    else
                    {
                        AdicionarMensagem("Não foi possível salvar as informações complementares!", ETipoMensagem.ERRO);
                        EhValido = false;
                        transacao.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                AdicionarMensagem("Erro ao salvar as Informações Complementares!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void SalvarInstancias()
        {
            try
            {
                _dataInicioOperacao = Now;
                using (var transacao = new TransactionScope())
                {
                    if (Entidade == null || Entidade.ProcessoID == 0)
                    {
                        AdicionarQuebraDeRegra("Informe o Processo!");
                        return;
                    }

                    var processo = Obter(Entidade.ProcessoID);
                    if (Entidade.AreasResponsaveis == null) Entidade.AreasResponsaveis = new List<AreaResponsavelProcesso>();

                    if (Entidade.AreasResponsaveis.Count > 1)
                    {
                        EServicoPF[] servicosPessoaFisica =
                        {
                            EServicoPF.Baixa_de_ART,
                            EServicoPF.Cancelamento_de_ART,
                            EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago,
                            EServicoPF.Registro_de_Atestado
                        };

                        if (servicosPessoaFisica.Contains((EServicoPF)processo.Solicitacao.ServicoID))
                            AdicionarQuebraDeRegra($"Só é possível adicionar uma instância para o(s) serviço(s) de '{string.Join(",", servicosPessoaFisica.Select(x => x.Descricao()))}'!");

                        EServicoPessoaJuridica[] servicosPessoaJuridicaEspecial =
                        {
                            EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                            EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial
                        };

                        if (servicosPessoaJuridicaEspecial.Contains((EServicoPessoaJuridica)processo.Solicitacao.ServicoID) && Entidade.AreasResponsaveis.Any(ar => ar.AreaID != (int)EAreaInstancia.Câmara_Especializada_de_Engenharia_Elétrica_e_Mecânica))
                            AdicionarQuebraDeRegra($"Para o(s) serviço(s) de '{string.Join(",", servicosPessoaJuridicaEspecial.Select(x => x.Descricao()))}', só é possível adicionar a câmara {EAreaInstancia.Câmara_Especializada_de_Engenharia_Elétrica_e_Mecânica.Descricao()}!");

                        if (!EhValido) return;
                    }

                    if (new[]
                    {
                        EServicoPF.Prorrogação_da_Validade_de_Registro_Provisório,
                        EServicoPF.Recadastramento,
                        EServicoPF.Inclusão_de_Novo_Título,
                        EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo,
                        EServicoPF.Anotação_de_Curso,
                        EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________,
                        EServicoPF.Registro,
                        EServicoPF.Regularização,
                        EServicoPF.Regularização_de_Título__________Cadastrado_em_outro_Crea,
                        EServicoPF.Registro_Definitivo__________Diplomados_no_exterior,
                        EServicoPF.Alteração_de_Dados_Cadastrais,
                        EServicoPF.Visto_Profissional_,
                        EServicoPF.Revisão_de_Atribuição
                    }.Contains((EServicoPF)processo.Solicitacao.ServicoID))
                    {
                        // podem repetir areas
                        // valida se tem duplicidade de instancia com titulo                        
                        foreach (var item in Entidade.AreasResponsaveis.Select(x => new { x.AreaID, x.TituloProfissionalID }).Distinct())
                        {
                            if (Entidade.AreasResponsaveis.Count(x => x.AreaID == item.AreaID && x.TituloProfissionalID == item.TituloProfissionalID) <= 1) continue;

                            AdicionarQuebraDeRegra("Existe duplicidade de Instância com Título!");
                            return;
                        }
                    }
                    else // não podem repetir areas
                    {
                        if (Entidade.AreasResponsaveis.Count != Entidade.AreasResponsaveis.Select(x => x.AreaID).Distinct().Count())
                        {
                            AdicionarQuebraDeRegra("Existe duplicidade de Instância!");
                            return;
                        }
                    }

                    // valida vinculo de instancia com titulo // valida se existe
                    if (processo is ProcessoPessoaFisica processoPessoaFisica)
                    {
                        var titulos = processoPessoaFisica.TitulosAtivos.Where(x => x.TituloProfissionalID != null).ToList();
                        if (titulos.Any())
                        {
                            var msgValidacaoTitulosNaoExistentes = string.Empty;

                            foreach (var item in Entidade.AreasResponsaveis.Where(x => x.TituloProfissionalID != null))
                            {
                                if (titulos.Any(x => x.TituloProfissionalID == item.TituloProfissionalID)) continue;

                                var tituloProfissional = _tituloProfissionalBusiness.Obter((int)item.TituloProfissionalID);
                                msgValidacaoTitulosNaoExistentes += tituloProfissional.ObterDescricaoTitulo((processoPessoaFisica.Solicitacao.Pessoa as PessoaFisica)?.TipoSexoID);
                            }

                            if (!string.IsNullOrEmpty(msgValidacaoTitulosNaoExistentes))
                            {
                                AdicionarQuebraDeRegra($"Títulos foram desvinculados a esse processo e não poderão ser mais atribuidos para as Instâncias! Verifique os títulos vinculados a esse processo! Títulos: {msgValidacaoTitulosNaoExistentes}");
                                return;
                            }
                        }
                    }

                    // edita instancias existentes
                    foreach (var item in Entidade.AreasResponsaveis.Where(x => x.AreaResponsavelProcessoID != 0))
                    {
                        ValidarInstanciaAtiva(item.AreaID);
                        if (!EhValido) return;

                        var areaBanco = processo.AreasResponsaveis.First(x => x.AreaResponsavelProcessoID == item.AreaResponsavelProcessoID);
                        areaBanco.AreaID = item.AreaID;
                        areaBanco.TituloProfissionalID = item.TituloProfissionalID;
                        areaBanco.Relato = item.Relato;
                        areaBanco.SituacaoValorID = item.SituacaoValorID;
                    }

                    // instancias removidas na tela
                    var areasTelaIDSemNovo = Entidade.AreasResponsaveis == null ? new List<int>() : Entidade.AreasResponsaveis.Where(x => x.AreaResponsavelProcessoID != 0).Select(x => x.AreaResponsavelProcessoID).ToList();
                    var areasBancoID = processo.AreasResponsaveis.Select(x => x.AreaResponsavelProcessoID).ToList();
                    var removerIDs = areasBancoID.Where(x => !areasTelaIDSemNovo.Contains(x));
                    var areaResponsavelProcessoBusiness = new AreaResponsavelProcessoBusiness();
                    foreach (var item in removerIDs)
                    {
                        var remover = processo.AreasResponsaveis.First(x => x.AreaResponsavelProcessoID == item);
                        areaResponsavelProcessoBusiness.Excluir(remover.AreaResponsavelProcessoID);
                        processo.AreasResponsaveis.Remove(remover);
                    }

                    // insere instancias novas
                    var instanciasNovas = Entidade.AreasResponsaveis.Where(x => x.AreaResponsavelProcessoID == 0);
                    foreach (var item in instanciasNovas)
                    {
                        ValidarInstanciaAtiva(item.AreaID);
                        if (!EhValido) return;

                        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                        // OBS.: O UsuarioCadastroID E DataCadastro SERÃO SETADOS NO MOMENTO DA FINALIZACAO DA MONTAGEM DE PROCESSO.
                        // É PREENCHIDO AQUI POR QUE É NOT NULL.
                        // QUEM FINALIZA A MONTAGEM É RESPONSAVEL PELAS INFORMAÇÕES.
                        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                        item.UsuarioCadastroID = UsuarioLogado.UsuarioID;
                        item.DataCadastro = _dataInicioOperacao;
                        processo.AreasResponsaveis.Add(item);
                    }

                    if (processo is ProcessoPessoaJuridica)
                    {
                        if (!ValidaSeAreaPodeSerAdicionada(processo, processo.AreasResponsaveisAtivas.Select(x => x.AreaID)))
                        {
                            EhValido = false;
                            AdicionarMensagem("A câmara não pode ser adicionada, pois o processo não contém nenhum responsável que a mesma possa relatar!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                            return;
                        }
                    }

                    processo.DataAtualizacao = _dataInicioOperacao;
                    processo.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                    EhValido = _repository.Atualizar(processo);

                    if (EhValido)
                    {
                        foreach (var areaResponsavelProcesso in processo.AreasResponsaveisAtivas.Where(a => a.Area == null))
                        {
                            _areaBusiness.Obter(areaResponsavelProcesso.AreaID);
                            areaResponsavelProcesso.Area = _areaBusiness.Entidade;
                        }

                        AdicionarMensagem("Instância(s) salva(s) com sucesso!", ETipoMensagem.SUCESSO);
                        EhValido = true;
                        transacao.Complete();
                    }
                    else
                    {
                        AdicionarMensagem("Não foi possível salvar a(s) instância(s)!", ETipoMensagem.ERRO);
                        EhValido = false;
                        transacao.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                AdicionarMensagem("Erro ao salvar a(s) Instância(s)!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public bool ValidaSeAreaPodeSerAdicionada(Processo processo, IEnumerable<int> areas)
        {
            switch ((EServicoPessoaJuridica)processo.Solicitacao.ServicoID)
            {
                case EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços:
                case EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico:
                case EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio:
                case EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                case EServicoPessoaJuridica.Registro_de_Entidade_de_Classe:
                case EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino:
                case EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                    var areaBusiness = new AreaBusiness();
                    var processoPessoaJuridica = (ProcessoPessoaJuridica)processo;
                    if (processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridicaValidos.Any())
                    {
                        var listaTitulos = processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridicaValidos.Where(x => x.TituloProfissional != null).Select(t => t.TituloProfissional).Distinct().ToList();
                        foreach (var responsavel in processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridicaValidos.Where(x => x.TituloProfissional != null))
                            listaTitulos.AddRange(responsavel.ResponsavelTecnico.TitulosAtivos.Select(x => x.TituloProfissional).ToList());

                        listaTitulos = listaTitulos.Distinct().ToList();
                        foreach (var item in areas)
                        {
                            //Verifica se todos os titulos (que estao no processo e os de cada profissional) não podem ser relatados pela câmara especifíca
                            if (listaTitulos.All(x => !areaBusiness.ModalidadeCursoEhDaArea(x.ModalidadeCursoValorID, item))) return false;
                        }
                    }
                    break;
            }

            return true;
        }

        public bool HouveAlteracaoInformacoesComplementares(Processo processo, Processo processoTela)
        {
            if (processo is ProcessoPessoaFisica processoPessoaFisica)
            {
                var processoPessoaFisicaTela = (ProcessoPessoaFisica)processoTela;

                if (processoPessoaFisicaTela.Titulos == null)
                    processoPessoaFisicaTela.Titulos = new List<TituloProcessoPessoaFisica>();

                if (processoPessoaFisicaTela.Titulos.Count != processoPessoaFisica.TitulosAtivos.Count())
                    return true;

                if (processoPessoaFisicaTela.Titulos.Any(x => x.TituloProcessoPessoaFisicaID == 0))
                    return true;

                // se usuario alterou a grid e nao salvou
                foreach (var item in processoPessoaFisicaTela.Titulos.Where(x => x.TituloProcessoPessoaFisicaID != 0))
                {
                    var tBanco = processoPessoaFisica.TitulosAtivos.First(x => x.TituloProcessoPessoaFisicaID == item.TituloProcessoPessoaFisicaID);
                    if (tBanco.TituloProfissionalID != item.TituloProfissionalID ||
                        tBanco.DataColacaoConclusao != item.DataColacaoConclusao ||
                        tBanco.InstituicaoCursoID != item.InstituicaoCursoID ||
                        tBanco.Atribuicao != item.Atribuicao ||
                        tBanco.DataFim != item.DataFim)
                        return true;
                }

                if (processoPessoaFisica.Solicitacao.ServicoID == (int)EServicoPF.Visto_Profissional_)
                {
                    if (processoPessoaFisica.UFRegistroID != processoPessoaFisicaTela.UFRegistroID) return true;

                    if (processoPessoaFisica.NumeroRegistro != processoPessoaFisicaTela.NumeroRegistro) return true;
                }
            }
            else
            {
                // ProcessoPessoaJuridica
                var processoPessoaJuridica = (ProcessoPessoaJuridica)processo;
                var processoPessoaJuridicaTela = (ProcessoPessoaJuridica)processoTela;

                if (processoPessoaJuridica.Solicitacao.ServicoID == (int)EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços
                    || processoPessoaJuridica.Solicitacao.ServicoID == (int)EServicoPessoaJuridica.Visto_para_Licitação)
                {
                    if (processoPessoaJuridica.UFRegistroID != processoPessoaJuridicaTela.UFRegistroID) return true;

                    if (processoPessoaJuridica.NumeroRegistro != processoPessoaJuridicaTela.NumeroRegistro) return true;
                }

                if (processoPessoaJuridica.Solicitacao.ServicoID == (int)EServicoPessoaJuridica.Regularização)
                {
                    if (processoPessoaJuridica.Restricao != processoPessoaJuridicaTela.Restricao) return true;
                }
            }

            return false;
        }

        public bool HouveAlteracaoInstancias(Processo processo, Processo processoTela)
        {
            // se há diferença na lista, houve alteração
            if (processoTela.AreasResponsaveis.Count != processo.AreasResponsaveis.Count) return true;

            // se existir um com id zero é pq ainda não foi salvo
            if (processoTela.AreasResponsaveis.Any(x => x.AreaResponsavelProcessoID == 0)) return true;

            // verifica se tem alteracao de informação em registro já anteriormente salvo
            foreach (var item in processoTela.AreasResponsaveis.Where(x => x.AreaResponsavelProcessoID != 0))
            {
                var areaBanco = processo.AreasResponsaveis.First(x => x.AreaResponsavelProcessoID == item.AreaResponsavelProcessoID);
                if (item.AreaID != areaBanco.AreaID || item.Relato != areaBanco.Relato || item.TituloProfissionalID != areaBanco.TituloProfissionalID || item.SituacaoValorID != areaBanco.SituacaoValorID) return true;
            }

            return false;
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public void EstadoValido(IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            if (Entidade == null || Entidade.ProcessoID == 0)
            {
                AdicionarQuebraDeRegra("Informe o Processo!");
                return;
            }

            if (Entidade.SituacaoValorID != ESituacaoProcessoAtendimento.PRÉ_CADASTRO)
            {
                AdicionarQuebraDeRegra("Esse processo não pode ser alterado, pois já foi finalizado!");
                return;
            }

            if (Entidade.AreasResponsaveis == null || !Entidade.AreasResponsaveis.Any())
            {
                AdicionarQuebraDeRegra("Informe pelo menos uma Área Responsável (Instâncias)!");
                return;
            }

            foreach (var areaResponsavelProcesso in Entidade.AreasResponsaveisAtivas)
            {
                ValidarInstanciaAtiva(areaResponsavelProcesso.AreaID);
            }

            if (!EhValido) return;

            // nao geram processo para camara. decisao é tomada pelo antendente que preenche. excessao para alteracao de dados cadastrais que pode 
            if (new[]
            {
                (int)EServicoPF.Visto_Profissional_,
                (int)EServicoPF.Comunicação_de_Falecimento,
                (int)EServicoPF.Expedição_2ª_Via_da_Carteira_,
                (int)EServicoPF.Expedição_2ª_Via_da_Carteira_____extravio_________,
                (int)EServicoPF.Expedição_2ª_Via_da_Carteira_____validade_________,
                (int)EServicoPF.Expedição_2ª_Via_da_Carteira_____alteração_de_dados_________,
                (int)EServicoPF.Alteração_de_Dados_Cadastrais,
                (int)EServicoPF.Regularização,
                (int)EServicoPF.Regularização_de_Título__________Cadastrado_em_outro_Crea,
                (int)EServicoPessoaJuridica.Visto_para_Licitação,
                (int)EServicoPessoaJuridica.Regularização,
                (int)EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO
            }.Contains(Entidade.Solicitacao.ServicoID))
            {
                // somente alteracao de dados cadastrais pode gerar processo para a instancia
                if (Entidade.Solicitacao.ServicoID != (int)EServicoPF.Alteração_de_Dados_Cadastrais && Entidade.AreasResponsaveis.Any(x => x.SituacaoValorID == ESituacaoAreaResponsavelProcessoAtendimento.AGUARDANDO_PARECER_DA_INSTÂNCIA))
                {
                    AdicionarQuebraDeRegra("Esse serviço não permite que seja gerado processo para instância!");
                    return;
                }

                if (Entidade.AreasResponsaveis.Any(x => x.SituacaoValorID == null || string.IsNullOrEmpty(x.Relato)))
                {
                    AdicionarQuebraDeRegra("Preencha a situação/relato das Instâncias!");
                    return;
                }
            }

            //Tarefa 53209 
            //else
            //{
            //    // força preenchimento caso o usuario tente burlar
            //    Entidade.AreasResponsaveis.ToList().ForEach(x =>
            //    {
            //        x.SituacaoValorID = ESituacaoAreaResponsavelProcessoAtendimento.AGUARDANDO_PARECER_DA_INSTÂNCIA;
            //        x.Relato = null;
            //    });
            //}

            if (Entidade is ProcessoPessoaFisica)
            {
                EstadoValidoProcessoPessoaFisica();
                return;
            }

            EstadoValidoProcessoPessoaJuridica(faixaPontuacaoEmpresaEspecialApp);
        }

        public bool PodeFinalizar(IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            if (Entidade == null || Entidade.ProcessoID == 0)
            {
                AdicionarMensagem("Informe o Processo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            Entidade = Obter(Entidade.ProcessoID);
            EstadoValido(faixaPontuacaoEmpresaEspecialApp);
            return EhValido;
        }

        public void FinalizarMontagem(ITituloFinanceiroArtApplication tituloFinanceiroArtApp, IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            if (Entidade == null || Entidade.ProcessoID == 0)
            {
                AdicionarMensagem("Informe o Processo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade = Obter(Entidade.ProcessoID);
            EstadoValido(faixaPontuacaoEmpresaEspecialApp);
            if (!EhValido) return;

            _dataInicioOperacao = Now;
            Entidade.DataAtualizacao = _dataInicioOperacao;
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.SituacaoValorID = ESituacaoProcessoAtendimento.GERADO;
            Entidade.Historico = new List<HistoricoProcesso>();
            Entidade.AdicionarHistorico(new HistoricoProcesso(ESituacaoProcessoAtendimento.GERADO, UsuarioLogado.UsuarioID), UsuarioLogado.UsuarioID);

            // ESSE PEDAÇO SÓ MONTA A ESTRUTURA DOS HISTÓRICOS 
            // NÃO COLOCAR REGRAS ESPECÍFICAS POR TIPO AQUI // COLOCAR NO PASSO SEGUINTE A ESSE
            // casos que não dão continuidade após a finalização da montagem. Não vão para as câmaras.            
            if (new[]
            {
                (int)EServicoPF.Visto_Profissional_,
                (int)EServicoPF.Comunicação_de_Falecimento,
                (int)EServicoPF.Expedição_2ª_Via_da_Carteira_,
                (int)EServicoPF.Expedição_2ª_Via_da_Carteira_____extravio_________,
                (int)EServicoPF.Expedição_2ª_Via_da_Carteira_____validade_________,
                (int)EServicoPF.Expedição_2ª_Via_da_Carteira_____alteração_de_dados_________,
                (int)EServicoPF.Alteração_de_Dados_Cadastrais,
                (int)EServicoPF.Regularização,
                (int)EServicoPF.Regularização_de_Título__________Cadastrado_em_outro_Crea,
                (int)EServicoPessoaJuridica.Visto_para_Licitação,
                (int)EServicoPessoaJuridica.Regularização,
                (int)EServicoPessoaJuridica.Alteração_Contratual,
                (int)EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO
            }.Contains(Entidade.Solicitacao.ServicoID))
            {
                if (Entidade.Solicitacao.ServicoID == (int)EServicoPessoaJuridica.Alteração_Contratual && Entidade.AreasResponsaveis.Any(x => x.SituacaoValorID == ESituacaoAreaResponsavelProcessoAtendimento.AGUARDANDO_PARECER_DA_INSTÂNCIA))
                {
                    // não finaliza e segue para instancia
                    foreach (var item in Entidade.AreasResponsaveis)
                    {
                        item.Historico.Add(new HistoricoRelato
                        {
                            SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Distribuição,
                            DataCadastro = _dataInicioOperacao,
                            UsuarioCadastroID = UsuarioLogado.UsuarioID
                        });
                    }
                }
                else
                {
                    Entidade.SituacaoValorID = ESituacaoProcessoAtendimento.FINALIZADO;
                    Entidade.AdicionarHistorico(new HistoricoProcesso(ESituacaoProcessoAtendimento.FINALIZADO, UsuarioLogado.UsuarioID), UsuarioLogado.UsuarioID);
                }
            }
            else
            {
                // prepara os históricos para serem relatados
                foreach (var item in Entidade.AreasResponsaveis)
                {
                    item.Historico.Add(new HistoricoRelato
                    {
                        SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Distribuição,
                        DataCadastro = _dataInicioOperacao,
                        UsuarioCadastroID = UsuarioLogado.UsuarioID
                    });
                }
            }

            using (var transacao = new TransactionScope())
            {
                try
                {
                    if (Entidade.AreasResponsaveis != null && Entidade.AreasResponsaveis.Any())
                    {
                        foreach (var item in Entidade.AreasResponsaveis)
                        {
                            item.DataCadastro = _dataInicioOperacao;
                            item.UsuarioCadastroID = UsuarioLogado.UsuarioID;
                        }
                    }

                    EhValido = _repository.Atualizar(Entidade);
                    if (EhValido)
                    {
                        // Regularização PF deferimetno
                        if (Entidade.Solicitacao.ServicoID == (int)EServicoPF.Regularização && Entidade.AreasResponsaveis.Any(x => x.SituacaoValorID == ESituacaoAreaResponsavelProcessoAtendimento.DEFERIDO))
                        {
                            _profissionalSistemaBusiness.UsuarioLogado = UsuarioLogado;
                            _profissionalSistemaBusiness.Entidade = new ProfissionalSistema { CpfCnpj = Entidade.Solicitacao.Pessoa.CpfCnpj };
                            _profissionalSistemaBusiness.RegularizacaoTitulos((ProcessoPessoaFisica)Entidade);
                            if (!_profissionalSistemaBusiness.EhValido)
                            {
                                AdicionarQuebraDeRegra("Erro ao atualizar os títulos do profissional!");
                                AdicionarMensagens(_profissionalSistemaBusiness.ObterMensagens());
                            }
                        }

                        if (EhValido)
                        {
                            // servicos que finalizam no momento da finalizacao da montagem de processo // todos as instancias tem que deferir para realizar a solicitacao
                            if (Entidade.AreasResponsaveis.Any(x => x.SituacaoValorID == ESituacaoAreaResponsavelProcessoAtendimento.DEFERIDO) && new[]
                            {
                                (int)EServicoPF.Visto_Profissional_,
                                (int)EServicoPF.Comunicação_de_Falecimento,
                                (int)EServicoPF.Expedição_2ª_Via_da_Carteira_,
                                (int)EServicoPF.Expedição_2ª_Via_da_Carteira_____extravio_________,
                                (int)EServicoPF.Expedição_2ª_Via_da_Carteira_____validade_________,
                                (int)EServicoPF.Expedição_2ª_Via_da_Carteira_____alteração_de_dados_________,
                                (int)EServicoPF.Alteração_de_Dados_Cadastrais,
                                (int)EServicoPessoaJuridica.Visto_para_Licitação,
                                (int)EServicoPessoaJuridica.Regularização,
                                (int)EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO,
                                (int)EServicoPF.Regularização_de_Título__________Cadastrado_em_outro_Crea,
                            }.Contains(Entidade.Solicitacao.ServicoID))
                            {
                                //////////////////////////////////////////////////////
                                // OPERACOES ESPECIFICAS POR SERVICO /////////////////
                                //////////////////////////////////////////////////////
                                switch (Entidade.Solicitacao.ServicoID)
                                {
                                    case (int)EServicoPF.Comunicação_de_Falecimento:
                                        _profissionalSistemaBusiness.UsuarioLogado = UsuarioLogado;
                                        _profissionalSistemaBusiness.Entidade = new ProfissionalSistema { PessoaID = Entidade.Solicitacao.PessoaID };
                                        _profissionalSistemaBusiness.Inativar(EMotivoSituacaoProfissionalSistema.FALECIMENTO, Entidade.ProcessoID);
                                        if (!_profissionalSistemaBusiness.EhValido)
                                        {
                                            EhValido = false;
                                            AdicionarMensagens(_profissionalSistemaBusiness.ObterMensagens());
                                        }
                                        break;
                                    case (int)EServicoPF.Regularização_de_Título__________Cadastrado_em_outro_Crea:
                                        _profissionalSistemaBusiness.RegularizacaoDeTituloCadastradoEmOutroCrea((ProcessoPessoaFisica)Entidade, UsuarioLogado.UsuarioID);
                                        if (!_profissionalSistemaBusiness.EhValido)
                                        {
                                            EhValido = false;
                                            AdicionarMensagens(_profissionalSistemaBusiness.ObterMensagens());
                                        }
                                        break;
                                    case (int)EServicoPF.Visto_Profissional_:
                                        _profissionalSistemaBusiness.UsuarioLogado = UsuarioLogado;
                                        _profissionalSistemaBusiness.Entidade = new ProfissionalSistema { CpfCnpj = Entidade.Solicitacao.Pessoa.CpfCnpj };
                                        _profissionalSistemaBusiness.InserirVisto(Entidade as ProcessoPessoaFisica);
                                        if (!_profissionalSistemaBusiness.EhValido)
                                        {
                                            AdicionarQuebraDeRegra("Erro ao salvar o visto do profissional!");
                                            AdicionarMensagens(_profissionalSistemaBusiness.ObterMensagens());
                                            transacao.Dispose();
                                            return;
                                        }
                                        break;
                                    case (int)EServicoPessoaJuridica.Visto_para_Licitação:
                                        _empresaSistemaBusiness.UsuarioLogado = UsuarioLogado;
                                        _empresaSistemaBusiness.FazerAlteracoesDeferimento(Entidade, 0, tituloFinanceiroArtApp, geraAnuidadeEmpresaApp, faixaPontuacaoEmpresaEspecialApp);
                                        AdicionarMensagens(_empresaSistemaBusiness.ObterMensagens());
                                        if (!_empresaSistemaBusiness.EhValido)
                                        {
                                            AdicionarQuebraDeRegra("Erro ao salvar o visto da empresa!");
                                            AdicionarMensagens(_empresaSistemaBusiness.ObterMensagens());
                                            transacao.Dispose();
                                            return;
                                        }
                                        break;
                                    case (int)EServicoPessoaJuridica.Regularização:
                                        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                                        // se for adicionar mais campos, não esquecer de fazer uma cópia de alguma informação no PrepararMontagemProcesso() // 
                                        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                                        var ppj = (ProcessoPessoaJuridica)Entidade;
                                        _empresaSistemaBusiness.UsuarioLogado = UsuarioLogado;
                                        _empresaSistemaBusiness.Regularizar(tituloFinanceiroArtApp, ppj);
                                        if (!_empresaSistemaBusiness.EhValido)
                                        {
                                            EhValido = false;
                                            AdicionarMensagens(_empresaSistemaBusiness.ObterMensagens());
                                            transacao.Dispose();
                                            return;
                                        }
                                        break;

                                    case (int)EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO:
                                        ppj = (ProcessoPessoaJuridica)Entidade;

                                        List<Art> arts = new List<Art>();
                                        List<ArtSistemaLegado> artsLegado = new List<ArtSistemaLegado>();


                                        foreach (var artproc in ppj.Arts) 
                                        {
                                            if (artproc.Art != null) 
                                            { 
                                                arts.Add(artproc.Art);
                                                continue;
                                            }
                                            else
                                                artsLegado.Add(_artGaleraRepository.Obter(x=>x.NumeroArt ==  artproc.NumeroArt && x.EmpresaContratada.CNPJ == ppj.Solicitacao.Pessoa.CpfCnpj));
                                        }                                       

                                        ((ProcessoPessoaJuridica)Entidade).GerarCertidaoDeferimento(ETipoCertidaoPJ.Acervo_Operacional,arts,artsLegado,UsuarioLogado.UsuarioID);
                                        if (!Entidade.EhValido)
                                        {                                            
                                            AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
                                            transacao.Dispose();
                                            return;
                                        }
                                        break;
                                }
                            }
                            else
                                new ProcessoBusiness { UsuarioLogado = UsuarioLogado }.CriarVotoProcesso(Entidade);

                            if (EhValido)
                                EhValido = _repository.Atualizar(Entidade);

                            if (EhValido)
                            {
                                if ((EServicoPF)Entidade.Solicitacao.ServicoID == EServicoPF.Interrupção_de_Registro)
                                {
                                    _profissionalSistemaBusiness.UsuarioLogado = UsuarioLogado;
                                    _profissionalSistemaBusiness.Entidade = new ProfissionalSistema { PessoaID = Entidade.Solicitacao.PessoaID };
                                    _profissionalSistemaBusiness.Inativar(EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO, Entidade.ProcessoID);
                                    EhValido = _profissionalSistemaBusiness.EhValido;
                                    AdicionarMensagens(_profissionalSistemaBusiness.ObterMensagens());

                                }
                                else if ((EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID == EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica)
                                {
                                    _empresaSistemaBusiness.UsuarioLogado = UsuarioLogado;
                                    _empresaSistemaBusiness.CancelarRegistro(Entidade.Solicitacao.PessoaID, Entidade.ProcessoID);
                                    EhValido = _empresaSistemaBusiness.EhValido;
                                    AdicionarMensagens(_empresaSistemaBusiness.ObterMensagens());
                                }
                            }
                        }
                    }

                    if (EhValido) transacao.Complete();
                }
                catch (Exception ex)
                {
                    EhValido = false;
                    new NLogLogger().Error(ex);
                }

                if (EhValido)
                    AdicionarMensagem("Montagem do Processo finalizada com sucesso!", ETipoMensagem.SUCESSO);
                else
                    AdicionarMensagem("Erro ao finalizar a Montagem de Processo!", ETipoMensagem.ERRO);
            }
        }

        public void InserirAnexoOpcional(AnexoProcesso anexoProcesso, string nomeBanco)
        {
            if (anexoProcesso == null)
            {
                AdicionarQuebraDeRegra("Informe o Anexo Opcional!");
                return;
            }

            if (anexoProcesso.ProcessoID == 0)
            {
                AdicionarQuebraDeRegra("Informe o Processo!");
                return;
            }

            var processo = Obter(anexoProcesso.ProcessoID);
            if (processo == null)
            {
                AdicionarQuebraDeRegra("Processo não encontrado!");
                return;
            }

            if (processo.SituacaoValorID != ESituacaoProcessoAtendimento.PRÉ_CADASTRO)
            {
                AdicionarQuebraDeRegra("Não é possível inserir um anexo para um processo com a montagem já finalizada!");
                return;
            }

            _anexoProcessoBusiness.UsuarioLogado = UsuarioLogado;
            _anexoProcessoBusiness.Entidade = anexoProcesso;
            _anexoProcessoBusiness.Inserir(nomeBanco);
            EhValido = _anexoProcessoBusiness.EhValido;
            AdicionarMensagens(_anexoProcessoBusiness.ObterMensagens());
        }

        public void ExcluirAnexoOpcional(int anexoProcessoID)
        {
            var anexoProcesso = _anexoProcessoBusiness.Obter(anexoProcessoID);
            if (anexoProcesso == null)
            {
                AdicionarQuebraDeRegra("Anexo não encontrado!");
                return;
            }

            if (anexoProcesso.Processo.SituacaoValorID != ESituacaoProcessoAtendimento.PRÉ_CADASTRO)
            {
                AdicionarQuebraDeRegra("O anexo desse processo não pode mais ser excluído, pois já foi finalizado o processo de montagem!");
                return;
            }

            _anexoProcessoBusiness.UsuarioLogado = UsuarioLogado;
            _anexoProcessoBusiness.Excluir(anexoProcesso);
            EhValido = _anexoProcessoBusiness.EhValido;
            AdicionarMensagens(_anexoProcessoBusiness.ObterMensagens());
        }

        public Anexo ObterAnexoSolicitacao(int processoID, int solicitacaoItemID)
        {
            if (processoID == 0 || solicitacaoItemID == 0) return null;

            var processo = Obter(processoID);
            // segurança para não requisitar aleatório
            if (processo.Solicitacao.ItensConferencia == null || processo.Solicitacao.ItensConferencia != null && processo.Solicitacao.ItensConferencia.All(x => x.SolicitacaoItemID != solicitacaoItemID))
                return null;

            return new SolicitacaoBusiness().ObterAnexo(solicitacaoItemID);
        }

        public Anexo ObterAnexoOpcional(int processoID, int anexoProcessoID)
        {
            if (processoID == 0 || anexoProcessoID == 0) return null;

            var processo = Obter(processoID);
            // segurança para não requisitar aleatório
            if (processo.Anexos.All(x => x.AnexoProcessoID != anexoProcessoID)) return null;

            return _anexoProcessoBusiness.ObterAnexo(anexoProcessoID);
        }

        public IQueryable<Usuario> UsuariosMontagemProcesso()
        {
            return _repository.ObterTodos().Select(x => x.UsuarioCadastro).Distinct();
        }

        private void PreparaSalvarInformacoesPessoaFisica(ref ProcessoPessoaFisica processoPessoaFisica)
        {
            var processoPessoaFisicaTela = (ProcessoPessoaFisica)Entidade;

            switch ((EServicoPF)processoPessoaFisica.Solicitacao.ServicoID)
            {
                case EServicoPF.Baixa_de_ART:
                case EServicoPF.Cancelamento_de_ART:
                case EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago:
                case EServicoPF.Registro_de_ART_a_Posteriori:
                case EServicoPF.Registro_de_Atestado:
                case EServicoPF.Baixa_de_ART_com_Registro_de_Atestado:
                    // remove aqueles removidos da tela
                    var artsTelaSemNovos = processoPessoaFisicaTela.Arts.Where(x => x.ArtProcessoPessoaFisicaID != 0).Select(x => x.ArtProcessoPessoaFisicaID);
                    var artsBanco = processoPessoaFisica.Arts.Select(t => t.ArtProcessoPessoaFisicaID).ToList();
                    var artsRemovidas = artsBanco.Where(x => !artsTelaSemNovos.Contains(x));
                    foreach (var item in artsRemovidas)
                    {
                        var remover = processoPessoaFisica.Arts.First(x => x.ArtProcessoPessoaFisicaID == item);
                        _artProcessoPessoaFisicaBusiness.Excluir(remover.ArtProcessoPessoaFisicaID);
                        processoPessoaFisica.Arts.Remove(remover);
                    }

                    // insere os novos
                    var artsNovas = processoPessoaFisicaTela.Arts.Where(x => x.ArtProcessoPessoaFisicaID == 0);
                    foreach (var item in artsNovas)
                    {
                        item.SituacaoValorID = ESituacaoArtProcessoPessoaFisica.ATIVA;
                        item.DataCadastro = _dataInicioOperacao;
                        item.UsuarioCadastroID = UsuarioLogado.UsuarioID;
                        processoPessoaFisica.Arts.Add(item);
                    }
                    break;
                case EServicoPF.Anotação_de_Curso:
                case EServicoPF.Alteração_de_Dados_Cadastrais:
                case EServicoPF.Inclusão_de_Novo_Título:
                case EServicoPF.Registro:
                case EServicoPF.Regularização:
                case EServicoPF.Regularização_de_Título__________Cadastrado_em_outro_Crea:
                case EServicoPF.Registro_Definitivo__________Diplomados_no_exterior:
                case EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo:
                case EServicoPF.Prorrogação_da_Validade_de_Registro_Provisório:
                    // Edita a cópia das informações de titulos informados na solicitação // não pode inserir registros novos
                    foreach (var item in processoPessoaFisicaTela.Titulos)
                    {
                        var tituloBanco = processoPessoaFisica.TitulosAtivos.First(x => x.TituloProcessoPessoaFisicaID == item.TituloProcessoPessoaFisicaID);
                        tituloBanco.TituloProfissionalID = item.TituloProfissionalID == 0 ? null : item.TituloProfissionalID;
                        tituloBanco.DataColacaoConclusao = item.DataColacaoConclusao == new DateTime() ? null : item.DataColacaoConclusao;
                        tituloBanco.InstituicaoCursoID = item.InstituicaoCursoID == 0 ? null : item.InstituicaoCursoID;
                        tituloBanco.TipoRegistroPessoaFisicaValorID = item.TipoRegistroPessoaFisicaValorID == 0 ? null : item.TipoRegistroPessoaFisicaValorID;
                        tituloBanco.ModalidadeEnsinoValorID = item.ModalidadeEnsinoValorID == 0 ? null : item.ModalidadeEnsinoValorID;
                        tituloBanco.Atribuicao = item.Atribuicao;
                        tituloBanco.Restricao = item.Restricao;
                        tituloBanco.DataFim = item.DataFim;
                    }

                    if (processoPessoaFisica.Solicitacao.ServicoID == (int)EServicoPF.Registro)
                        processoPessoaFisica.EhSecai = processoPessoaFisicaTela.EhSecai;
                    break;
                case EServicoPF.Visto_Profissional_:
                    processoPessoaFisica.NumeroRegistro = string.IsNullOrEmpty(processoPessoaFisicaTela.NumeroRegistro) ? null : processoPessoaFisicaTela.NumeroRegistro;
                    processoPessoaFisica.UFRegistroID = processoPessoaFisicaTela.UFRegistroID;
                    //p.RegistroNacionalProfissional // obs.: não pode ser alterado //

                    if (processoPessoaFisicaTela.Titulos == null)
                        processoPessoaFisicaTela.Titulos = new List<TituloProcessoPessoaFisica>();
                    // Edita os registros já existentes
                    foreach (var item in processoPessoaFisicaTela.Titulos.Where(x => x.TituloProcessoPessoaFisicaID != 0))
                    {
                        var tituloBanco = processoPessoaFisica.TitulosAtivos.First(x => x.TituloProcessoPessoaFisicaID == item.TituloProcessoPessoaFisicaID);
                        tituloBanco.TituloProfissionalID = item.TituloProfissionalID;
                        tituloBanco.DataColacaoConclusao = item.DataColacaoConclusao;
                        tituloBanco.InstituicaoCursoID = item.InstituicaoCursoID;
                        tituloBanco.TipoRegistroPessoaFisicaValorID = item.TipoRegistroPessoaFisicaValorID;
                        tituloBanco.ModalidadeEnsinoValorID = item.ModalidadeEnsinoValorID;
                        tituloBanco.Atribuicao = item.Atribuicao;
                        tituloBanco.Restricao = item.Restricao;
                        tituloBanco.DataFim = item.DataFim;
                    }

                    // remove aqueles removidos da tela
                    var titulosTelaSemNovos = processoPessoaFisicaTela.Titulos.Where(x => x.TituloProcessoPessoaFisicaID != 0).Select(x => x.TituloProcessoPessoaFisicaID);
                    var titulosBanco = processoPessoaFisica.TitulosAtivos.Select(t => t.TituloProcessoPessoaFisicaID).ToList();
                    var titulosRemovidos = titulosBanco.Where(x => !titulosTelaSemNovos.Contains(x));
                    foreach (var item in titulosRemovidos)
                    {
                        var remover = processoPessoaFisica.TitulosAtivos.First(x => x.TituloProcessoPessoaFisicaID == item);
                        _tituloProcessoPessoaFisicaBusiness.Excluir(remover.TituloProcessoPessoaFisicaID);
                        processoPessoaFisica.Titulos.Remove(remover);
                    }

                    // insere os novos
                    var titulosNovos = processoPessoaFisicaTela.Titulos.Where(x => x.TituloProcessoPessoaFisicaID == 0);
                    foreach (var item in titulosNovos)
                    {
                        item.SituacaoValorID = ESituacaoTituloProcessoPessoaFisica.ATIVO;
                        item.DataCadastro = _dataInicioOperacao;
                        item.UsuarioCadastroID = UsuarioLogado.UsuarioID;
                        processoPessoaFisica.Titulos.Add(item);
                    }
                    break;
            }
        }
        private void PreparaSalvarInformacoesPessoaJuridica(ref ProcessoPessoaJuridica processoPessoaJuridica)
        {
            var processoPessoaJuridicaTela = (ProcessoPessoaJuridica)Entidade;

            IEnumerable<int> responsaveisTelaSemNovos;
            switch ((EServicoPessoaJuridica)processoPessoaJuridica.Solicitacao.ServicoID)
            {
                case EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico:
                case EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                case EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                case EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico:
                case EServicoPessoaJuridica.Regularização:
                case EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                    // Edita a cópia das informações dos responsáveis informados na solicitação

                    foreach (var item in processoPessoaJuridicaTela.ResponsaveisTecnicoProcessoPessoaJuridica)
                    {
                        if (!_responsavelTecnicoProcessoPessoaJuridicaBusiness.ValidarResponsavel(item))
                        {
                            AdicionarMensagens(_responsavelTecnicoProcessoPessoaJuridicaBusiness.ObterMensagens());
                            EhValido = false;
                            return;
                        }

                        var responsavel = processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.FirstOrDefault(x => x.ResponsavelTecnicoProcessoPessoaJuridicaID == item.ResponsavelTecnicoProcessoPessoaJuridicaID);
                        if (responsavel != null)
                        {
                            responsavel.ProfissionalSistemaID = item.ProfissionalSistemaID;
                            responsavel.TituloProfissionalID = item.TituloProfissionalID;
                            if (!responsavel.ProfissionalParaExclusao)
                            {
                                responsavel.CargaHorariaTrabalhoDiaria = item.CargaHorariaTrabalhoDiaria;
                                responsavel.CargoDesempenhoValorID = item.CargoDesempenhoValorID;
                                responsavel.ConstaComoResponsavelNaCertidao = item.ConstaComoResponsavelNaCertidao;
                                responsavel.NumeroArt = item.NumeroArt;
                                responsavel.ArtID = _artRepository.ObterPorNumero(responsavel.NumeroArt)?.ArtID;
                                responsavel.FormaContratacaoValorID = item.FormaContratacaoValorID;
                                responsavel.ProlaboreRemuneracao = item.ProlaboreRemuneracao;
                                responsavel.RequerExcepcionalidade = item.RequerExcepcionalidade;
                                responsavel.SolicitacaoExcepcionalidadeID = item.SolicitacaoExcepcionalidadeID;
                                responsavel.VinculoEmpregaticioValorID = item.VinculoEmpregaticioValorID;
                                responsavel.DataAtualizacao = _dataInicioOperacao;
                                responsavel.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                            }

                            if ((EServicoPessoaJuridica)processoPessoaJuridica.Solicitacao.ServicoID == EServicoPessoaJuridica.Regularização)
                            {
                                responsavel.DataInicio = item.DataInicio;
                                if (responsavel.ProfissionalParaExclusao)
                                    responsavel.DataFinal = item.DataFinal;
                            }

                        }
                    }

                    // remove aqueles removidos da tela
                    responsaveisTelaSemNovos = processoPessoaJuridicaTela.ResponsaveisTecnicoProcessoPessoaJuridica.Where(x => x.ResponsavelTecnicoProcessoPessoaJuridicaID != 0).Select(x => x.ResponsavelTecnicoProcessoPessoaJuridicaID);
                    var responsaveisBanco = processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Select(t => t.ResponsavelTecnicoProcessoPessoaJuridicaID).ToList();
                    var responsaveisRemovidas = responsaveisBanco.Where(x => !responsaveisTelaSemNovos.Contains(x));
                    foreach (var item in responsaveisRemovidas)
                    {
                        var remover = processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.First(x => x.ResponsavelTecnicoProcessoPessoaJuridicaID == item);
                        _responsavelTecnicoProcessoPessoaJuridicaBusiness.Excluir(remover.ResponsavelTecnicoProcessoPessoaJuridicaID);
                        processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Remove(remover);
                    }

                    // insere os novos
                    var responsaveisNovos = processoPessoaJuridicaTela.ResponsaveisTecnicoProcessoPessoaJuridica.Where(x => x.ResponsavelTecnicoProcessoPessoaJuridicaID == 0);
                    foreach (var item in responsaveisNovos)
                    {
                        item.SituacaoValorID = ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO;
                        item.DataCadastro = _dataInicioOperacao;
                        item.UsuarioCadastroID = UsuarioLogado.UsuarioID;
                        if ((EServicoPessoaJuridica)processoPessoaJuridica.Solicitacao.ServicoID != EServicoPessoaJuridica.Regularização)
                        {
                            item.DataInicio = null;
                            item.DataFinal = null;
                        }
                        processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Add(item);
                    }
                    break;
            }

            switch ((EServicoPessoaJuridica)processoPessoaJuridica.Solicitacao.ServicoID)
            {
                case EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços:
                case EServicoPessoaJuridica.Visto_para_Licitação:
                    processoPessoaJuridica.NumeroRegistro = string.IsNullOrEmpty(processoPessoaJuridicaTela.NumeroRegistro) ? null : processoPessoaJuridicaTela.NumeroRegistro;
                    processoPessoaJuridica.UFRegistroID = processoPessoaJuridicaTela.UFRegistroID;
                    processoPessoaJuridica.DataValidadeVisto = processoPessoaJuridicaTela.DataValidadeVisto;
                    break;
                case EServicoPessoaJuridica.Regularização:
                    processoPessoaJuridica.Restricao = processoPessoaJuridicaTela.Restricao;
                    processoPessoaJuridica.DataValidadeVisto = processoPessoaJuridicaTela.DataValidadeVisto;
                    break;
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                case EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                case EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                    processoPessoaJuridica.DataValidadeVisto = processoPessoaJuridicaTela.DataValidadeVisto;
                    break;
            }
        }
        private void EstadoValidoProcessoPessoaFisica()
        {
            var processoPessoaFisica = (ProcessoPessoaFisica)Entidade;
            var profissionalSistema = Entidade.Solicitacao.Pessoa as ProfissionalSistema;

            if (Entidade.Solicitacao.SolicitacaoGeraCertidaoPessoaFisica() && profissionalSistema != null)
            {
                //TFS 3243
                //profissionalSistema.VerificaSePodeEmitirCertidaoValidandoEstadoValidoDoTitulo();
                profissionalSistema.VerificaSePodeEmitirCertidaoValidandoEstadoValidoDoTituloSemValidarAnuidade();
                if (!profissionalSistema.EhValido)
                {
                    AdicionarMensagens(profissionalSistema.ObterMensagens());
                    EhValido = false;
                    return;
                }
            }

            var tituloProfissionalBusiness = new TituloProfissionalBusiness();
            tituloProfissionalBusiness.VerificaSeTituloDeEspecializacaoPodeSerUtilizadoNaSolicitacaoMontagemOuProcesso((EServicoPF)Entidade.Solicitacao.ServicoID, processoPessoaFisica.TitulosAtivos.Select(reg => reg.TituloProfissional).ToList(), profissionalSistema);
            if (!tituloProfissionalBusiness.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(tituloProfissionalBusiness.ObterMensagens());
                return;
            }

            switch ((EServicoPF)Entidade.Solicitacao.ServicoID)
            {
                case EServicoPF.Baixa_de_ART:
                case EServicoPF.Baixa_de_ART_com_Registro_de_Atestado:
                case EServicoPF.Cancelamento_de_ART:
                case EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago:
                case EServicoPF.Registro_de_ART_a_Posteriori:
                case EServicoPF.Registro_de_Atestado:
                    if (!processoPessoaFisica.Arts.Any())
                        AdicionarQuebraDeRegra("Informe ao menos uma ART!");
                    else
                    {
                        foreach (var art in processoPessoaFisica.Arts)
                        {
                            if (art.Art == null) continue;

                            art.Art.VerificaSePodeSerUtilizadaEmOutroProcessoOuSolicitacao(processoPessoaFisica.ProcessoID);
                            if (!art.Art.EhValido) AdicionarQuebrasDeRegra(art.Art.ObterMensagens());
                        }
                    }
                    break;
                case EServicoPF.Prorrogação_da_Validade_de_Registro_Provisório:
                case EServicoPF.Recadastramento:
                case EServicoPF.Inclusão_de_Novo_Título:
                case EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo:
                case EServicoPF.Anotação_de_Curso:
                case EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________:
                case EServicoPF.Registro:
                case EServicoPF.Regularização:
                case EServicoPF.Registro_Definitivo__________Diplomados_no_exterior:
                case EServicoPF.Alteração_de_Dados_Cadastrais:
                    if (processoPessoaFisica.TitulosAtivos != null)
                    {
                        foreach (var item in processoPessoaFisica.TitulosAtivos)
                        {
                            var tituloProcessoPessoaFisicaBusiness = new TituloProcessoPessoaFisicaBusiness
                            {
                                Entidade = new TituloProcessoPessoaFisica
                                {
                                    ProcessoID = Entidade.ProcessoID,
                                    TipoRegistroPessoaFisicaValorID = item.TipoRegistroPessoaFisicaValorID,
                                    DataColacaoConclusao = item.DataColacaoConclusao,
                                    TituloProfissionalID = item.TituloProfissionalID,
                                    InstituicaoCursoID = item.InstituicaoCursoID,
                                    Atribuicao = item.Atribuicao,
                                    DataFim = item.DataFim
                                }
                            };

                            //////////////////////////////////////////////////////////////////////////////////////////
                            // serviço registro não obriga ter 'atribuicao' preenchido, 
                            // mas para passar na validacao preenche temporariamente só para não cair na validação
                            if (!new[] { EServicoPF.Visto_Profissional_, EServicoPF.Regularização }.Contains((EServicoPF)Entidade.Solicitacao.ServicoID))
                                tituloProcessoPessoaFisicaBusiness.Entidade.Atribuicao = "NÃOVALIDAR";

                            //////////////////////////////////////////////////////////////////////////////////////////

                            if (tituloProcessoPessoaFisicaBusiness.Validar()) continue;

                            AdicionarMensagens(tituloProcessoPessoaFisicaBusiness.ObterMensagens());
                            EhValido = false;
                            return;
                        }

                        ValidaTitulosComInstancias(processoPessoaFisica);
                    }
                    break;

                case EServicoPF.Visto_Profissional_:
                    if (string.IsNullOrEmpty(processoPessoaFisica.RegistroNacionalProfissional))
                        AdicionarQuebraDeRegra("Informe o Registro Nacional do Profissional!");

                    if (processoPessoaFisica.UFRegistroID == null)
                        AdicionarQuebraDeRegra("Informe a UF do Registro!");

                    if (string.IsNullOrEmpty(processoPessoaFisica.NumeroRegistro))
                        AdicionarQuebraDeRegra("Informe o Número do Registro CREA origem do profissional!");

                    if (!processoPessoaFisica.TitulosAtivos.Any())
                        AdicionarQuebraDeRegra("Informe pelo menos um Título!");

                    foreach (var item in processoPessoaFisica.TitulosAtivos)
                    {
                        var tituloProcessoPessoaFisicaBusiness = new TituloProcessoPessoaFisicaBusiness
                        {
                            Entidade = new TituloProcessoPessoaFisica
                            {
                                ProcessoID = Entidade.ProcessoID,
                                TipoRegistroPessoaFisicaValorID = item.TipoRegistroPessoaFisicaValorID,
                                DataColacaoConclusao = item.DataColacaoConclusao,
                                TituloProfissionalID = item.TituloProfissionalID,
                                InstituicaoCursoID = item.InstituicaoCursoID,
                                Atribuicao = item.Atribuicao,
                                DataFim = item.DataFim
                            }
                        };

                        if (tituloProcessoPessoaFisicaBusiness.Validar()) continue;
                        AdicionarMensagens(tituloProcessoPessoaFisicaBusiness.ObterMensagens());
                        EhValido = false;
                        return;
                    }

                    ValidaTitulosComInstancias(processoPessoaFisica);
                    break;
                case EServicoPF.Revisão_de_Atribuição:
                    var pessoaFisica = Entidade.Solicitacao.Pessoa as PessoaFisica;
                    foreach (var titulo in processoPessoaFisica.TitulosAtivos)
                    {
                        var areaResponsavelProcesso = processoPessoaFisica.AreasResponsaveis.FirstOrDefault(ar => ar.TituloProfissionalID == titulo.TituloProfissionalID);
                        if (areaResponsavelProcesso == null) continue;

                        var tituloProfissional = _tituloProfissionalBusiness.Obter(areaResponsavelProcesso.TituloProfissionalID.Value);
                        var areaBusiness = new AreaBusiness();
                        areaBusiness.Obter(areaResponsavelProcesso.AreaID);
                        if (areaBusiness.Entidade.ModalidadesCursoValor.All(x => x.ValorID != tituloProfissional.ModalidadeCursoValorID))
                            AdicionarQuebraDeRegra($"Para a {EServicoPF.Revisão_de_Atribuição.Descricao()} o Título {titulo.TituloProfissional.ObterDescricaoTitulo(pessoaFisica?.TipoSexoID)} deve ser relatado pela(s) area(s) '{string.Join(",", areaBusiness.ObterAreaPorModalidade(tituloProfissional.ModalidadeCursoValorID).Select(x => x.Descricao))}!");

                        var camaras = new[]
                        {
                            EAreaInstancia.Câmara_Especializada_de_Agronomia,
                            EAreaInstancia.Câmara_Especializada_de_Engenharia_Civil_e_Agrimensura,
                            EAreaInstancia.Câmara_Especializada_de_Engenharia_Civil_Agrimensura_e_Segurança_do_Trabalho
                        };

                        if (!processoPessoaFisica.Solicitacao.RegistrosAtivos.Any(x => x.ComPermissaoGeorreferenciamento && x.TituloProfissionalID == titulo.TituloProfissionalID) || processoPessoaFisica.AreasResponsaveis.Any(ar => ar.TituloProfissionalID == titulo.TituloProfissionalID && camaras.Contains((EAreaInstancia)ar.AreaID))) continue;

                        var camarasMensagem = camaras.Where(c => c != EAreaInstancia.Câmara_Especializada_de_Engenharia_Civil_Agrimensura_e_Segurança_do_Trabalho);
                        AdicionarQuebraDeRegra($"Para a {EServicoPF.Revisão_de_Atribuição.Descricao()} do Título {titulo.TituloProfissional.ObterDescricaoTitulo(pessoaFisica?.TipoSexoID)}, é obrigatório informar ao menos uma das seguintes câmaras '{string.Join(",", camarasMensagem.Select(c => c.Descricao()))}'!");
                    }

                    if (!EhValido) return;

                    ValidaTitulosComInstancias(processoPessoaFisica);
                    break;
            }
        }
        private void ValidaTitulosComInstancias(ProcessoPessoaFisica ppf)
        {
            var msgAreaSemTitulo = string.Empty;
            foreach (var item in ppf.AreasResponsaveis.Where(x => x.TituloProfissionalID == null))
                msgAreaSemTitulo += item.Area.Descricao + "; ";

            if (!string.IsNullOrEmpty(msgAreaSemTitulo))
            {
                AdicionarQuebraDeRegra("Todas as instâncias citadas devem analisar pelo menos um título! Instâncias: " + msgAreaSemTitulo);
                return;
            }

            var msgTituloSemInstanciaParaAnalisar = string.Empty;
            foreach (var item in ppf.TitulosAtivos)
                if (ppf.AreasResponsaveis.All(x => x.TituloProfissionalID != item.TituloProfissionalID))
                    msgTituloSemInstanciaParaAnalisar += item.TituloProfissional.ObterDescricaoTitulo((ppf.Solicitacao?.Pessoa as PessoaFisica)?.TipoSexoID) + "; ";

            if (string.IsNullOrEmpty(msgTituloSemInstanciaParaAnalisar)) return;

            AdicionarMensagem("Todos os títulos cadastrados devem ter estar vinculados a pelo menos uma Instância! Títulos: " + msgTituloSemInstanciaParaAnalisar, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            EhValido = false;
        }
        private void EstadoValidoProcessoPessoaJuridica(IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            var processoPessoaJuridica = (ProcessoPessoaJuridica)Entidade;
            switch ((EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID)
            {
                case EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio:
                case EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                case EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico:
                case EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                case EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico:
                case EServicoPessoaJuridica.Regularização:
                    if ((EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID != EServicoPessoaJuridica.Regularização)
                    {
                        if (processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.All(x => x.SituacaoValorID != ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO))
                            AdicionarQuebraDeRegra("Informe ao menos um Responsável Técnico!");
                    }

                    if ((EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID == EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico)
                    {
                        var responsaveisSemTitulo = processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Where(x => x.SituacaoValorID == ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO && !x.TituloProfissionalID.HasValue);
                        foreach (var responsavel in responsaveisSemTitulo)
                            AdicionarQuebraDeRegra($"O título do Responsável Técnico {responsavel.ResponsavelTecnico.CpfCnpj.FormatarCPF()} - {responsavel.ResponsavelTecnico.Nome} deve ser informado!");
                    }
                    else
                    {
                        var responsaveis = processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridicaValidos.ToList();

                        if ((EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID == EServicoPessoaJuridica.Regularização && responsaveis.Any(x => x.ProfissionalParaExclusao))
                            responsaveis = responsaveis.Where(x => !x.ProfissionalParaExclusao).ToList();

                        responsaveis.ForEach(x =>
                        {
                            x.ResponsavelTecnico.VerificaSePossuiTituloAtivo(x.TituloProfissional);
                            if (x.ResponsavelTecnico.EhValido) return;

                            EhValido = false;
                            AdicionarMensagens(x.ResponsavelTecnico.ObterMensagens());
                        });
                    }
                    break;
            }

            var pessoaJuridica = Entidade.Solicitacao.Pessoa as PessoaJuridica;
            switch ((EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID)
            {
                case EServicoPessoaJuridica.Visto_para_Licitação:
                    if (!processoPessoaJuridica.DataValidadeVisto.HasValue)
                        AdicionarQuebraDeRegra("Informe a Data de Validade!");
                    else if (processoPessoaJuridica.DataValidadeVisto.Value.Date < Today)
                        AdicionarQuebraDeRegra("A Data de Validade não pode ser retroativa!");
                    break;
                case EServicoPessoaJuridica.Regularização:
                    if (Entidade.Solicitacao.Pessoa is EmpresaSistema empresaSistema && new[] { ETipoEmpresaSistema.VISTO_LICITAÇÃO, ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO }.Contains(empresaSistema.TipoEmpresaSistemaValorID))
                    {
                        if (!processoPessoaJuridica.DataValidadeVisto.HasValue)
                            AdicionarQuebraDeRegra("Informe a Data de Validade!");
                        else if (processoPessoaJuridica.DataValidadeVisto.Value.Date < Today)
                            AdicionarQuebraDeRegra("A Data de Validade não pode ser retroativa!");
                    }
                    break;
            }

            switch ((EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID)
            {
                case EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços:
                case EServicoPessoaJuridica.Visto_para_Licitação:
                case EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio:
                case EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                    foreach (var item in processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Where(rt => rt.SituacaoValorID == ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO && !rt.SolicitacaoExcepcionalidadeID.HasValue))
                    {
                        var empresaSistemaEspecialBusiness = new EmpresaSistemaEspecialBusiness();
                        if (empresaSistemaEspecialBusiness.DeveValidarPorSomaDePontos((EServicoPessoaJuridica)processoPessoaJuridica.Solicitacao.ServicoID, item.ResponsavelTecnico, pessoaJuridica))
                        {
                            empresaSistemaEspecialBusiness.ValidarPorSomaDePontos(faixaPontuacaoEmpresaEspecialApp, item.ResponsavelTecnico, processoPessoaJuridica.Solicitacao.SolicitacaoPessoaJuridica);
                            if (empresaSistemaEspecialBusiness.EhValido) continue;

                            EhValido = false;
                            AdicionarMensagens(empresaSistemaEspecialBusiness.ObterMensagens());
                            continue;
                        }

                        //var profissionalSistemaBusiness = new ProfissionalSistemaBusiness();
                        //item.RequerExcepcionalidade = profissionalSistemaBusiness.DeveRequererExcepcionalidade(item.ResponsavelTecnico, processoPessoaJuridica.Solicitacao.SolicitacaoPessoaJuridica, item.CargaHorariaTrabalhoDiaria ?? 0, item.SolicitacaoExcepcionalidadeID);
                        //if (!profissionalSistemaBusiness.EhValido)
                        //{
                        //    EhValido = false;
                        //    AdicionarMensagens(profissionalSistemaBusiness.ObterMensagens());
                        //    continue;
                        //}

                        //if (!item.RequerExcepcionalidade || item.SolicitacaoExcepcionalidadeID.HasValue) return;

                        //AdicionarMensagens(profissionalSistemaBusiness.ObterMensagens());
                    }

                    if (new[] { EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços.ToInt32(), 
                        EServicoPessoaJuridica.Visto_para_Licitação.ToInt32() }.Contains(Entidade.Solicitacao.ServicoID)) 
                    {
                        if (!processoPessoaJuridica.UFRegistroID.HasValue)
                            AdicionarQuebraDeRegra("Informe a UF do Registro de Origem!");

                        if (string.IsNullOrEmpty(processoPessoaJuridica.NumeroRegistro))
                            AdicionarQuebraDeRegra("Informe o Número do Registro de Origem!");
                    }

                    break;
                case EServicoPessoaJuridica.Alteração_Contratual:
                    var empresa = processoPessoaJuridica.Solicitacao.Pessoa as EmpresaSistema;
                    if (empresa?.TipoEmpresaSistemaValorID == ETipoEmpresaSistema.REGISTRO_ESPECIAL)
                    {
                        if (processoPessoaJuridica.AreasResponsaveis.All(ar => ar.AreaID != (int)EAreaInstancia.Câmara_Especializada_de_Engenharia_Elétrica_e_Mecânica))
                            AdicionarQuebraDeRegra($"Para uma empresa do tipo {empresa.TipoEmpresaSistemaValorID.Descricao()}, é obrigatório informar ao menos uma das seguintes câmaras '{string.Join(",", EAreaInstancia.Câmara_Especializada_de_Engenharia_Elétrica_e_Mecânica.Descricao())}'");
                    }                    
                    break;
                case EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO:
                    if (!processoPessoaJuridica.ArtsValidas.Any())
                        AdicionarQuebraDeRegra("É obrigatório informar ao menos uma ART!");
                    break;
            }
        }
        private void ValidarInstanciaAtiva(int areaID)
        {
            _areaBusiness.ValidarInstanciaAtiva(areaID);
            if (_areaBusiness.EhValido) return;

            EhValido = false;
            AdicionarMensagens(_areaBusiness.ObterMensagens());
        }
    }
}