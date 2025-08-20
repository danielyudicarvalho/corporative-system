namespace Domain.Logic.Entities.Anuidade.Cobranca
{
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Cadastro.PF.Profissional;
    using Cadastro.PJ.Empresa;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Anuidade.Cobranca;
    using ConstantTypes.Cadastro;
    using DividaAtiva;
    using Processo;
    using Processo.Administrativo;
    using Processo.Administrativo.Postagem;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class AnuidadeCobranca : BaseEntity
    {
        public const int QtdDiasAcrescidoAR = 30;
        public AnuidadeCobranca() { }

        public AnuidadeCobranca(int usuarioID, ProfissionalSistema profissionalSistema)
        {
            ProfissionalSistema = profissionalSistema;
            ProfissionalSistemaID = profissionalSistema.PessoaID;
            ConfigurarConstrutorCobrancaAnuidade(usuarioID);
        }

        public AnuidadeCobranca(int usuarioID, EmpresaSistema empresaSistema)
        {
            EmpresaSistema = empresaSistema;
            EmpresaSistemaID = empresaSistema.PessoaID;
            ConfigurarConstrutorCobrancaAnuidade(usuarioID);
        }

        public int AnuidadeCobrancaID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public int? ProfissionalSistemaID { get; set; }
        public int? EmpresaSistemaID { get; set; }
        public string Justificativa { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public int? UltimaAnuidadeCobrancaNotificacaoID { get; set; }
        public int? UltimaAnuidadeCobrancaDespachoID { get; set; }
        public ENovaAcaoAnuidadeCobranca? NovaAcaoValorID { get; set; }
        public ESituacaoAnuidadeCobranca SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual EmpresaSistema EmpresaSistema { get; set; }
        public virtual ProcessoMotivo ProcessoMotivo { get; set; }
        public virtual AnuidadeCobrancaDocumento UltimaAnuidadeCobrancaNotificacao { get; set; }
        public virtual AnuidadeCobrancaDocumento UltimaAnuidadeCobrancaDespacho { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<AnuidadeCobrancaExercicio> Exercicios { get; set; } = new List<AnuidadeCobrancaExercicio>();
        public virtual ICollection<AnuidadeCobrancaHistorico> Historicos { get; set; } = new List<AnuidadeCobrancaHistorico>();
        public virtual ICollection<AnuidadeCobrancaDocumento> Documentos { get; set; } = new List<AnuidadeCobrancaDocumento>();
        public virtual ICollection<DividaAtiva> DividasAtiva { get; set; } = new List<DividaAtiva>();

        public ProcessoAdmPostagem ProcessoAdmPostagem => UltimaAnuidadeCobrancaNotificacao?.Postagem;
        public Endereco EnderecoCorrespondencia => ProfissionalSistema?.ObterEnderecoCorrespondencia() ?? EmpresaSistema?.ObterEnderecoCorrespondencia();
        public string NomeProfissionalEmpresa => ProfissionalSistema?.Nome ?? EmpresaSistema?.Nome;
        public string NumeroRegistroProfissionalEmpresa => ProfissionalSistema?.NumeroRegistroFormatado() ?? EmpresaSistema?.NumeroRegistro;
        public string RazaoSocialEmpresa => EmpresaSistema?.RazaoSocial;
        public string CpfCnpjProfissionalEmpresa => ProfissionalSistema?.Cpf ?? EmpresaSistema?.CpfCnpj;
        public int PessoaIDProfissionalEmpresa => ProfissionalSistema?.PessoaID ?? EmpresaSistema?.PessoaID ?? 0;
        public IEnumerable<AnuidadeCobrancaExercicio> ExerciciosAtivos => Exercicios.Where(e => e.SituacaoValorID == ESituacaoAnuidadeCobrancaExercicio.ATIVO);
        public bool PodeSerArquivada => !new[] { ESituacaoAnuidadeCobranca.ARQUIVADA, ESituacaoAnuidadeCobranca.CANCELADA, ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA }.Contains(SituacaoValorID);

        public ESituacaoAnuidadeCobranca[] ObterSituacoesQueNaoPermitemGerarNovaCobranca => new[]
        {
            ESituacaoAnuidadeCobranca.AGUARDANDO_ASSINATURA,
            ESituacaoAnuidadeCobranca.AGUARDANDO_NOTIFICAÇÂO_DE_LANÇAMENTO,
            ESituacaoAnuidadeCobranca.ASSINADO,
            ESituacaoAnuidadeCobranca.EM_PAGAMENTO
        };

        public bool NaoPermiteGerarNovaCobranca()
        {
            return ObterSituacoesQueNaoPermitemGerarNovaCobranca.Contains(SituacaoValorID);
        }

        internal void AtribuirSituacaoEmDividaAtiva(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeColocarEmDividaAtiva(usuarioLogado);
            if (!EhValido) return;

            AtribuirSituacaoCriandoHistorico(ESituacaoAnuidadeCobranca.EM_DÍVIDA_ATIVA, usuarioLogado.UsuarioID);
        }

        internal void EncaminharParaDivida(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeEncaminharParaDividaAtiva(usuarioLogado);
            if (!EhValido) return;

            AtribuirSituacaoCriandoHistorico(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA, usuarioLogado.UsuarioID);
        }

        internal void AdicionarExercicio(int exercicio, int usuarioID)
        {
            var cobrancaExercicio = new AnuidadeCobrancaExercicio(exercicio, usuarioID);
            cobrancaExercicio.EstadoValido();
            cobrancaExercicio.ValidarExercicio();

            if (cobrancaExercicio.EhValido)
                Exercicios.Add(cobrancaExercicio);
            else
                AdicionarQuebrasDeRegra(cobrancaExercicio.ObterMensagens());
        }

        public Pessoa ObterInteressado()
        {
            if (EmpresaSistema != null) return EmpresaSistema;

            return ProfissionalSistema;
        }

        internal string ObterExercicios()
        {
            return string.Join(",", ExerciciosAtivos.Select(x => x.Exercicio));
        }

        internal void VerificaSeEstaComSituacao(ESituacaoAnuidadeCobranca situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A cobrança não está com a situação {situacaoValorID.Descricao()}!");
        }

        internal void VerificaSePodeColocarEmDividaAtiva(UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA);
            if (!EhValido) return;

            ValidarSePodeEncaminharOuColocarEmDividaAtiva(usuarioLogado);
        }

        internal void VerificaSePodeEncaminharParaDividaAtiva(UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoAnuidadeCobranca.GERADA);
            if (!EhValido) return;

            ValidarSePodeEncaminharOuColocarEmDividaAtiva(usuarioLogado);
        }

        private void ValidarSePodeEncaminharOuColocarEmDividaAtiva(UsuarioLogado usuarioLogado)
        {
            if (QuitouAlgumaAnuidadeEmCobrancaOuNaoExisteParcelamentoVencidoParaAlgumaAnuidadeEmCobranca())
            {
                AdicionarQuebraDeRegra($"Não é permitido {ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA.Descricao()} anuidade que foi paga ou não está vencida!");
                return;
            }

            if ((ProfissionalSistema?.PossuiRestricaoAtiva(ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa) ?? false) ||
                (EmpresaSistema?.PossuiRestricaoAtiva(ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa) ?? false))
            {
                AdicionarQuebraDeRegra($"{(EmpresaSistema != null ? $"A empresa {EmpresaSistema.RazaoSocial ?? EmpresaSistema.Nome}" : $"O profissional {ProfissionalSistema.Nome}")} possui restrição do tipo {ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa.Descricao()}!");
                return;
            }

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            ProcessoAdministrativo.VerificaSeUsuarioPertenceAhAreaAtualDoProcesso(usuarioLogado);
            ProcessoAdministrativo.VerificaSePossuiInteressadoAtivoPorCpfCnpj(CpfCnpjProfissionalEmpresa);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }

        public override bool EstadoValido()
        {
            if (!EmpresaSistemaID.HasValue && !ProfissionalSistemaID.HasValue)
                AdicionarQuebraDeRegra("Informe um Profissional ou uma Empresa do sistema!");

            if (EmpresaSistemaID.HasValue && ProfissionalSistemaID.HasValue)
                AdicionarQuebraDeRegra("Não é permitido na mesma cobrança informar o Profissional e a Empresa do sistema!");

            ValidarExercicios();

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de cadastro!");

            return EhValido;
        }

        internal bool QuitouAlgumaAnuidadeEmCobranca()
        {
            var quitou = false;

            foreach (var exercicio in ExerciciosAtivos)
            {
                if (ProfissionalSistema != null)
                {
                    quitou = ProfissionalSistema.AnuidadesProfissionalValidas.Where(e => e.Ano == exercicio.Exercicio).All(ap => ap.QuitouTodasAsParcelas);
                    //quitou = ProfissionalSistema.AnuidadesProfissionalValidas.Any(ap => ExerciciosAtivos.Any(e => e.Exercicio == ap.Ano) && ap.QuitouTodasAsParcelas);
                }
                if (EmpresaSistema != null)
                {
                    quitou = EmpresaSistema.AnuidadesEmpresaValidas.Where(e => e.Ano == exercicio.Exercicio ).All(ap=> ap.QuitouTodasAsParcelas);                    
                    //quitou = EmpresaSistema.AnuidadesEmpresaValidas.Any(ap => ExerciciosAtivos.Any(e => e.Exercicio == ap.Ano) && ap.QuitouTodasAsParcelas);
                }

                if (quitou) break;

            }

            return quitou;
        }

        internal bool ExisteAnuidadeValidaParaExercicio()
        {
            if (ProfissionalSistema != null)
                return ProfissionalSistema.AnuidadesProfissionalValidas.Any(a => ExerciciosAtivos.Any(e => e.Exercicio == a.Ano));

            if (EmpresaSistema != null)
                return EmpresaSistema.AnuidadesEmpresaValidas.Any(a => ExerciciosAtivos.Any(e => e.Exercicio == a.Ano));

            return false;
        }

        internal bool ExisteParcelamentoVencidoParaAlgumaAnuidadeEmCobranca()
        {
            var parcelamentoVencido = false;
            if (ProfissionalSistema != null)
                parcelamentoVencido = ProfissionalSistema.AnuidadesProfissionalValidas.Any(ap => ExerciciosAtivos.Any(e => e.Exercicio == ap.Ano) && ap.ExisteParcelamentoEmAtraso);

            if (EmpresaSistema != null)
                parcelamentoVencido = EmpresaSistema.AnuidadesEmpresaValidas.Any(ae => ExerciciosAtivos.Any(e => e.Exercicio == ae.Ano) && ae.ExisteParcelamentoEmAtraso);

            return parcelamentoVencido;
        }

        internal void AtualizarUsuarioEDataDeAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        internal bool QuitouAlgumaAnuidadeEmCobrancaOuNaoExisteParcelamentoVencidoParaAlgumaAnuidadeEmCobranca()
        {
            return QuitouAlgumaAnuidadeEmCobranca() || !ExisteParcelamentoVencidoParaAlgumaAnuidadeEmCobranca();
        }

        static internal DateTime ObterDataReferenciaParaGeracaoDeCobranca(int ano)
        {
            return new DateTime(ano, (int)EMes.ABRIL, 1).AddYears(1);
        }

        private void CriarHistorico(int usuarioID)
        {
            var historico = new AnuidadeCobrancaHistorico(this, usuarioID);
            if (historico.EstadoValido())
            {
                Historicos.Add(historico);
                return;
            }

            AdicionarQuebrasDeRegra(historico.ObterMensagens());
        }
        private void ValidarExercicios()
        {
            if (!Exercicios.Any())
            {
                AdicionarQuebraDeRegra("Informe os exercícios das anuidades!");
                return;
            }

            foreach (var exercicio in ExerciciosAtivos)
            {
                if (exercicio.EstadoValido()) continue;

                AdicionarQuebrasDeRegra(exercicio.ObterMensagens());
            }
        }
        private DateTime? ObterDataRecebimentoAROuPublicacaoEmDiarioOficial()
        {
            return UltimaAnuidadeCobrancaNotificacao?.Postagem?.UltimoControlePostagem?.DataRecebimento ?? UltimaAnuidadeCobrancaNotificacao?.Postagem?.DataPublicacao;
        }
        private void AtribuirSituacaoCriandoHistorico(ESituacaoAnuidadeCobranca situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
            CriarHistorico(usuarioID);
        }
        private void AtualizarNovaAcao(ENovaAcaoAnuidadeCobranca? novaAcaoValorID, int usuarioID)
        {
            NovaAcaoValorID = novaAcaoValorID;
            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }
        private void VerificaSeExisteAnuidadeEmRecuperacaoDeCredito()
        {
            var pessoa = ObterInteressado();
            if (!pessoa.PossuiRecuperacaoCreditoAtiva() || !pessoa.RecuperacoesCreditoAtivasPorTipo(ETipoDividaRecuperacaoCredito.Anuidade).Any()) return;

            foreach (var exercicio in ExerciciosAtivos)
            {
                if (pessoa.RecuperacoesCreditoAtivasPorTipo(ETipoDividaRecuperacaoCredito.Anuidade).Any(x => x.AnuidadesAtivas.Any(a => a.ObterAno() == exercicio.Exercicio)))
                    AdicionarQuebraDeRegra($"A anuidade do exercício {exercicio.Exercicio} está em cobrança na Recuperação de Crédito!");
            }
        }
        private void ConfigurarConstrutorCobrancaAnuidade(int usuarioID)
        {
            SituacaoValorID = ESituacaoAnuidadeCobranca.GERADA;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            CriarHistorico(usuarioID);
        }
    }
}