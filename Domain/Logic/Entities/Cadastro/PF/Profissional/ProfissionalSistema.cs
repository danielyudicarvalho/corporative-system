namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using Anuidade;
    using Anuidade.BaixaAnuidadeOutroCrea;
    using Anuidade.Cobranca;
    using Arquivo;
    using Art;
    using Atendimento;
    using Atendimento.Certidao.PF;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Anuidade;
    using ConstantTypes.Art;
    using ConstantTypes.Atendimento;
    using ConstantTypes.Autenticacao;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Cadastro.PF;
    using ConstantTypes.Financeiro;
    using Eleicao;
    using Galera;
    using PJ;
    using PJ.Empresa;
    using Processo.AutoInfracao.Julgamento;
    using Receituario;
    using RenovacaoTerco;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class ProfissionalSistema : PessoaFisica
    {
        public const int PontuacaoMaximaProfissional = 50;
        public const int NumeroRegistroMaximoMigradoDoSistemaLegado = 59999;
        public const int IdadeMasculinaParaConcederDesconto90PorCento = 65;
        public const int IdadeFemininaParaConcederDesconto90PorCento = 60;
        public ProfissionalSistema() { }
        public ProfissionalSistema(int pessoaID, EUF ufRegistro, List<ProfissionalTitulo> titulos)
        {
            PessoaID = pessoaID;
            UFRegistroID = ufRegistro;
            Titulos = titulos;

            if (UFRegistroID != EUF.MS) return;
            SituacaoProfissionalValorID = ESituacaoProfissionalSistema.PENDENTE;
            MotivoSituacaoValorID = EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE;
        }

        public string NumeroRegistro { get; set; }
        public string NumeroVisto { get; set; }
        public int Pontuacao { get; set; }
        public string RegistroNacionalProfissional { get; set; }
        public EUF UFRegistroID { get; set; }
        public DateTime? DataInicioDesconto { get; set; }
        public ETipoDataDeDescontoProfissional? TipoDataDeDescontoValorID { get; set; }
        public ESituacaoProfissionalSistema SituacaoProfissionalValorID { get; set; }
        public EMotivoSituacaoProfissionalSistema? MotivoSituacaoValorID { get; set; }
        public DateTime? DataSolicitacaoRegistro { get; set; }
        public bool TeveDescontoPrimeiroRegistro { get; set; }
        public DateTime? DataRegistro { get; set; }
        public DateTime? DataTransmissao { get; set; }
        public string StatusTransmissao { get; set; }
        public DateTime? DataAtualizacaoProfissional { get; set; }
        public int? UsuarioAtualizacaoProfissionalID { get; set; }

        //Não mapeado utilizado na consulta
        public int? TituloProfissionalID { get; set; }
        public Anexo Anexo { get; set; }
        public ETipoProfissional? TipoProfissional { get; set; }
        public bool HabilitadoEmissaoReceitaPorMandadoSeguranca { get; set; }

        public virtual Usuario UsuarioAtualizacaoProfissional { get; set; }

        public virtual ICollection<QuadroTecnico> Empresas { get; set; } = new List<QuadroTecnico>();
        public virtual ICollection<ProfissionalTitulo> Titulos { get; set; } = new List<ProfissionalTitulo>();
        public virtual ICollection<ReceitaAgronomica> Receitas { get; set; } = new List<ReceitaAgronomica>();
        public virtual ICollection<CertidaoPessoaFisica> Certidoes { get; set; } = new List<CertidaoPessoaFisica>();
        public virtual ICollection<ProfissionalSistemaMovimento> Movimentos { get; set; } = new List<ProfissionalSistemaMovimento>();
        public virtual ICollection<ProfissionalTituloRenovacaoTerco> Renovacoes { get; set; } = new List<ProfissionalTituloRenovacaoTerco>();
        public virtual ICollection<AnuidadeProfissional> AnuidadesProfissional { get; set; } = new List<AnuidadeProfissional>();
        public virtual ICollection<SolicitacaoBaixaAnuidade> SolicitacoesBaixaAnuidade { get; set; } = new List<SolicitacaoBaixaAnuidade>();
        public virtual ICollection<ProcessoAIJulgamentoRelator> JulgamentosRelatores { get; set; } = new List<ProcessoAIJulgamentoRelator>();
        public virtual ICollection<ProcessoAIJulgamentoInstrucaoTecnica> JulgamentosInstrucoesTecnicas { get; set; } = new List<ProcessoAIJulgamentoInstrucaoTecnica>();
        public virtual ICollection<ProcessoAIJulgamento> Julgamentos { get; set; } = new List<ProcessoAIJulgamento>();
        public virtual ICollection<AnuidadeCobranca> AnuidadeCobrancas { get; set; } = new List<AnuidadeCobranca>();
        public virtual ICollection<ProfissionalSistemaSituacaoConfea> SituacoesConfea { get; set; } = new List<ProfissionalSistemaSituacaoConfea>();
        public virtual ICollection<ProfissionalSistemaSituacaoConfeaLogTransmissao> LogTransmissaoSituacoesConfea { get; set; } = new List<ProfissionalSistemaSituacaoConfeaLogTransmissao>();
        public virtual ICollection<Curriculo.Curriculo> Curriculos { get; set; } = new List<Curriculo.Curriculo>();
        public virtual ICollection<OpcaoLocalVotacao> OpcoesLocalVotacao { get; set; } = new List<OpcaoLocalVotacao>();
        public virtual ICollection<ProfissionalSistemaAnotacaoCurso> Cursos { get; set; } = new List<ProfissionalSistemaAnotacaoCurso>();
        public virtual ICollection<OpcaoProfissionalRenovacaoTerco> OpcoesRenovacaoTerco { get; set; } = new List<OpcaoProfissionalRenovacaoTerco>();
        public virtual ICollection<CadernoVotacao> CadernosVotacao { get; set; } = new List<CadernoVotacao>();
        public virtual ICollection<Art> Arts { get; set; } = new List<Art>();
        public virtual ICollection<ProfissionalSistemaMovimentoRA> MovimentosReceitasAgronomicas { get; set; } = new List<ProfissionalSistemaMovimentoRA>();
        public virtual ICollection<ProfissionalSistemaConselheiro> Conselheiros { get; set; } = new List<ProfissionalSistemaConselheiro>();

        public virtual ICollection<ProfissionalSistemaAnalistaTecnico> AutorizacoesAnalistaTecnicos { get; set; } = new List<ProfissionalSistemaAnalistaTecnico>();

        public IEnumerable<ProfissionalSistemaConselheiro> ConselheirosComSituacao(ESituacaoProfissionalSistemaConselheiro situacao) => Conselheiros.Where(x => x.SituacaoValorID == situacao);
        public IEnumerable<Art> ArtsComSituacao(ESituacaoART situacao) => Arts.Where(x => x.SituacaoValorID == situacao);
        public IEnumerable<OpcaoProfissionalRenovacaoTerco> OpcoesRenovacaoTercoComSituacao(ESituacaoOpcaoRenovacaoTerco situacao) => OpcoesRenovacaoTerco.Where(x => x.SituacaoValorID == situacao);
        public IEnumerable<ProfissionalSistemaAnotacaoCurso> CursosAtivos => Cursos.Where(c => c.SituacaoValorID == ESituacaoProfissionalSistemaAnotacaoCurso.ATIVO);
        public IEnumerable<ProfissionalSistemaAnotacaoCurso> CursosCancelados => Cursos.Where(c => c.SituacaoValorID == ESituacaoProfissionalSistemaAnotacaoCurso.CANCELADO);
        public IEnumerable<QuadroTecnico> EmpresasValidas => Empresas.Where(e => e.SituacaoValorID == ESituacao.ATIVO && !e.DataFinal.HasValue);
        public IEnumerable<ProfissionalTitulo> TitulosAtivos => Titulos.Where(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO);
        public IQueryable<ProfissionalTitulo> TitulosValidos => TitulosAtivos.Where(t => t.DataFim == null || t.DataFim >= Today).AsQueryable();
        public IQueryable<ProfissionalTitulo> TitulosValidosParaRenovacaoDoTerco(int exercicio) => TitulosValidos.Where(t => (!t.DataFim.HasValue || t.DataFim <= new DateTime(exercicio, 12, 31)) && t.TituloProfissional.NivelFormacaoID != ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO).AsQueryable();        
        public ETipoFormacaoCriterio TipoFormacaoCriterio => EhProvisorio ? 
            TitulosAtivos.Any(x => x.TituloProfissional.NivelFormacaoID != ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO) ? ETipoFormacaoCriterio.GRADUAÇÃO : TitulosAtivos.Any(x => x.TituloProfissional.NivelFormacaoID == ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO) ? ETipoFormacaoCriterio.TÉCNICO_DE_NÍVEL_MÉDIO :  Titulos.Any(x => x.SituacaoValorID == ESituacaoProfissionalTitulo.FINALIZADO) ? ETipoFormacaoCriterio.TÉCNICO_DE_NÍVEL_MÉDIO : 0
            : TitulosValidos.Any(x => x.TituloProfissional.NivelFormacaoID != ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO) ? ETipoFormacaoCriterio.GRADUAÇÃO : TitulosValidos.Any(x => x.TituloProfissional.NivelFormacaoID == ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO) ? ETipoFormacaoCriterio.TÉCNICO_DE_NÍVEL_MÉDIO : Titulos.Any(x=>x.SituacaoValorID == ESituacaoProfissionalTitulo.FINALIZADO) ? ETipoFormacaoCriterio.TÉCNICO_DE_NÍVEL_MÉDIO : 0;
        public bool EstaEmAlgumQuadroTecnicoValidoDeEmpresaEspecial => EmpresasValidas.Any() && EmpresasValidas.Any(e => e.EmpresaSistema.EhEmpresaEspecial);
        public bool EhVisto => UFRegistroID != EUF.MS;
        public bool EhProvisorio => TitulosAtivos.Any() && TitulosAtivos.All(x => x.DataFim != null);
        public string NumeroRegistroSistemaLegado => $"{UFRegistroID.Descricao()}{NumeroRegistro}";
        public bool EmiteRA => TitulosValidos.Any(t => t.TituloProfissional.PodeEmitirRA);
        public DateTime DataColacaoMaisAntiga => TitulosValidos.Any() ? TitulosValidos.OrderBy(x => x.DataColacaoConclusaoCurso).Select(x => x.DataColacaoConclusaoCurso).First() : Today;
        public int PontuacaoExcetoDaEmpresa(EmpresaSistema empresaSistema) => Pontuacao - empresaSistema?.ObterPontuacao() ?? 0;

        public string ObterNomeComTitulo()
        {
            return $"{ObterAbreviacaoTitulo()} {Nome.FormataNomePrimeirasLetrasUpperCase()}";
        }

        internal string ObterAbreviacaoTitulo()
        {
            return string.Join("/", TitulosAtivos.Select(x => x.AbeviacaoTitulo));
        }

        public bool PodeAtivarPelaManutencao()
        {
            return SituacaoProfissionalValorID == ESituacaoProfissionalSistema.INATIVO && MotivoSituacaoValorID != EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO && (UFRegistroID != EUF.MS || !Solicitacoes.Any(x => x.ServicoID == (int)EServicoPF.Registro && x.SituacaoValorID != ESituacaoSolicitacao.CANCELADO));
        }

        public bool PodeGerarUsuario()
        {
            return !Usuarios.Any() && !string.IsNullOrEmpty(Email);
        }

        public bool TemDescontoPorIdadeOuTempoDeContribuicaoOuDoencaGrave(int exercicio)
        {
            return DataInicioDesconto.HasValue && exercicio >= DataInicioDesconto.Value.Date.Year;
        }

        public List<Valor> ObterModalidades()
        {
            return TitulosValidos.Where(t => t.TituloProfissional.NivelFormacaoID != ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO).Select(a => a.TituloProfissional.ModalidadeCurso).Distinct().ToList();
        }

        public bool TemDescontoPorSerSocioDeEmpresaEireliComAnuidadeQuite(int exercicioGeracaoAnuidade, DateTime dataInicioOperacao, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            if (!exercicioLimiteDescontoEmpresarioIndividual.HasValue
                || exercicioGeracaoAnuidade < exercicioLimiteDescontoEmpresarioIndividual
                || !EmpresasValidas.Any()
                || EmpresasValidas.All(e => !EhSocioDeUmaEmpresaEireli(e.EmpresaSistema) || e.EmpresaSistema != null && !e.EmpresaSistema.TipoEmpresaPermiteGerarAnuidade())) return false;

            var empresasEireli = EmpresasValidas.Where(e => EhSocioDeUmaEmpresaEireli(e.EmpresaSistema) && e.EmpresaSistema.TipoEmpresaPermiteGerarAnuidade()).ToList();
            empresasEireli.ForEach(e => e.EmpresaSistema.EstaEmDiaComAnuidade(dataInicioOperacao));

            return empresasEireli.All(e => e.EmpresaSistema.EhValido);
        }

        public bool EhRegistroSistemaLegado()
        {
            return !EhVisto && NumeroRegistro.StrToInt32() <= NumeroRegistroMaximoMigradoDoSistemaLegado;
        }

        public bool PodeObterAnuidadeDoConfea => RegistroNacionalProfissional != null
                                                 && TitulosAtivos.Any(t => !t.DataFim.HasValue || t.DataFim >= Today)
                                                 && (!new[] { Now.Year, Now.Year - 1, Now.Year - 2 }.All(a => AnuidadesProfissionalValidas.Any(ap => a == ap.Ano))
                                                     || AnuidadesProfissionalValidas.Where(ap => new[] { Now.Year, Now.Year - 1, Now.Year - 2 }.Contains(ap.Ano)).All(ap => ap.PodeObterAnuidadeDoConfea()));

        public bool ProfissionalPertenceOuJaPertenceuAoQuadroTecnicoDaEmpresa(int empresaID)
        {
            if (Empresas.All(x => x.EmpresaPessoaID != empresaID))
                AdicionarQuebraDeRegra("Profissional não faz parte do quadro técnico da empresa selecionada!");

            return EhValido;
        }

        public string NumeroRegistroFormatado()
        {
            return $"{UFRegistroID.Descricao()}{NumeroRegistro}";
        }

        public string ProfissionalDescricao()
        {
            return $"{CpfCnpj.FormatarCPF()} - {Nome}";
        }

        public override string ToString()
        {
            return ProfissionalDescricao();
        }

        internal DateTime? DataColacaoMaisAntigaComSolicitacao()
        {
            var titulos = TitulosAtivos.Where(x => x.Processo != null && new[]
            {
                EServicoAnuidadePessoaFisica.Registro,
                EServicoAnuidadePessoaFisica.Registro_Definitivo__________Diplomados_no_exterior
            }.Contains((EServicoAnuidadePessoaFisica)x.Processo.Solicitacao.ServicoID)).ToList();

            if (titulos.Count > 1)
            {
                if (titulos.Any(t => t.TituloProfissional.NivelFormacaoID == ENivelFormacao.GRADUAÇÃO))
                    titulos = titulos.Where(t => t.TituloProfissional.NivelFormacaoID == ENivelFormacao.GRADUAÇÃO).ToList();
                else if (titulos.Any(t => t.TituloProfissional.NivelFormacaoID == ENivelFormacao.TECNÓLOGO))
                    titulos = titulos.Where(t => t.TituloProfissional.NivelFormacaoID == ENivelFormacao.TECNÓLOGO).ToList();
                else if (titulos.Any(t => t.TituloProfissional.NivelFormacaoID == ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO))
                    titulos = titulos.Where(t => t.TituloProfissional.NivelFormacaoID == ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO).ToList();
            }

            var dataColacao = titulos.Select(t => t.DataColacaoConclusaoCurso).DefaultIfEmpty().Min();
            return dataColacao == MinValue ? (DateTime?)null : dataColacao;
        }

        public bool PossuiRNP()
        {
            return !string.IsNullOrEmpty(RegistroNacionalProfissional);
        }

        internal void ProfissionalValidoParaApresentarDefesa()
        {
            if (SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO) return;

            AdicionarQuebraDeRegra($"O profissional está {SituacaoProfissionalValorID.Descricao()}, e não pode apresentar defesa!");

            //EstaEmDiaComAnuidade();
        }

        public bool EhSocioDeUmaEmpresaEireli(PessoaJuridica pessoaJuridica) => pessoaJuridica?.NaturezaJuridicaID != null && new NaturezaJuridica().ObterNaturezasEireli().Contains((ENaturezaJuridica)pessoaJuridica.NaturezaJuridicaID) && pessoaJuridica.ComponentesAtivos.Any(c => c.ProfissionalSistemaID == PessoaID || c.CpfCnpj == CpfCnpj);

        public bool EhComponenteConsorcio(PessoaJuridica pessoaJuridica) => pessoaJuridica != null && pessoaJuridica.TipoEmpresaValorID == ETipoEmpresa.Consórcio && pessoaJuridica.ComponentesAtivos.Any(c => EmpresasValidas.Any(em => em.EmpresaSistema.CpfCnpj == c.CpfCnpj || c.EmpresaSistemaID.HasValue && c.EmpresaSistema.CpfCnpj == em.EmpresaSistema.CpfCnpj));

        public bool EhSocioEireliOuComponenteConsorcio(PessoaJuridica pessoaJuridica)
        {
            return
                //Se for sócio e empresa for eireli
                EhSocioDeUmaEmpresaEireli(pessoaJuridica)
                //Se for quadro técnico de um consórcio
                || EhComponenteConsorcio(pessoaJuridica);
        }

        internal void ProfissionalEsta(ESituacaoProfissionalSistema situacaoProfissionalSistema)
        {
            if (SituacaoProfissionalValorID == situacaoProfissionalSistema) return;

            AdicionarQuebraDeRegra($"O profissional está com a situação igual a {SituacaoProfissionalValorID.Descricao()} no sistema!");
        }

        public bool EstaInativoPeloMotivo(EMotivoSituacaoProfissionalSistema motivo)
        {
            return SituacaoProfissionalValorID == ESituacaoProfissionalSistema.INATIVO && MotivoSituacaoValorID == motivo;
        }

        internal void VerificaSePossuiTitulosValidoParaGerarAnuidade(int exercicioAnuidade)
        {
            if (TitulosAtivos.Any() && (!EhProvisorio || TitulosAtivos.Any(t => (t.DataFim ?? MinValue).Year >= exercicioAnuidade))) return;

            if (EhProvisorio)
            {
                AdicionarQuebraDeRegra($"Não é permitido gerar dívida de anuidade para profissionais provisórios com vencimento do título menor que o exercício de {exercicioAnuidade}!");
                return;
            }

            AdicionarQuebraDeRegra("O profissional não possui títulos validos!");
        }

        public bool ProfissionalPossuiTituloProvisorio()
        {
            return SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO && Titulos.Any(j => j.DataFim != null && j.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO);
        }

        public DateTime? ObterDataFinalMaisAntigaTituloProvisorio()
        {
            return !ProfissionalPossuiTituloProvisorio() ? null : Titulos.Where(x => x.DataFim.HasValue && x.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO).Select(x => x.DataFim).Max();
        }

        public void VerificaSePossuiTituloAtivo(TituloProfissional tituloProfissional)
        {
            if (tituloProfissional == null)
            {
                AdicionarQuebraDeRegra("O título do profissional não foi informado!");
                return;
            }

            if (Titulos.Any(x => x.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO && x.TituloProfissionalID == tituloProfissional.TituloProfissionalID)) return;

            AdicionarQuebraDeRegra($"O profissional não possui título ativo de {tituloProfissional.ObterDescricaoTitulo(TipoSexoID)}!");
        }

        internal void VerificaSePossuiSolicitacaoBaixaAnuidadeComParcelamentoEmAberto()
        {
            if (!SolicitacoesBaixaAnuidade.Any(s => s.SituacaoValorID == ESituacaoSolicitacaoBaixaAnuidade.ATIVA && s.ParcelasValidas.Any(p => p.SituacaoAprovacaoValorID != ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.DEFERIDA))) return;

            AdicionarQuebraDeRegra($"Já existe uma solicitação em aberto para o profissional {Nome}!");
        }

        internal void VerificaSePossuiTituloAtivo()
        {
            if (TitulosAtivos.Any()) return;

            AdicionarQuebraDeRegra($"O Profissional {Nome} não possui título ativo!");
        }

        public List<int> ObterExerciciosParaBaixaDeAnuidadePagaEmOutroCrea()
        {
            var anos = new List<int>();

            if (!AnuidadesProfissionalValidas.Any(a => a.Ano == Today.Year && (a.SolicitacaoBaixaAnuidadeID.HasValue || a.QuitouTodasAsParcelas))) anos.Add(Today.Year);

            for (var i = Today.Year - 1; i >= Today.Year - 2; i--)
            {
                if (!AnuidadesProfissionalValidas.Any(a => a.Ano == i && (a.SolicitacaoBaixaAnuidadeID.HasValue || a.QuitouTodasAsParcelas))) anos.Add(i);

                //Removida pela Tarefa nº 50266 
                //if (DateTime.Today < new DateTime(DateTime.Today.Year, (int)EMes.ABRIL, 1) && !AnuidadesProfissionalValidas.Any(a => a.Ano == i && (a.SolicitacaoBaixaAnuidadeID.HasValue || a.QuitouTodasAsParcelas))) anos.Add(i);
            }

            return anos;
        }

        internal void InativarCancelandoAnuidadesPosterioresCobranca(EMotivoSituacaoProfissionalSistema motivoSituacao, int usuarioID, int maiorExercicioCobranca)
        {
            if (!MotivoSituacaoValorID.HasValue)
                Inativar(motivoSituacao, usuarioID);
            if (!EhValido) return;

            foreach (var anuidadeProfissional in AnuidadesProfissionalValidas.Where(a => a.Ano > maiorExercicioCobranca && a.AnuidadeEmAbertoSemPagamento))
            {
                anuidadeProfissional.CancelarPorCobrancaDividaAtiva(usuarioID);
                if (anuidadeProfissional.EhValido) continue;

                AdicionarQuebrasDeRegra(anuidadeProfissional.ObterMensagens());
            }
        }

        internal void Inativar(EMotivoSituacaoProfissionalSistema motivoSituacao, int usuarioID)
        {
            MotivoSituacaoValorID = motivoSituacao;
            if (!ValidarInativacao()) return;

            SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;
            AtribuirDataAtualizacaoUsuarioAtualizacaoID(usuarioID);

            AdicionarMovimento(EAcaoProfissionalSistema.Atualiza_Situação, usuarioID);
        }

        public void AtivarProfissional(int usuarioID)
        {
            if (SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO) return;

            SituacaoProfissionalValorID = ESituacaoProfissionalSistema.ATIVO;
            MotivoSituacaoValorID = null;
            AtribuirDataAtualizacaoUsuarioAtualizacaoID(usuarioID);

            AdicionarMovimento(EAcaoProfissionalSistema.Atualiza_Situação, usuarioID);
        }

        internal void VerificaSeEstaComSituacao(ESituacaoProfissionalSistema situacaoProfissionalValorID)
        {
            if (SituacaoProfissionalValorID == situacaoProfissionalValorID) return;

            AdicionarQuebraDeRegra($"O profissional não está com a situação {situacaoProfissionalValorID.Descricao()}!");
        }

        public void VerificaSePodeEmitirCertidaoValidandoEstadoValidoDoTitulo()
        {
            VerificaSePodeEmitirCertidao();

            ValidarTituloProfissionalValido();

            EstaEmDiaComAnuidade();
        }

        public void VerificaSePodeEmitirCertidaoValidandoEstadoValidoDoTituloSemValidarAnuidade()
        {
            VerificaSePodeEmitirCertidao();

            ValidarTituloProfissionalValido();
        }

        public void VerificaSePodeEmitirCertidaoSemValidarEstadoValidoDoTituloSemValidarAnuidade()
        {
            VerificaSePodeEmitirCertidao();
        }

        public void VerificaSePossuiResponsabilidadeParaSolicitarExclusao()
        {
            if (EmpresasValidas.Any()) return;

            AdicionarQuebraDeRegra("O profissional não possui Reponsabilidade Técnica ativa!");
        }

        public void VerificaSePodeExcluirResponsabilidadeTecnica(int empresaPessoaID, Art art)
        {
            VerificaSePodeExcluirResponsabilidadeTecnica(empresaPessoaID, art, null);
        }

        public void VerificaSePodeExcluirResponsabilidadeTecnica(int empresaPessoaID, ArtSistemaLegado artGaleraPoco)
        {
            VerificaSePodeExcluirResponsabilidadeTecnica(empresaPessoaID, null, artGaleraPoco);
        }

        internal void VerificaSePossuiUsuarioAtivoDeProfissional()
        {
            if (Usuarios.Any() && Usuarios.Any(u => u.PossuiPerfilAtivo(EGrupoAcesso.EXTERNO, EPerfil.PROFISSIONAL_DO_SISTEMA))) return;

            AdicionarQuebraDeRegra($"O profissional {Nome} não possui usuário do tipo {EPerfil.PROFISSIONAL_DO_SISTEMA.Descricao()}!");
        }

        public void GerarDataDescontoPorIdade(int usuarioID)
        {
            if (DataInicioDesconto.HasValue || !DataNascimento.HasValue || !TipoSexoID.HasValue) return;

            if (Idade < ObterIdadeParaDesconto()) return;

            TipoDataDeDescontoValorID = ETipoDataDeDescontoProfissional.POR_IDADE;
            DataInicioDesconto = DataNascimento.Value.AddYears(ObterIdadeParaDesconto());
            AdicionarMovimento(EAcaoProfissionalSistema.Tipo_de_Desconto, usuarioID);
        }

        public void AdicionarMovimento(EAcaoProfissionalSistema acaoProcessoAdministrativo, int usuarioID)
        {
            var movimento = new ProfissionalSistemaMovimento(acaoProcessoAdministrativo, usuarioID);
            movimento.CriarHistorico(this);

            if (movimento.EstadoValido())
            {
                Movimentos.Add(movimento);
                return;
            }

            AdicionarQuebrasDeRegra(movimento.ObterMensagens());
        }

        public bool DiferencaEntreDataSolicitacaoRegistroComDataColacaoMaisAntigaEhMenorOuIgual180Dias()
        {
            //Desconto 50% de recem formado. Data de especialização não conta
            var dataColacao = DataColacaoMaisAntigaComSolicitacao();

            if (dataColacao == null || DataSolicitacaoRegistro == null) return false;

            var totalDias = (int)DataSolicitacaoRegistro.Value.Subtract(dataColacao.Value).TotalDays;
            //totalDias > 0 && Tarefa Nº 52151
            return totalDias <= 180;
        }

        public bool TeveDescontoPrimeiroRegistroParaUtilizarNaAtualizacaoViaConsole(Solicitacao solicitacao, AnuidadeProfissional anuidade)
        {
            var titulos = ((ProcessoPessoaFisica)solicitacao.Processo).TitulosAtivos.Where(t => TitulosAtivos.Any(tp => tp.TituloProfissionalID == t.TituloProfissionalID)).ToList();

            if (titulos.Count > 1)
            {
                if (titulos.Any(t => t.TituloProfissional.NivelFormacaoID == ENivelFormacao.GRADUAÇÃO))
                    titulos = titulos.Where(t => t.TituloProfissional.NivelFormacaoID == ENivelFormacao.GRADUAÇÃO).ToList();
                else if (titulos.Any(t => t.TituloProfissional.NivelFormacaoID == ENivelFormacao.TECNÓLOGO))
                    titulos = titulos.Where(t => t.TituloProfissional.NivelFormacaoID == ENivelFormacao.TECNÓLOGO).ToList();
                else if (titulos.Any(t => t.TituloProfissional.NivelFormacaoID == ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO))
                    titulos = titulos.Where(t => t.TituloProfissional.NivelFormacaoID == ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO).ToList();
            }

            var dataColacao = titulos.Select(r => r.DataColacaoConclusao).DefaultIfEmpty().Min() ?? MinValue;
            var dataSolicitacaoRegistro = solicitacao.ObterDataConclusaoSolicitacaoAguardandoPagamento();

            if (dataColacao == MinValue || !dataSolicitacaoRegistro.HasValue) return false;

            var totalDias = (int)dataSolicitacaoRegistro.Value.Subtract(dataColacao).TotalDays;
            return totalDias <= 180 && !TemDescontoPorIdadeOuTempoDeContribuicaoOuDoencaGrave(anuidade.Ano);
        }

        public void VerificaSePodeIncluirTituloDeEngenheiroDeSegurancaDoTrabalho(List<SolicitacaoItemRegistro> solicitacaoRegistrosAtivos)
        {
            if (!solicitacaoRegistrosAtivos.Any() || solicitacaoRegistrosAtivos.All(sr => sr.TituloProfissionalID != (int)ETituloProfissional.Engenheiro_de_Segurança_do_Trabalho)) return;

            var msg = $"{Nome} não pode incluir título de {ETituloProfissional.Engenheiro_de_Segurança_do_Trabalho.Descricao()}";
            if (TipoFormacaoCriterio == ETipoFormacaoCriterio.TÉCNICO_DE_NÍVEL_MÉDIO)
                AdicionarQuebraDeRegra($"{msg}, por não possuir título de nível superior!");
            else if (EhProvisorio && !TitulosValidos.Any())
                AdicionarQuebraDeRegra($"{msg}, por estar com o registro provisório vencido!");
        }

        public decimal ObterPontuacaoDeAcordoComQuadrosTecnicosValido(int empresaPessoaID)
        {
            return EmpresasValidas.Where(e => e.EmpresaPessoaID != empresaPessoaID).Where(quadroTecnico => !quadroTecnico.EhSocioEireliOuComponenteConsorcio()).Sum(quadroTecnico => quadroTecnico.EmpresaSistema.ObterPontuacao());
        }

        public void VerificaSeExcedeuPontuacaoMaxima(decimal pontuacao)
        {
            //if (pontuacao <= PontuacaoMaximaProfissional) return;

            //AdicionarQuebraDeRegra($"{(TipoSexoID == ETipoSexo.MASCULINO ? "O" : "A")} profissional {Nome} excedeu a pontuação máxima de {PontuacaoMaximaProfissional} pontos, pontuação final {pontuacao}!");
        }

        /// <summary>
        /// Utilizado na tela de montagem de processo para solicitações de exclusão de responsável técnico e regularização de pj
        /// </summary>
        /// <returns></returns>
        public List<ProfissionalTitulo> ObterTitulosParaMontagemDeProcesso()
        {
            return EhProvisorio ? new List<ProfissionalTitulo> { Titulos.First(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO) } : TitulosValidos.ToList();
        }

        internal void VerificaSeProfissionalPodeEmitirCertidaoDeGeorreferenciamento()
        {
            if (TitulosValidos.Any(t => t.PossuiGeorreferenciamento)) return;

            AdicionarQuebraDeRegra($"{(TipoSexoID == ETipoSexo.MASCULINO ? "O" : "A")} Profissional {Nome} não possui atribuição de Georreferenciamento, se deseja está atribuição solicite uma revisão de atribuição junto ao {EConselhoRegional.CREA___MS.Descricao()}!");
        }

        internal void VerificaSeConselheiroPossuiProcessoAIAguardandoRelatoComMaisDe60Dias()
        {
            if (JulgamentosRelatores.Any() && JulgamentosRelatores.Any(x => x.DataCadastro < Today.AddDays(-60)
                && x.Julgamento.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO
                && x.Julgamento.ProcessoAIJulgamentoRelatorID == x.ProcessoAIJulgamentoRelatorID
                && x.Julgamento.ProcessoAutoInfracao.ProcessoAIJulgamentoValidoID == x.ProcessoAIJulgamentoID
                && x.Julgamento.ProcessoAutoInfracao.SituacaoValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO))
                AdicionarQuebraDeRegra($"O {Nome} possui processo(s) de AI aguardando relato há mais de 60 dias!");
        }

        public void AtribuirDataAtualizacaoUsuarioAtualizacaoID(int usuarioID)
        {
            DataAtualizacaoProfissional = Now;
            UsuarioAtualizacaoProfissionalID = usuarioID;
        }

        public ETipoDescontoAnuidade? ObterTipoDescontoAnuidade(int ano, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            if (TemDescontoPorSerSocioDeEmpresaEireliComAnuidadeQuite(ano, new DateTime(ano, (int)EMes.JANEIRO, 1), exercicioLimiteDescontoEmpresarioIndividual))
                return ETipoDescontoAnuidade.Empresário_individual;

            if (TemDescontoPorIdadeOuTempoDeContribuicaoOuDoencaGrave(ano))
            {
                switch (TipoDataDeDescontoValorID.Value)
                {
                    case ETipoDataDeDescontoProfissional.POR_IDADE:
                        return ETipoDescontoAnuidade.Por_idade;
                    case ETipoDataDeDescontoProfissional.PORTADOR_DE_DOENÇA_GRAVE:
                        return ETipoDescontoAnuidade.Portador_de_doença_grave;
                    case ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO:
                        return ETipoDescontoAnuidade.Por_tempo_de_contribuição;
                }
            }

            return null;
        }

        internal void AtivarProfissionalPorPagamentoAnuidade(ETipoAnuidade tipoAnuidadePagaValorID, int usuarioID)
        {
            if ((MotivoSituacaoValorID == EMotivoSituacaoProfissionalSistema.AGUARDANDO_PRIMEIRA_ANUIDADE && tipoAnuidadePagaValorID != ETipoAnuidade.Primeira_Anuidade)
                || (new[] { EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO, EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO }.Contains(MotivoSituacaoValorID ?? 0) && tipoAnuidadePagaValorID != ETipoAnuidade.Proporcional_de_Reabilitação))
            {
                AdicionarQuebraDeRegra($"Profissional está inativo pelo motivo {MotivoSituacaoValorID.Descricao()} e não pode ser ativado pelo pagamento da anuidade do tipo {tipoAnuidadePagaValorID.Descricao()}!");
                return;
            }

            AtivarProfissional(usuarioID);
        }

        private int ObterIdadeParaDesconto()
        {
            switch (TipoSexoID)
            {
                case ETipoSexo.FEMININO:
                    return IdadeFemininaParaConcederDesconto90PorCento;
                case ETipoSexo.MASCULINO:
                    return IdadeMasculinaParaConcederDesconto90PorCento;
                default:
                    return IdadeMasculinaParaConcederDesconto90PorCento + IdadeFemininaParaConcederDesconto90PorCento;
            }
        }
        private void VerificaSePodeEmitirCertidao()
        {
            VerificaSeEstaComSituacao(ESituacaoProfissionalSistema.ATIVO);
            if (!EhValido) return;

            ValidarCadastro();
            if (!EhValido) return;

            VerificaSePossuiBloqueioDeEmissaoDeCertidao();
            if (!EhValido) return;

            VerificaSeEstaEmDiaComRecuperacaoCredito();

            VerificaSeEstaEmDiaComTermoDeConfissaoDeDividaAtiva();
        }
        private bool ValidarInativacao()
        {
            if (MotivoSituacaoValorID != null && MotivoSituacaoValorID != 0) return EhValido;

            AdicionarQuebraDeRegra("Informe o Motivo para Inativação do Profissional!");
            return EhValido;
        }
        private void ValidarTituloProfissionalValido()
        {
            foreach (var titulo in TitulosValidos)
            {
                titulo.EstadoValido();
                if (titulo.EhValido) continue;

                AdicionarQuebrasDeRegra(titulo.ObterMensagens());
            }

        }

        internal void ValidarCadastro()
        {
            if (UFRegistroID != EUF.MS && string.IsNullOrWhiteSpace(NumeroRegistro))
                AdicionarQuebraDeRegra("Profissional sem número de registro!");

            if (!TitulosValidos.Any())
                AdicionarQuebraDeRegra("Profissional não possui títulos válidos!");

            ValidarCadastroPessoaFisica();

        }

        private void VerificaSePodeExcluirResponsabilidadeTecnica(int empresaPessoaID, Art art, ArtSistemaLegado artGaleraPoco)
        {
            if (EmpresasValidas.All(e => e.EmpresaPessoaID != empresaPessoaID))
            {
                AdicionarQuebraDeRegra("O profissional não possui Reponsabilidade Técnica ativa para a empresa informada!");
                return;
            }

            var quadroTecnico = EmpresasValidas.First(e => e.SituacaoValorID == ESituacao.ATIVO && e.EmpresaPessoaID == empresaPessoaID);
            if (quadroTecnico.ArtID.HasValue || art == null && artGaleraPoco == null) return;

            var cnpjEmpresaContratada = (art != null ? art.EmpresaContratada?.CpfCnpj : artGaleraPoco.EmpresaContratada?.CNPJ ?? artGaleraPoco.CpfCnpjContratante).RemoveMascara();
            var tipoArt = art?.TipoArtValorID ?? artGaleraPoco.TipoArtValorID;

            if (cnpjEmpresaContratada != quadroTecnico.EmpresaSistema.CpfCnpj)
                AdicionarQuebraDeRegra($"A ART {art?.Numero ?? artGaleraPoco?.NumeroArt} não pertence a empresa contratada {quadroTecnico.EmpresaSistema.Nome}!");

            if (tipoArt == ETipoArt.CARGO__FUNÇÃO) return;

            AdicionarQuebraDeRegra($"A ART {art?.Numero ?? artGaleraPoco?.NumeroArt} não é do tipo {ETipoArt.CARGO__FUNÇÃO.Descricao()}!");
        }


    }
}