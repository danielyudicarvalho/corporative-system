namespace Business.Logic.Cadastro.ProfissionalSistema
{
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Architecture;
    using Atendimento;
    using Autenticacao;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Cadastro.PF;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Repository.Logic.Modules.Administracao;
    using Repository.Logic.Modules.Atendimento;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.IAdministracao;
    using Repository.Logic.Modules.IAtendimento;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public partial class ProfissionalSistemaBusiness : BaseBusiness<ProfissionalSistema>
    {
        private DateTime DataInicioOperacao { get; }

        private IProcessoPessoaFisicaRepository _processoPessoaFisicaRepository;
        private IProcessoPessoaFisicaRepository processoPessoaFisicaRepository => _processoPessoaFisicaRepository ?? (_processoPessoaFisicaRepository = new ProcessoPessoaFisicaRepository());

        private IProfissionalSistemaRepository _repository;
        private IProfissionalSistemaRepository repository => _repository ?? (_repository = new ProfissionalSistemaRepository());

        private ITituloProfissionalRepository _tituloProfissionalRepository;
        private ITituloProfissionalRepository tituloProfissionalRepository => _tituloProfissionalRepository ?? (_tituloProfissionalRepository = new TituloProfissionalRepository());

        private IConfiguracaoModuloRepository _configuracaoModuloRepository;
        private IConfiguracaoModuloRepository configuracaoModuloRepository => _configuracaoModuloRepository ?? (_configuracaoModuloRepository = new ConfiguracaoModuloRepository());

        private SolicitacaoBusiness _solicitacaoBusiness;
        private SolicitacaoBusiness solicitacaoBusiness => _solicitacaoBusiness ?? (_solicitacaoBusiness = new SolicitacaoBusiness());

        private ProfissionalTituloBusiness _profissionalTituloBusiness;

        public ProfissionalSistemaBusiness()
        {
            DataInicioOperacao = Now;
        }
        public bool EhProfissionalSistema(int pessoaID)
        {
            return repository.Existe(x => x.PessoaID == pessoaID);
        }
        public bool EhProfissionalSistema(string cpf)
        {
            cpf = cpf.RemoveMascara();
            return repository.Existe(x => x.CpfCnpj == cpf);
        }
        public void ObterEValidar(int pessoaID)
        {
            Entidade = Obter(pessoaID);
            if (Entidade == null) return;

            if (Entidade.EstaInativoPeloMotivo(EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO))
            {
                AdicionarQuebraDeRegra($"Atenção! O {(Entidade.UFRegistroID != EUF.MS ? "visto" : "registro")} do profissional {Entidade.Nome} foi inativado devido a criação do Conselho Federal e Regional dos Técnicos Agrícolas e dos Técnicos Indústriais, por força da Lei 13.639/2018!");
                return;
            }

            EstadoValido();
        }
        public ProfissionalSistema Obter(int pessoaID)
        {
            return repository.Obter(x => x.PessoaID == pessoaID);
        }
        public ProfissionalSistema Obter(string cpf)
        {
            cpf = cpf.RemoveMascara();
            return repository.Obter(x => x.CpfCnpj == cpf);
        }
        public ProfissionalSistema ObterCoordenadorOuCoordenadorAdjuntoEmExercicio(int areaID)
        {
            return repository.ObterCoordenadorOuCoordenadorAdjuntoEmExercicio(areaID);
        }
        public IQueryable<ProfissionalSistema> ObterPorNomeCpf(string descricao)
        {
            return repository.ObterSomente(x => x.Nome.Contains(descricao) || x.CpfCnpj.Contains(descricao));
        }
        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }
        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }
        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }
        public void InserirVisto(ProcessoPessoaFisica processo)
        {
            if (processo.Solicitacao.ServicoID != (int)EServicoPF.Visto_Profissional_)
            {
                AdicionarQuebraDeRegra("Somente permitido por serviços de visto!");
                return;
            }

            if (repository.Existe(x => x.NumeroRegistro == processo.NumeroRegistro && x.UFRegistroID == (EUF)processo.UFRegistroID && x.PessoaID != processo.Solicitacao.PessoaID))
            {
                AdicionarQuebraDeRegra($"O número de registro {processo.NumeroRegistro} para a UF {processo.UFRegistroID} está cadastrado para outro profissional!");
                return;
            }

            Entidade = processo.Solicitacao.Pessoa as ProfissionalSistema;
            Entidade = Entidade ?? new ProfissionalSistema();

            if (Entidade.EstaInativoPeloMotivo(EMotivoSituacaoProfissionalSistema.INDEFERIMENTO)
                || Entidade.EstaInativoPeloMotivo(EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO)
                || Entidade.PessoaID == 0)
                Entidade.NumeroVisto = repository.ObterNovoNumeroVisto().ToString();

            Entidade.PessoaID = processo.Solicitacao.PessoaID;
            Entidade.UFRegistroID = (EUF)processo.UFRegistroID;
            Entidade.NumeroRegistro = processo.NumeroRegistro;
            Entidade.RegistroNacionalProfissional = processo.RegistroNacionalProfissional;
            Entidade.Titulos.Where(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO).ToList().ForEach(pt => pt.AtribuirSituacao(ESituacaoProfissionalTitulo.INATIVO, UsuarioLogado.UsuarioID));
            processo.AreasResponsaveisAtivas.Where(a => a.SituacaoValorID == ESituacaoAreaResponsavelProcessoAtendimento.DEFERIDO).ToList().ForEach(areaResponsavel =>
            {
                processo.TitulosAtivos.Where(x => x.TituloProfissionalID == areaResponsavel.TituloProfissionalID).Select(t => new ProfissionalTitulo
                {
                    TituloProfissionalID = (int)t.TituloProfissionalID,
                    DataColacaoConclusaoCurso = (DateTime)t.DataColacaoConclusao,
                    DataFim = t.DataFim,
                    InstituicaoCursoID = t.InstituicaoCursoID,
                    Atribuicao = t.Atribuicao,
                    Restricao = t.Restricao,
                    SituacaoValorID = ESituacaoProfissionalTitulo.ATIVO,
                    ProcessoID = processo.ProcessoID,
                    ExercicioCadastro = DataInicioOperacao.Year,
                    UsuarioCadastroID = UsuarioLogado.UsuarioID,
                    DataCadastro = DataInicioOperacao
                }).ToList().ForEach(pt => Entidade.Titulos.Add(pt));
            });
            Entidade.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.ATIVO;
            Entidade.MotivoSituacaoValorID = null;
            Entidade.DataRegistro = null;

            ValidarCadastro();
            if (!EhValido) return;

            using (var transacao = new TransactionScope())
            {
                if (processo.Solicitacao.Pessoa is ProfissionalSistema)
                {
                    Entidade.AdicionarMovimento(EAcaoProfissionalSistema.Novo, UsuarioLogado.UsuarioID);
                    Entidade.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
                    EhValido = repository.Atualizar(Entidade);
                }
                else
                {
                    Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
                    Entidade.DataCadastro = DataInicioOperacao;
                    EhValido = repository.InserirProfissional(Entidade);
                    var profissional = repository.Obter(x => x.PessoaID == Entidade.PessoaID);
                    if (profissional == null)
                        EhValido = false;
                    else
                    {
                        profissional.Titulos = Entidade.Titulos;
                        profissional.AdicionarMovimento(EAcaoProfissionalSistema.Novo, UsuarioLogado.UsuarioID);
                        Entidade = profissional;
                        EhValido = repository.Atualizar(Entidade);
                    }
                }

                if (EhValido)
                {
                    var usuarioBusiness = new UsuarioBusiness { UsuarioLogado = UsuarioLogado };
                    usuarioBusiness.InserirUsuarioAutomatico(Entidade.CpfCnpj);
                    EhValido = usuarioBusiness.EhValido;
                    if (!EhValido)
                    {
                        AdicionarMensagens(usuarioBusiness.ObterMensagens());
                        transacao.Dispose();
                        return;
                    }

                    Entidade.UsuarioLogado = UsuarioLogado;
                    ConfigurarGrupoAcessoPerfilProfissional(Entidade);
                    EhValido = repository.Atualizar(Entidade);
                }

                if (EhValido)
                {
                    AdicionarMensagem("Profissional cadastrado com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                {
                    AdicionarMensagem("Não foi possivel Registrar o Profissional!", ETipoMensagem.ERRO);
                    EhValido = false;
                    transacao.Dispose();
                }
            }
        }
        protected override bool EstadoValido()
        {
            ValidarCadastro();

            var registroBusiness = new RegistroPessoaFisicaBusiness { Entidade = Entidade };
            registroBusiness.ValidarPessoa();
            AdicionarMensagens(registroBusiness.ObterMensagens());
            EhValido = EhValido ? registroBusiness.EhValido : EhValido;
            return EhValido;
        }
        public void RegularizacaoTitulos(ProcessoPessoaFisica processo)
        {
            if (processo == null)
            {
                AdicionarQuebraDeRegra("Informe o processo!");
                return;
            }

            var profissional = Obter(processo.Solicitacao.Pessoa.CpfCnpj);
            if (profissional == null)
            {
                AdicionarQuebraDeRegra("Profissional do Sistema não encontrado!");
                return;
            }

            _profissionalTituloBusiness = new ProfissionalTituloBusiness();
            foreach (var item in processo.TitulosAtivos)
            {
                var t = profissional.Titulos.LastOrDefault(x => x.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO && x.TituloProfissionalID == item.TituloProfissionalID);

                ProfissionalTitulo novoTitulo = null;

                if (processo.AreasResponsaveis.Any(x => x.TituloProfissionalID == item.TituloProfissionalID && x.SituacaoValorID == ESituacaoAreaResponsavelProcessoAtendimento.DEFERIDO))
                {

                    novoTitulo = new ProfissionalTitulo
                    {
                        SituacaoValorID = ESituacaoProfissionalTitulo.ATIVO,
                        PessoaID = profissional.PessoaID,
                        TituloProfissionalID = item.TituloProfissionalID ?? 0,
                        DataColacaoConclusaoCurso = (DateTime)item.DataColacaoConclusao,
                        Atribuicao = item.Atribuicao,
                        Restricao = item.Restricao,
                        DataFim = item.DataFim,
                        InstituicaoCursoID = item.InstituicaoCursoID,
                        ProcessoID = processo.ProcessoID,
                        UsuarioCadastroID = UsuarioLogado.UsuarioID,
                        ExercicioCadastro = t?.ExercicioCadastro ?? DataInicioOperacao.Year,
                        DataCadastro = DataInicioOperacao,
                        PossuiGeorreferenciamento = t?.PossuiGeorreferenciamento ?? false

                    };

                    // valida titulo
                    _profissionalTituloBusiness.Entidade = novoTitulo;
                    _profissionalTituloBusiness.Validar();
                    if (!_profissionalTituloBusiness.EhValido)
                    {
                        AdicionarMensagens(_profissionalTituloBusiness.ObterMensagens());
                        EhValido = false;
                        return;
                    }
                }

                if (t != null)
                {
                    t.SituacaoValorID = ESituacaoProfissionalTitulo.CANCELADO;
                    t.DataAtualizacao = DataInicioOperacao;
                    t.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                    if (novoTitulo != null)
                        t.TitulosFilhos.Add(novoTitulo);
                }
                else if (novoTitulo != null)
                    profissional.Titulos.Add(novoTitulo);
            }

            profissional.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
            EhValido = repository.Atualizar(profissional);
            if (EhValido)
                AdicionarMensagem("Titulos atualizados com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Erro ao atualizar os títulos!", ETipoMensagem.ERRO);
        }
        public void Inativar(EMotivoSituacaoProfissionalSistema motivo, int processoID)
        {
            if (Entidade == null || Entidade.PessoaID == 0)
            {
                AdicionarQuebraDeRegra("Informe o Profissional!");
                return;
            }

            var profissionalSistema = Obter(Entidade.PessoaID);
            if (profissionalSistema == null)
            {
                AdicionarQuebraDeRegra("Profissional não encontrado!");
                return;
            }

            if (profissionalSistema.SituacaoProfissionalValorID != ESituacaoProfissionalSistema.ATIVO)
            {
                AdicionarMensagem($"O profissional não pode ser inativado pois a sua situação está como <strong>{profissionalSistema.SituacaoProfissionalValorID.Descricao()}</strong>!", ETipoMensagem.INFORMATIVO);
                return;
            }


            profissionalSistema.InterromperRegistro(motivo, processoID, UsuarioLogado.UsuarioID);

            if (!profissionalSistema.EhValido)
            {
                AdicionarQuebrasDeRegra(profissionalSistema.ObterMensagens());
                return;
            }

            if (repository.Atualizar(profissionalSistema))
                AdicionarMensagem(profissionalSistema.EhProvisorio ? "O profissional possui somente títulos provisórios, logo não pode ser inativado. Todos os títulos do profissional foram vencidos!" : "Profissional inativado com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possivel inativar o Profissional!", ETipoMensagem.ERRO);
        }
        public void AtivarPelaManutencao(int pessoaID)
        {
            Ativar(pessoaID, true);
        }
        public void Ativar(int pessoaID)
        {
            Ativar(pessoaID, false);
        }
        public IEnumerable<Select2> Select2QueryProfissionalSistemaEmpresaEspecial(Select2Query param)
        {
            var retorno = Enumerable.Empty<Select2>();
            param.q = param.q.RemoveMascara();

            if (!string.IsNullOrWhiteSpace(param?.q))
                retorno = repository.ObterSomente(ps => ps.Titulos.Where(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO && (t.DataFim == null || t.DataFim >= Today))
                    .Any(t => t.TituloProfissional.ModalidadeCurso.AreasModalidadesCurso.Any(x => x.AreaID == (int)EAreaInstancia.Câmara_Especializada_de_Engenharia_Elétrica_e_Mecânica)) && (ps.CpfCnpj.StartsWith(param.q) || ps.Nome.ToLower().Contains(param.q.ToLower()) || ps.NumeroRegistro.Contains(param.q) || ps.NumeroVisto.Contains(param.q)))
                    .ToList().Select(x => new Select2 { id = x.PessoaID, text = $"{x.CpfCnpj.FormatarCPF()} - {x.Nome}" });

            return retorno;
        }
        public decimal CalcularRemuneracao(int tituloProfissional, EFormaContratacao formaContratacao, int qtdHorasDiarias)
        {
            decimal remuneracao = 0;
            var salarioMinimo = new SalarioMinimoBusiness().ObterSalarioMinimo();

            if (salarioMinimo == 0)
            {
                AdicionarQuebraDeRegra("Erro ao obter o salário mínimo!");
                return remuneracao;
            }

            var titulo = new TituloProfissionalBusiness().Obter(tituloProfissional);

            if (titulo?.GrupoCursoValorID != EGrupoCurso.ESPECIAIS && titulo?.NivelFormacaoID == ENivelFormacao.GRADUAÇÃO && new[]
            {
                EFormaContratacao.CLT,
                EFormaContratacao.CONTRATO_DE_PRESTAÇÃO_DE_SERVIÇO
            }.Contains(formaContratacao))
                remuneracao = qtdHorasDiarias == 2 ? salarioMinimo * 2 : qtdHorasDiarias == 8 ? salarioMinimo * 9 : salarioMinimo * 6;

            return remuneracao;
        }
        public void RegularizacaoDeTituloCadastradoEmOutroCrea(ProcessoPessoaFisica processo, int usuarioID)
        {
            Entidade = Obter(processo.Solicitacao.PessoaID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter o profissional!");
                return;
            }

            foreach (var tituloProcessoPessoaFisica in processo.TitulosAtivos)
            {
                if (!processo.AreasResponsaveis.Any(x => x.TituloProfissionalID == tituloProcessoPessoaFisica.TituloProfissionalID && x.SituacaoValorID == ESituacaoAreaResponsavelProcessoAtendimento.DEFERIDO)) continue;

                var profissionalTitulo = new ProfissionalTitulo(tituloProcessoPessoaFisica, usuarioID);
                Entidade.AdicionarTitulo(profissionalTitulo);
                if (Entidade.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(Entidade.ObterMensagens());
                return;

            }

            EhValido = repository.Atualizar(Entidade);
            if (EhValido)
                AdicionarMensagem($"{EServicoPF.Regularização_de_Título__________Cadastrado_em_outro_Crea.Descricao()} realizada com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem($"Não foi possível realizar a {EServicoPF.Regularização_de_Título__________Cadastrado_em_outro_Crea.Descricao()}!", ETipoMensagem.ERRO);
        }
        private void Ativar(int pessoaID, bool pelaManutencao)
        {
            var profissional = Obter(pessoaID);
            if (profissional == null)
            {
                AdicionarQuebraDeRegra("Erro ao obter o Profissional do Sistema!");
                return;
            }

            if (profissional.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO) return;

            if (pelaManutencao && profissional.EstaInativoPeloMotivo(EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO))
            {
                AdicionarQuebraDeRegra($"Não é permitido ativar o profissional pela manutenção, pois o motivo da inativação é {profissional.MotivoSituacaoValorID.Descricao()}!");
                return;
            }

            profissional.AtivarProfissional(UsuarioLogado.UsuarioID);
            EhValido = repository.Atualizar(profissional);

            if (EhValido)
                AdicionarMensagem($"O profissional {profissional.Nome} foi ativado com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem($"Não foi possível ativar o profissional {profissional.Nome}!", ETipoMensagem.ERRO);
        }
        private void ConfigurarGrupoAcessoPerfilProfissional(ProfissionalSistema profissional)
        {
            profissional.Usuarios.First().CancelarUsuarioGrupoAcesso(EGrupoAcesso.EXTERNO, EPerfil.LEIGO, UsuarioLogado.UsuarioID);
            profissional.Usuarios.First().CancelarUsuarioGrupoAcesso(EGrupoAcesso.EXTERNO, EPerfil.TÉCNICO, UsuarioLogado.UsuarioID);

            var grupoAcessoPerfilBusiness = new GrupoAcessoPerfilBusiness();
            var grupoAcessoPerfil = grupoAcessoPerfilBusiness.ObterGrupoAcessoPerfilDoProfissionalDoSistema();
            if (grupoAcessoPerfil == null)
            {
                AdicionarQuebraDeRegra("Grupo acesso perfil não encontrado para o usuário!");
                return;
            }

            if (profissional.Usuarios.First().UsuarioGrupoAcessoPerfils.Any(x => x.GrupoAcessoPerfilID == grupoAcessoPerfil.GrupoAcessoPerfilID))
                profissional.Usuarios.First().AtivarUsuarioGrupoAcesso(EGrupoAcesso.EXTERNO, EPerfil.PROFISSIONAL_DO_SISTEMA, UsuarioLogado.UsuarioID);
            else
                profissional.Usuarios.First().AdicionarUsuarioGrupoAcessoPerfil(grupoAcessoPerfil.GrupoAcessoPerfilID, UsuarioLogado.UsuarioID);
        }
        private void ValidarCadastro(bool validaParaEmissaoAR = false)
        {
            if (Entidade.PessoaID == 0)
                AdicionarQuebraDeRegra("Informe o Profissional para o Registro!");

            if (Entidade.UFRegistroID == 0)
                AdicionarQuebraDeRegra("Informe a UF do Número do Registro!");

            if (Entidade.UFRegistroID != EUF.MS && string.IsNullOrWhiteSpace(Entidade.NumeroRegistro))
                AdicionarQuebraDeRegra("Informe o Número do Registro!");

            if (!Entidade.TitulosValidos.Any())
                AdicionarQuebraDeRegra("Informe ao menos um Título para o Profissional!");
            else
            {
                if (validaParaEmissaoAR) return;

                _profissionalTituloBusiness = new ProfissionalTituloBusiness();
                foreach (var titulo in Entidade.TitulosValidos)
                {
                    _profissionalTituloBusiness.Entidade = titulo;
                    _profissionalTituloBusiness.Validar();
                    if (_profissionalTituloBusiness.EhValido) continue;

                    AdicionarMensagens(_profissionalTituloBusiness.ObterMensagens());
                    EhValido = false;
                }
            }

        }
        private void ObterAtribuicao_Restricao(Processo processo, ProfissionalSistema profissional, ProfissionalTitulo titulo, int areaID)
        {
            if (areaID == (int)EAreaInstancia.Plenário)
            {
                var hRelato = processo.AreasResponsaveisAtivas.First(ar => ar.AreaID == areaID && ar.TituloProfissionalID == titulo.TituloProfissionalID).Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado && h.RelatoID.HasValue);
                var atribuicao = hRelato.Relato.RelatoPessoaFisica.Atribuicao?.RemoveTagHtml();
                if (string.IsNullOrEmpty(atribuicao))
                {
                    AdicionarQuebraDeRegra("Informe a atribuição!");
                    return;
                }

                titulo.Atribuicao = atribuicao;
                titulo.Restricao = hRelato.Relato.RelatoPessoaFisica.Restricao?.RemoveTagHtml();
            }
            else
            {
                var hRelato = processo.AreasResponsaveisAtivas.FirstOrDefault(ar => ar.TituloProfissionalID == titulo.TituloProfissionalID
                    && ar.Area.ModalidadesCursoValor.Any(mcv => mcv.ValorID == titulo.TituloProfissional.ModalidadeCursoValorID))
                    ?.Historico.LastOrDefault(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado && h.RelatoID.HasValue);

                // só a area responsavel pode atribuir restricao e atribuicao
                // a outra area (sem a modalidade) que foi indicada para relatar só vai ficar no historico
                if (hRelato != null)
                {
                    var atribuicao = hRelato.Relato.RelatoPessoaFisica.Atribuicao?.RemoveTagHtml();
                    if (string.IsNullOrWhiteSpace(atribuicao))
                        AdicionarQuebraDeRegra("Informe a atribuição!");
                    else
                        titulo.Atribuicao = atribuicao;

                    titulo.Restricao = hRelato.Relato.RelatoPessoaFisica.Restricao?.RemoveTagHtml();
                }
                else
                {
                    titulo.Profissional = profissional;
                    AdicionarQuebraDeRegra($"Não foi possível obter a atribuição da câmara responsável pelo título de '{titulo.DescricaoTitulo}'!");
                }
            }
        }
        private void GeraAnuidadeRegistro(Processo processo, ProfissionalSistema profissional, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp)
        {
            //Atribui o processo para pegar data de colação para gerar anuidade
            foreach (var item in profissional.TitulosValidos.Where(t => t.ProcessoID == processo.ProcessoID && t.Processo == null))
                item.Processo = processo;

            geraAnuidadeProfissionalApp.GerarAnuidadeRegistro(profissional.PessoaID, Today.Year, (EMes)Today.Month, UsuarioLogado);
            EhValido = geraAnuidadeProfissionalApp.Entidade.EhValido;
            AdicionarMensagens(geraAnuidadeProfissionalApp.Entidade.ObterMensagens());

            // Remove o processo para poder atualizar o profissional
            foreach (var titulo in profissional.TitulosValidos.Where(x => x.ProcessoID == processo.ProcessoID && x.Processo != null))
                titulo.Processo = null;

            if (EhValido && geraAnuidadeProfissionalApp.Entidade.Saldo > 0)
            {
                EhValido = solicitacaoBusiness.InserirTitulo(processo.Solicitacao, geraAnuidadeProfissionalApp.Entidade.TituloID);

                if (!EhValido)
                    LimparMensagem(ETipoMensagem.SUCESSO);
            }
            else if (EhValido)
            {
                profissional.AtivarProfissional(UsuarioLogado.UsuarioID);
                if (profissional.EhValido)
                    EhValido = repository.Atualizar(profissional);
                else
                    AdicionarQuebrasDeRegra(profissional.ObterMensagens());
            }
        }

    }
}