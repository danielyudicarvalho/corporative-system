namespace Domain.Logic.Entities.Art
{
    using Administracao;
    using Architecture;
    using Atendimento;
    using Atendimento.Certidao.PF;
    using Autenticacao;
    using Cadastro;
    using Cadastro.PF.Profissional;
    using Cadastro.PJ;
    using Cadastro.PJ.Empresa;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Art;
    using ConstantTypes.Art.RepositorioNacional;
    using ConstantTypes.Atendimento;
    using ConstantTypes.Financeiro;
    using Cub;
    using DepartamentoAssessoriaTecnica;
    using Financeiro;
    using Poco.RepositorioNacional;
    using Receituario;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public partial class Art : BaseEntity
    {
        private const int ParcelaUnica = 1;
        public const int QtdDiasVencimentoOrgaoGovernamental = 30;

        public Art() { }

        public int ArtID { get; set; }
        public ETipoArt TipoArtValorID { get; set; }
        public string Numero { get; set; }
        public int? ArtVinculadaID { get; set; }
        public int? ArtSubstituidaID { get; set; }
        public string NumeroArtVinculada { get; set; }
        public int? ArtComplementarID { get; set; }
        public ETipoVinculoParticipacaoTecnica? TipoVinculoParticipacaoTecnicaValorID { get; set; }
        public ETipoParticipacaoTecnica? TipoParticipacaoTecnicaValorID { get; set; }
        public int? EmpresaContratadaID { get; set; }
        public int ProfissionalID { get; set; }
        public string Observacao { get; set; }
        public int? EntidadeClasseID { get; set; }
        public bool? Lei9307 { get; set; }
        public bool? Decreto5296 { get; set; }
        public bool? PossuiContratosSubEmpreitada { get; set; }
        public int? TituloFinanceiroID { get; set; }
        public ESituacaoART SituacaoValorID { get; set; }
        public DateTime? DataConclusao { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public DateTime? DataBaixa { get; set; }
        public DateTime? DataCancelamento { get; set; }
        public EMotivosCancelamentoART? MotivoCancelamentoValorID { get; set; }
        public int? UsuarioCancelamentoID { get; set; }
        public bool EhAposteriori { get; set; }
        public string NumeroArtSubstituida { get; set; }
        public int? UsuarioAprovouDeferiuSubID { get; set; }
        public string MotivoIndeferimentoSubstituicao { get; set; }
        public bool Excluido { get; set; }
        public DateTime? DataExclusao { get; set; }
        public int? FaixaContrato { get; set; }
        public int? FaixaPagamento { get; set; }
        public int? FaixaCriterioCobrancaID { get; set; }
        public int? NumeroSubstituicoes { get; set; }
        public decimal? ValorPrimeiraSubstituicaoLegado { get; set; }
        public DateTime? DataTransmissao { get; set; }
        public DateTime? DataTransmissaoBaixa { get; set; }
        public DateTime? DataTransmissaoCancelamento { get; set; }
        public DateTime? DataTransmissaoAnulacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public bool SubstituicaoDoSistemaLegado { get; set; }
        public string CpfProfissional { get; set; }
        public string RnpProfissional { get; set; }
        public string NomeProfissional { get; set; }
        public string NumeroRegistroProfissional { get; set; }
        public string NumeroVistoProfissional { get; set; }
        public string CnpjEmpresaContratada { get; set; }
        public string NomeEmpresaContratada { get; set; }
        public string RazaoSocialEmpresaContratada { get; set; }
        public string NumeroRegistroEmpresaContratada { get; set; }
        public string NumeroVistoEmpresaContratada { get; set; }
        public string CnpjEntidadeClasse { get; set; }
        public string NomeEntidadeClasse { get; set; }
        public string RazaoSocialEntidadeClasse { get; set; }
        public int? PassoAtual { get; set; }
        public string PassoAtualDescricao { get; set; }
        public int? MaiorPasso { get; set; }
        public string MaiorPassoDescricao { get; set; }
        public int? QtdMaximaRA { get; set; }
        public int? SaldoRA { get; set; }
        public DateTime? DataValidadeSaldoRA { get; set; }
        public DateTime? DataBaixaSaldoRA { get; set; }
        public int? UsuarioBaixaSaldoRAID { get; set; }

        public virtual EmpresaSistema EmpresaContratada { get; set; }
        public virtual ProfissionalSistema Profissional { get; set; }
        public virtual PessoaJuridica EntidadeClasse { get; set; }
        public virtual Art ArtComplementar { get; set; }
        public virtual Art ArtSubstituida { get; set; }
        public virtual Art ArtVinculada { get; set; }
        public virtual Titulo TituloFinanceiro { get; set; }
        public virtual Usuario UsuarioAprovouDeferiuSubstituicao { get; set; }
        public virtual Usuario UsuarioCancelamento { get; set; }
        public virtual ArtSubstituicao ArtSubstituicao { get; set; }
        public virtual FaixaCriterioCobranca FaixaCriterioCobranca { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Usuario UsuarioBaixaSaldoRA { get; set; }

        public virtual ICollection<ContratanteArt> Contratantes { get; set; } = new List<ContratanteArt>();
        public virtual ICollection<AtividadeTecnicaArt> AtividadesTecnicas { get; set; } = new List<AtividadeTecnicaArt>();
        public virtual ICollection<Art> Complementares { get; set; } = new List<Art>();
        public virtual ICollection<Art> Vinculadas { get; set; } = new List<Art>();
        public virtual ICollection<CertidaoAcervoTecnico> Certidoes { get; set; } = new List<CertidaoAcervoTecnico>();
        public virtual ICollection<TituloProfissionalArt> Titulos { get; set; } = new List<TituloProfissionalArt>();
        public virtual ICollection<SolicitacaoItemArt> SolicitacoesItemArt { get; set; } = new List<SolicitacaoItemArt>();
        public virtual ICollection<QuadroTecnico> QuadrosTecnicos { get; set; } = new List<QuadroTecnico>();
        public virtual ICollection<BlocoReceitaAgronomica> BlocosReceitaAgronomica { get; set; } = new List<BlocoReceitaAgronomica>();
        public virtual ICollection<ArtProcessoPessoaFisica> ArtProcessoPessoaFisica { get; set; } = new List<ArtProcessoPessoaFisica>();

        public virtual ICollection<ArtProcessoPessoaJuridica> ArtsProcessoPessoaJuridica { get; set; } = new List<ArtProcessoPessoaJuridica>();

        public virtual ICollection<Art> ArtsSubstitutas { get; set; } = new List<Art>();
        public virtual ICollection<ProfissionalSistemaMovimentoRA> MovimentosReceitasAgronomicas { get; set; } = new List<ProfissionalSistemaMovimentoRA>();
        public virtual ICollection<ReceitaAgronomica> ReceitasAgronomicas { get; set; } = new List<ReceitaAgronomica>();

        public IEnumerable<ArtProcessoPessoaFisica> ArtProcessoPessoaFisicaAtiva => ArtProcessoPessoaFisica.Where(x => x.SituacaoValorID == ESituacaoArtProcessoPessoaFisica.ATIVA);
        public IEnumerable<TituloProfissionalArt> TitulosValidos => Titulos.Where(x => !x.Excluir);

        //Campos não mapeados
        public string TitulosStr => string.Join(" - ", Titulos.Select(t => t.ProfissionalTitulo.DescricaoTitulo));
        public string NomeContratante => TipoArtValorID == ETipoArt.OBRA_SERVIÇO || TipoArtValorID == ETipoArt.CARGO__FUNÇÃO ? Contratantes.Any() ? Contratantes.First().NomeContratante : string.Empty : Contratantes.Count > 1 ? "Vários" : Contratantes.Any() ? Contratantes.First().NomeContratante : string.Empty;
        public string ControllerArt => TipoArtValorID == ETipoArt.OBRA_SERVIÇO ? "ArtObraServico" : TipoArtValorID == ETipoArt.CARGO__FUNÇÃO ? "ArtCargoFuncao" : "ArtMultiplaMensal";
        public bool PodeSerComplementada => SituacaoValorID == ESituacaoART.ATIVA && TipoArtValorID == ETipoArt.OBRA_SERVIÇO && !ArtComplementarID.HasValue;
        public bool PodeSerSubstituida => SituacaoValorID == ESituacaoART.ATIVA;
        public bool PodeExcluir => new[] { ESituacaoART.CONCLUÍDA, ESituacaoART.PENDENTE }.Contains(SituacaoValorID);
        public bool EhSubstituicao => !string.IsNullOrEmpty(NumeroArtSubstituida) || ArtSubstituidaID.HasValue;
        public bool EhComplementar => ArtComplementarID.HasValue;
        public bool EhSubstituicaoLegado => !string.IsNullOrEmpty(NumeroArtSubstituida);
        public bool PodeSerImpressa => SituacaoValorID == ESituacaoART.ATIVA || SituacaoValorID == ESituacaoART.BAIXADA || !EhAposteriori && SituacaoValorID == ESituacaoART.CONCLUÍDA && TituloFinanceiro.Guias.First().DataVencimento > Today;
        public IEnumerable<Art> ComplementaresNaoSubstituidasValidas => Complementares.Where(c => !c.ArtSubstituidaID.HasValue && new[] { ESituacaoART.ATIVA, ESituacaoART.CONCLUÍDA }.Contains(c.SituacaoValorID) && !c.Excluido);
        public IEnumerable<Art> VinculadasValidas => Vinculadas.Where(c => c.PodeSerImpressa && !c.Excluido);

        public string NumeroArtFormatado => ObterSituacoesQuePermitemVisualizarNumeroART().Contains(SituacaoValorID) ? Numero : $"{(int)EConselhoRegional.CREA___MS}{Now.Year}*******";
        public bool PossuiArtSubstituicao => ArtSubstituicao != null;
        public bool EhIsenta => !TituloFinanceiroID.HasValue && SituacaoValorID != ESituacaoART.PENDENTE && SituacaoValorID != ESituacaoART.EM_ANÁLISE;
        public bool EhSubjudice => TituloFinanceiroID != null && TituloFinanceiro.RestricaoID.HasValue;

        public EOrigemArt OrigemArtValorID => EOrigemArt.eCrea;
        public string NumeroRegistroVistoProfissional { get; set; }
        public string CpfCnpjContratante { get; set; }

        public void VerificaSePodeSerUtilizadaEmOutroProcessoOuSolicitacao(int solicitacaoID)
        {
            if (!SolicitacoesItemArt.Any()) return;

            if (SolicitacoesItemArt.Any(itemArt => itemArt.SolicitacaoID != solicitacaoID
                && itemArt.Solicitacao.Processo != null
                && !new[] { ESituacaoProcessoAtendimento.FINALIZADO, ESituacaoProcessoAtendimento.CANCELADO, ESituacaoProcessoAtendimento.ARQUIVADO }.Contains(itemArt.Solicitacao.Processo.SituacaoValorID)
                && itemArt.Solicitacao.Processo is ProcessoPessoaFisica processoPessoaFisica
                && processoPessoaFisica.Arts.Any(art => art.ArtID == ArtID && art.SituacaoValorID == ESituacaoArtProcessoPessoaFisica.ATIVA)))
                AdicionarQuebraDeRegra($"A ART nº {NumeroArtFormatado} não pode ser utilizada, pois já foi adicionada em um processo que ainda não foi finalizado ou cancelado!");
        }

        public void VerificaSeContratantePossuiEndereco()
        {
            if (Contratantes.Any(x => x.EnderecoArt != null)) return;

            AdicionarQuebraDeRegra("Contratante não possui endereço!");
        }

        internal void VerificaSeUsuarioPodeVisualizarArt(UsuarioLogado usuarioLogado)
        {
            if (UsuarioPodeVisualizarArt(usuarioLogado)) return;

            AdicionarQuebraDeRegra("Acesso Negado!");
        }

        internal void VerificaSePodeImprimirBoleto()
        {
            var boleto = TituloFinanceiro?.GuiasAtivas.LastOrDefault()?.Boleto;

            if (boleto == null)
            {
                AdicionarQuebraDeRegra("Não existe boleto para impressão!");
                return;
            }

            boleto.VerificaSePodeSerImpresso();

            if (boleto.EhValido) return;

            AdicionarQuebrasDeRegra(boleto.ObterMensagens());
        }

        internal void VerificaSeEstaComSituacao(ESituacaoART[] situacoes)
        {
            if (situacoes.Contains(SituacaoValorID)) return;

            AdicionarQuebraDeRegra($"A ART {NumeroArtFormatado} não está {string.Join("OU ", situacoes.Select(x => x.Descricao()))}!");
        }

        internal void VerificaSeEstaComSituacao(ESituacaoART situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A ART {NumeroArtFormatado} não está {situacao.Descricao()}!");
        }

        internal void VerificaSeEhDoTipo(ETipoArt tipo)
        {
            if (TipoArtValorID == tipo) return;

            AdicionarQuebraDeRegra($"A ART {NumeroArtFormatado} não é do tipo {tipo.Descricao()}!");
        }

        public void VerificaSePodeGerarNovaFichaVisita()
        {
            VerificaSeEstaComSituacao(new[] { ESituacaoART.ATIVA, ESituacaoART.BAIXADA, ESituacaoART.CONCLUÍDA });
        }

        internal void VerificaSePodeSerVinculadaAoBlocoDeReceitasAgronomica(int profissionalID)
        {
            VerificaSePertenceAoProfissional(profissionalID);
            VerificaSeEstaComSituacao(ESituacaoART.ATIVA);
            if (!EhValido) return;

            if (BlocosReceitaAgronomica.Any(b => b.SituacaoValorID == ESituacaoBlocoReceitaAgronomica.ATIVO))
            {
                AdicionarQuebraDeRegra($"A ART nº {NumeroArtFormatado} está vinculada a um bloco de receita ativo!");
                return;
            }

            if (!QtdMaximaRA.HasValue)
            {
                AdicionarQuebraDeRegra($"A ART nº {NumeroArtFormatado} não existe saldo de RA!");
                return;
            }

            if (SaldoRA != QtdMaximaRA)
            {
                AdicionarQuebraDeRegra($"A ART nº {NumeroArtFormatado} não possui saldo de RA!");
                return;
            }

            if (DataValidadeSaldoRA >= Today) return;

            AdicionarQuebraDeRegra($"A ART nº {NumeroArtFormatado} está com o saldo de RA vencido!");
        }

        internal ESituacaoART[] ObterSituacoesQuePermitemVisualizarNumeroART()
        {
            return new[] { ESituacaoART.ATIVA, ESituacaoART.EM_ANÁLISE, ESituacaoART.BAIXADA, ESituacaoART.CANCELADA, ESituacaoART.NULA, ESituacaoART.SUBSTITUÍDA };
        }

        public void AtualizaTransmissao(ArtNacional artNacional)
        {
            if (DataTransmissao.HasValue) return;

            DataTransmissao = Now;
            if (artNacional.gerenciamento != null)
                AtualizaGerenciamentoTransmissao((EAcaoArtNacional)artNacional.gerenciamento.acao);
        }

        public void AtualizaGerenciamentoTransmissao(EAcaoArtNacional acaoArtNacional)
        {
            switch (acaoArtNacional)
            {
                case EAcaoArtNacional.Anulação:
                    if (!DataTransmissaoAnulacao.HasValue)
                        DataTransmissaoAnulacao = Now;
                    break;
                case EAcaoArtNacional.Baixa:
                    if (!DataTransmissaoBaixa.HasValue)
                        DataTransmissaoBaixa = Now;
                    break;
                case EAcaoArtNacional.Cancelamento:
                    if (!DataTransmissaoCancelamento.HasValue)
                        DataTransmissaoCancelamento = Now;
                    break;
            }
        }

        public string ObterCpfCnpjContratante()
        {
            return TipoArtValorID == ETipoArt.OBRA_SERVIÇO || TipoArtValorID == ETipoArt.CARGO__FUNÇÃO ? Contratantes.Any() ? Contratantes.First().CpfCnpjContratante : string.Empty
                : Contratantes.Count > 1 ? "Vários" : Contratantes.Any() ? Contratantes.First().CpfCnpjContratante : string.Empty;
        }

        public string ObterNumeroArtSubstituida()
        {
            return ArtSubstituidaID.HasValue ? ArtSubstituida.Numero : NumeroArtSubstituida;
        }

        public string ObterNumeroArtSubstituta()
        {
            return ArtsSubstitutas.LastOrDefault(x => !x.Excluido)?.NumeroArtFormatado;
        }

        public IEnumerable<AtividadeTecnicaArt> ObterAtividadesCalculaCub()
        {
            return AtividadesTecnicas.Where(x => x.DeveCalcularCub && x.CubAtividadeTipoObraServicoArt.SituacaoValorID == ESituacaoCubAtividadeTipoObraServicoArt.ATIVO);
        }

        public void VerificaSePodeImprimirDocumentos(UsuarioLogado usuarioLogado)
        {
            VerificaSeUsuarioPodeVisualizarArt(usuarioLogado);

            if (!new[] { ESituacaoART.ATIVA, ESituacaoART.BAIXADA, ESituacaoART.CONCLUÍDA }.Contains(SituacaoValorID))
            {
                AdicionarMensagem($"ART não pode ser impressa pois está {SituacaoValorID.Descricao()}!", ETipoMensagem.INFORMATIVO);
                EhValido = false;
            }
            else if (!EhAposteriori && SituacaoValorID == ESituacaoART.CONCLUÍDA && TituloFinanceiro != null && TituloFinanceiro.Guias.Any() && TituloFinanceiro.Guias.First().DataVencimento < Today)
            {
                AdicionarMensagem("ART não pode ser impressa pois se passaram os 10 dias de validade e não foi identificado o pagamento da mesma!", ETipoMensagem.INFORMATIVO);
                EhValido = false;
            }
        }

        public EnderecoArt EnderecoDaObra()
        {
            if (TipoArtValorID == 0) return null;

            switch (TipoArtValorID)
            {
                case ETipoArt.OBRA_SERVIÇO:
                    return Contratantes.Any() ? Contratantes.First().ObraServicoArt.Enderecos.FirstOrDefault() : null;

                case ETipoArt.MULTIPLA_MENSAL:
                case ETipoArt.CARGO__FUNÇÃO:
                    return Contratantes.Any() ? Contratantes.First().EnderecoArt : null;
            }

            return null;
        }

        public List<EnderecoArt> EnderecosDaObra()
        {
            var enderecos = new List<EnderecoArt>();

            switch (TipoArtValorID)
            {
                case ETipoArt.OBRA_SERVIÇO:
                    if (Contratantes.Any(c => c.ObraServicoArt != null)) enderecos.AddRange(Contratantes.First().ObraServicoArt.Enderecos.ToList());
                    break;
                case ETipoArt.MULTIPLA_MENSAL:
                case ETipoArt.CARGO__FUNÇÃO:
                    if (Contratantes.Any()) Contratantes.ToList().ForEach(c => { enderecos.Add(c.EnderecoArt); });
                    break;
            }

            return enderecos;
        }

        public Art Clone()
        {
            return new Art
            {
                AtividadesTecnicas = ObterCloneAtividadesTecnicas(),
                Decreto5296 = Decreto5296,
                EmpresaContratadaID = EmpresaContratadaID,
                EntidadeClasseID = EntidadeClasseID,
                Lei9307 = Lei9307,
                ProfissionalID = ProfissionalID,
                PossuiContratosSubEmpreitada = PossuiContratosSubEmpreitada,
                Observacao = Observacao,
                Titulos = Titulos.Select(t => t.Clone()).ToList(),
                TipoArtValorID = TipoArtValorID,
                TipoParticipacaoTecnicaValorID = TipoParticipacaoTecnicaValorID,
                TipoVinculoParticipacaoTecnicaValorID = TipoVinculoParticipacaoTecnicaValorID,
                ArtVinculadaID = ArtVinculadaID,
                NumeroArtVinculada = NumeroArtVinculada,
                Contratantes = Contratantes.Select(c => c.Clone()).ToList(),
                CnpjEmpresaContratada = CnpjEmpresaContratada,
                NumeroVistoEmpresaContratada = NumeroVistoEmpresaContratada,
                NumeroRegistroEmpresaContratada = NumeroRegistroEmpresaContratada,
                RazaoSocialEmpresaContratada = RazaoSocialEmpresaContratada,
                NomeEmpresaContratada = NomeEmpresaContratada,
                CnpjEntidadeClasse = CnpjEntidadeClasse,
                NomeEntidadeClasse = NomeEntidadeClasse,
                RazaoSocialEntidadeClasse = RazaoSocialEntidadeClasse,
                SubstituicaoDoSistemaLegado = SubstituicaoDoSistemaLegado,
                SituacaoValorID = ESituacaoART.PENDENTE,
                DataCadastro = Now
            };
        }

        private List<AtividadeTecnicaArt> ObterCloneAtividadesTecnicas()
        {
            return AtividadesTecnicas.Where(x => x.AtividadePossuiDeXParaOuCodigoCONFEA()).Select(atividade => atividade.Clone()).ToList();
        }

        public void VerificaSePertenceAoProfissional(int profissionalID)
        {
            if (ProfissionalID == profissionalID) return;

            AdicionarQuebraDeRegra($"A ART nº {NumeroArtFormatado} não pertence ao profissional!");
        }

        public bool EstaComASituacao(ESituacaoART situacao)
        {
            if (SituacaoValorID == situacao) return true;

            AdicionarQuebraDeRegra($"A ART nº {NumeroArtFormatado} não está {situacao.Descricao()}!");
            return EhValido;
        }

        public void Cancelar(int usuarioID, EMotivosCancelamentoART motivoCancelamentoValorID)
        {
            AtualizarSituacao(ESituacaoART.CANCELADA, usuarioID);
            UsuarioCancelamentoID = usuarioID;
            DataCancelamento = Now;
            MotivoCancelamentoValorID = motivoCancelamentoValorID;
        }

        public void Excluir(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeExcluir(usuarioLogado);
            if (!EhValido) return;

            if (TituloFinanceiro != null)
            {
                TituloFinanceiro.Cancelar(usuarioLogado.UsuarioID);
                if (!TituloFinanceiro.EhValido)
                {
                    AdicionarQuebrasDeRegra(TituloFinanceiro.ObterMensagens());
                    return;
                }
            }

            Excluido = true;
            DataExclusao = Now;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioLogado.UsuarioID);

            if (!ArtSubstituidaID.HasValue) return;

            ArtSubstituida.AtualizarSituacao(ESituacaoART.ATIVA, usuarioLogado.UsuarioID);
        }

        internal void DebitarSaldoRA(int usuarioID)
        {
            VerificaSePermiteEmissaoDeRA();

            if (!EhValido) return;

            SaldoRA--;

            VerificaSeSaldoRaNaoEhNegativo();

            if (!EhValido) return;

            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        internal void CreditarSaldoRA(int usuarioID)
        {
            VerificaSePermiteEstornoDeRA();

            if (!EhValido) return;

            SaldoRA++;

            VerificaSeSaldoRaEhMaiorQueQuantidadeMaxima();

            if (!EhValido) return;

            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        internal void VerificaSeSaldoRaNaoEhNegativo()
        {
            if (SaldoRA < 0)
                AdicionarQuebraDeRegra($"O saldo ({SaldoRA}) para emissão de Receita Agronômica não pode ser negativo!");
        }

        internal void VerificaSeSaldoRaEhMaiorQueQuantidadeMaxima()
        {
            if (SaldoRA > QtdMaximaRA)
                AdicionarQuebraDeRegra($"O saldo ({SaldoRA}) para emissão de Receita Agronômica não pode ser maior que {QtdMaximaRA}!");
        }

        internal void VerificaSePermiteEmissaoDeRA()
        {
            if (PermiteEmissaoRA()) return;

            AdicionarQuebraDeRegra("Art não possui saldo válido para emissão de Receita Agronômica!");
        }

        internal void VerificaSePermiteEstornoDeRA()
        {
            if (PermiteEstornoRA()) return;

            AdicionarQuebraDeRegra("ART não está válida para o estorno de saldo de Receita Agronômica!");
        }

        internal bool PermiteEmissaoRA()
        {
            return SituacaoValorID == ESituacaoART.ATIVA && SaldoRA > 0 && DataValidadeSaldoRA >= Today;
        }

        internal bool PermiteEstornoRA()
        {
            return SituacaoValorID == ESituacaoART.ATIVA && QtdMaximaRA.HasValue && DataValidadeSaldoRA >= Today;
        }

        public bool PermiteCancelamento()
        {
            return SituacaoValorID == ESituacaoART.ATIVA;
        }

        public bool UsuarioPodeVisualizarArt(UsuarioLogado usuario)
        {
            return usuario.EhFuncionarioDoCrea || ProfissionalID == usuario.PessoaID ||  EmpresaContratadaID.HasValue && EmpresaContratadaID == usuario.PessoaJuridicaID;
        }

        public void ValidarValorDoContratoCub(ReferenciaCalculoCub referencia)
        {
            if (TipoArtValorID != ETipoArt.OBRA_SERVIÇO) return;

            if (!Contratantes.Any() || Contratantes.Any(x => x.ObraServicoArt == null) || Contratantes.Any(x => x.ObraServicoArt.ConvenioID.HasValue)) return;

            var atividades = ObterAtividadesCalculaCub();
            if (atividades == null || referencia == null) return;

            var valorContrato = Contratantes.First().ObraServicoArt.CustoObraValorContrato;
            if (!referencia.ValorContratoEstaAbaixoDoValorMinimo(valorContrato)) return;

            if (atividades.All(x => x.ValidarCalculoCub(referencia, valorContrato))) return;

            AdicionarQuebraDeRegra("Sr. Profissional: Conforme artigo 54 da Lei 4.591/64, o Valor de Contrato ou Custo Total da Obra não corresponde ao CUSTO UNITÁRIO BÁSICO DA CONSTRUÇÃO (CUB/m²) referente à quantidade de Metros Quadrados informados!");
        }

        public bool PodeSolicitarRegistroAposteriori()
        {
            if (!EhAposteriori)
                AdicionarQuebraDeRegra("Esta ART não foi classificada como a posteriori!");

            if (SituacaoValorID != ESituacaoART.CONCLUÍDA)
                AdicionarQuebraDeRegra("Só é permitido solicitar registro de ART a posteriori para ART com a situação concluída!");

            if (Excluido)
                AdicionarQuebraDeRegra("Esta ART já foi excluida pelo profissional!");

            return EhValido;
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public bool DevePorEmAnaliseASubstituicao()
        {
            //Se ja foi substituída mais de uma vez
            if (ArtSubstituida.NumeroSubstituicoes.HasValue || ArtSubstituida.ArtSubstituidaID.HasValue) return true;

            //Verifica nome e cpf/cnpj
            if (new[] { ETipoArt.OBRA_SERVIÇO, ETipoArt.CARGO__FUNÇÃO }.Contains(TipoArtValorID) && (ArtSubstituida.NomeContratante != NomeContratante || ArtSubstituida.ObterCpfCnpjContratante() != ObterCpfCnpjContratante() || HouveAlteracaoEnderecoObra(ArtSubstituida.EnderecosDaObra())))
                return true;

            if (TipoArtValorID == ETipoArt.MULTIPLA_MENSAL && Contratantes.Where(c => c.ContratanteSubstituido != null).Any(c => !c.GetHashcode(c.ContratanteSubstituido)))
                return true;

            if(ArtSubstituida.EmpresaContratadaID != EmpresaContratadaID) return true;

            return false;
        }

        public override string ToString()
        {
            return $"{NumeroArtFormatado} - {TipoArtValorID.Descricao()} - {Profissional}";
        }

        public void AtribuirNumeroDeSubstituicoes()
        {
            var numeroSubstituicoes = 0;

            if (ArtSubstituida != null)
            {
                var art = ArtSubstituida;
                while (art != null)
                {
                    numeroSubstituicoes++;

                    if (art.ArtSubstituida == null && !string.IsNullOrWhiteSpace(art.NumeroArtSubstituida))
                        numeroSubstituicoes++;

                    art = art.ArtSubstituida;
                }
            }

            NumeroSubstituicoes = numeroSubstituicoes;
        }

        public decimal ObterValorContrato()
        {
            switch (TipoArtValorID)
            {
                case ETipoArt.CARGO__FUNÇÃO:
                    return 0;
                case ETipoArt.OBRA_SERVIÇO:
                    return Contratantes.First()?.ObraServicoArt?.CustoObraValorContrato ?? 0;
            }

            return Contratantes.Sum(c => c.ObraServicoArtMultiplaMensal.ValorContrato);
        }

        public void AtribuirValorArtIndividualNaMultiplaMensal(List<ValorIndividual> valoresIndividuais)
        {
            if (TipoArtValorID != ETipoArt.MULTIPLA_MENSAL) return;

            var ordem = 1;
            foreach (var con in Contratantes.OrderBy(x => x.NomeContratante))
            {
                con.ObraServicoArtMultiplaMensal.ValorArtIndividual = valoresIndividuais.First(x => x.ContratanteArtID == con.ContratanteArtID).Valor;
                con.Ordem = ordem;
                ordem++;
            }
        }

        public bool DeveCalcularDiferenca()
        {
            if (TipoArtValorID != ETipoArt.OBRA_SERVIÇO) return false;

            return FaixaPagamento > ArtSubstituida.ObterMaiorFaixaDePagamento();
        }

        public decimal ObterValorTotalArt(Art art)
        {
            var valorTotalArt = new decimal(0);

            var artSubstituida = art.ArtSubstituida;
            while (artSubstituida != null)
            {
                var valorBoleto = artSubstituida.TituloFinanceiro?.Guias.Sum(g => g.Boleto.Valor) ?? 0;
                if (valorBoleto > 0) valorTotalArt += valorBoleto;

                if (artSubstituida.ArtSubstituida == null && !string.IsNullOrWhiteSpace(artSubstituida.NumeroArtSubstituida))
                    valorTotalArt += artSubstituida.ValorPrimeiraSubstituicaoLegado ?? 0;

                artSubstituida = artSubstituida.ArtSubstituida;
            }

            return valorTotalArt;
        }

        public void AtribuirSituacaoAtivaParaFinanceiro(int usuarioID)
        {
            AtribuirSituacaoAtivaParaFinanceiro(usuarioID, null);
        }

        public void AtribuirSituacaoAtivaParaFinanceiro(int usuarioID, List<ConfiguracaoModulo> configuracoes)
        {
            if (TituloFinanceiro == null || TituloFinanceiro.Saldo <= 0)
                Ativar(usuarioID, configuracoes);
            else
                AtualizarSituacao(ESituacaoART.CONCLUÍDA, usuarioID);
        }

        public DateTime ObterDataRegistro()
        {
            if (TituloFinanceiro == null) return DataConclusao ?? MinValue;

            return TituloFinanceiro.ObterUltimaDataCreditoArquivoDeRetorno() ?? DataConclusao ?? MinValue;
        }

        public void VerificaSePodeSerInclusaNaCAT(int profissionalPessoaID)
        {

            VerificaSeEstaComSituacao(ESituacaoART.BAIXADA);
            VerificaSePertenceAoProfissional(profissionalPessoaID);
        }

        public string ObterFormaDeRegistroDaART()
        {
            return ArtComplementarID.HasValue ? "Complementar" : ArtSubstituidaID.HasValue ? "Substituição" : ArtVinculadaID.HasValue ? "Vinculada" : "Inicial";
        }

        public Art ObterPrimeiraArt(Art art)
        {
            if (!art.EhSubstituicao || art.EhSubstituicaoLegado) return art;

            return ObterPrimeiraArt(art.ArtSubstituida);
        }

        public bool ComplementarDeveGerarFinanceiro()
        {
            return (!ArtSubstituidaID.HasValue || ArtSubstituida.ObterMaiorFaixaDePagamento() == 0)
                && (AtividadesTecnicas.Any()
                    || Observacao != ArtComplementar.Observacao
                    || Contratantes.First().ObraServicoArt.NumeroContrato != ArtComplementar.Contratantes.First().ObraServicoArt.NumeroContrato
                    || Contratantes.First().ObraServicoArt.CustoObraValorContrato != ArtComplementar.Contratantes.First().ObraServicoArt.CustoObraValorContrato);
        }

        public void Ativar(int usuarioID)
        {
            if (!new[] {ESituacaoART.PENDENTE,  ESituacaoART.CONCLUÍDA,ESituacaoART.AGUARDANDO_APROVAÇÃO,ESituacaoART.EM_ANÁLISE}.Contains(SituacaoValorID)) return;

            Excluido = false;
            DataBaixa = null;
            DataCancelamento = null;
            MotivoCancelamentoValorID = null;
            UsuarioCancelamentoID = null;
            AtualizarSituacao(ESituacaoART.ATIVA, usuarioID);
            AtualizarArtQuadroTecnico();
        }

        public void Ativar(int usuarioID, List<ConfiguracaoModulo> configuracoes)
        {
            Ativar(usuarioID);
            GerarSaldoRA(configuracoes, usuarioID);
        }

        public void ValidarParaFinalizar()
        {
            if (TipoArtValorID != ETipoArt.CARGO__FUNÇÃO && !TipoParticipacaoTecnicaValorID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo de participação técnica!");

            VerificaSePossuiContratanteInformado();
            if (!EhValido) return;

            foreach (var contratante in Contratantes)
            {
                if (contratante.ValidarParaFinalizar()) continue;

                AdicionarQuebraDeRegra($"{contratante.NomeContratante}");
                AdicionarQuebrasDeRegra(contratante.ObterMensagens());
            }

            if (TipoArtValorID == ETipoArt.MULTIPLA_MENSAL && Contratantes.Any(x => x.PossuiConvenioParaEmpresaContratada()) && Contratantes.Any(x => x.ObraServicoArtMultiplaMensal.ConvenioID != Contratantes.First().ObraServicoArtMultiplaMensal.ConvenioID))
                AdicionarQuebraDeRegra("Todos os contratos da ART devem possuir o mesmo convênio!");
        }

        public void VerificaSePossuiAtividadeTecnicaComUnidadeDiferenteDe(EUnidadeAtividadeArt unidadeAtividadeArt)
        {
            if (AtividadesTecnicas.All(a => a.UnidadeMedidaAtividadeArtID == (int)EUnidadeAtividadeArt.HORA____________DIA)
            || AtividadesTecnicas.All(a => a.UnidadeMedidaAtividadeArtID == (int)EUnidadeAtividadeArt.hora_por_dia)) return;

            AdicionarQuebraDeRegra($"A ART de Cargo/Função com o N° {Numero}, possui atividades com a unidade diferente de HORA/DIA! Por favor entre em contato com o CREA-MS para corrigir a sua ART!");
        }

        public int ObterBoletoIDParaImpressao()
        {
            return TituloFinanceiro?.GuiasAtivas.LastOrDefault()?.BoletoID ?? 0;
        }

        public void AtualizarSituacao(ESituacaoART situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        public void AtribuirDataAtualizacaoUsuarioAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        public void ConfigurarCamposConclusao(string numero, int usuarioID)
        {
            Numero = numero;
            DataConclusao = Now;
            Excluido = false;
            ConfigurarCamposProfissional();
            ConfigurarCamposEntidadeClasse();
            ConfigurarCamposEmpresaContratada();
            ConfirmarEmissaoOuSalvarRascunho(usuarioID);
        }

        public ContratanteArt ObterContratantePorID(int contratanteArtID)
        {
            return Contratantes.FirstOrDefault(c => c.ContratanteArtID == contratanteArtID);
        }

        internal ETipoCriterioCobranca? ObterTipoCriterioParaGerarFinanceiro()
        {
            switch (TipoArtValorID)
            {
                case ETipoArt.OBRA_SERVIÇO:
                    switch (TipoParticipacaoTecnicaValorID)
                    {
                        case ETipoParticipacaoTecnica.INDIVIDUAL:
                            return ETipoCriterioCobranca.ART_Obra_ou_Serviço;

                        case ETipoParticipacaoTecnica.COAUTOR:
                            return ETipoCriterioCobranca.ART_Coautoria;

                        case ETipoParticipacaoTecnica.COAUTORIA_VINCULADA:
                        case ETipoParticipacaoTecnica.CORRESPONSABILIDADE_VINCULADA:
                        case ETipoParticipacaoTecnica.EQUIPE_VINCULADA:
                            return ETipoCriterioCobranca.ART_Vinculada;

                        case ETipoParticipacaoTecnica.CORRESPONSABILIDADE:
                            return ETipoCriterioCobranca.ART_Corresponsabilidade;
                        case ETipoParticipacaoTecnica.EQUIPE:
                            return ETipoCriterioCobranca.ART_Equipe;
                        default:
                            return null;
                    }
                case ETipoArt.CARGO__FUNÇÃO:
                    return ETipoCriterioCobranca.ART_Cargo_ou_Função;
                case ETipoArt.MULTIPLA_MENSAL:
                    return ETipoCriterioCobranca.ART_Obra_ou_Serviço_de_Rotina_Por_Contrato;
            }

            return null;
        }

        internal bool EmpresaContratadaEhOrgaoGovernamental(PessoaJuridica pessoaJuridicaContratante)
        {
            var empresaContratadaEhOrgaoGovernamental = false;
            switch (TipoArtValorID)
            {
                case ETipoArt.CARGO__FUNÇÃO:
                    empresaContratadaEhOrgaoGovernamental = pessoaJuridicaContratante?.EmpresaEhOrgaoGovernamental ?? new[] { ETipoVinculo.EMPREGADO_PÚBLICO, ETipoVinculo.SERVIDOR_PÚBLICO }.Contains(Contratantes.FirstOrDefault()?.VinculoContratual?.TipoVinculoValorID ?? 0);
                    break;
                case ETipoArt.OBRA_SERVIÇO:
                case ETipoArt.MULTIPLA_MENSAL:
                    empresaContratadaEhOrgaoGovernamental = EmpresaContratada?.EmpresaEhOrgaoGovernamental ?? false;
                    break;
            }

            return empresaContratadaEhOrgaoGovernamental;
        }

        internal bool TipoCriterioParaGerarFinanceiroGeraPelaFaixa()
        {
            var tipoCriterioCobrancaID = ObterTipoCriterioParaGerarFinanceiro();

            return tipoCriterioCobrancaID.HasValue && new[]
            {
                ETipoCriterioCobranca.ART_Obra_ou_Serviço,
                ETipoCriterioCobranca.ART_Obra_ou_Serviço_de_Rotina_Por_Contrato,
                ETipoCriterioCobranca.ART_Equipe,
                ETipoCriterioCobranca.ART_Coautoria,
                ETipoCriterioCobranca.ART_Corresponsabilidade
            }.Contains(tipoCriterioCobrancaID.Value);
        }

        internal Pessoa ObterPagador(PessoaJuridica contratante)
        {
            var pagador = TipoArtValorID == ETipoArt.CARGO__FUNÇÃO && contratante != null ? contratante : EmpresaContratadaID.HasValue ? EmpresaContratada as Pessoa : Profissional;
            if (pagador.PossuiEnderecoCorrespondenciaAtivo()) return pagador;

            var nomeOuRazao = pagador is PessoaJuridica pessoaJuridica ? pessoaJuridica.RazaoSocial : pagador.Nome;
            AdicionarQuebraDeRegra($"O pagador {nomeOuRazao} deve possuir pelo menos um endereço do tipo correspondência ativo!");
            return null;
        }

        internal void ConfigurarCamposProfissional()
        {
            CpfProfissional = Profissional?.Cpf;
            NomeProfissional = Profissional?.Nome;
            RnpProfissional = Profissional?.RegistroNacionalProfissional;
            NumeroRegistroProfissional = !string.IsNullOrEmpty(Profissional?.NumeroRegistro) ? $"{Profissional.UFRegistroID.Descricao()}{Profissional?.NumeroRegistro}" : null;
            NumeroVistoProfissional = Profissional?.NumeroVisto;

            ConfigurarTitulosProfissionais();
        }

        private void AtualizarArtQuadroTecnico()
        {
            if (SituacaoValorID != ESituacaoART.ATIVA
                || ArtSubstituida == null
                || !ArtSubstituida.QuadrosTecnicos.Any()
                || TipoArtValorID != ETipoArt.CARGO__FUNÇÃO) return;

            foreach (var quadro in ArtSubstituida.QuadrosTecnicos)
                quadro.AtualizarArtSustituida();
        }
        private void VerificaSePodeExcluir(UsuarioLogado usuarioLogado)
        {
            if (ProfissionalID != usuarioLogado.PessoaID)
            {
                AdicionarQuebraDeRegra($"ART {Numero} pertence a outro profissional!");
                return;
            }

            if (PodeExcluir) return;

            AdicionarQuebraDeRegra($"ART {Numero} está {SituacaoValorID.Descricao() } portanto não pode ser excluida!");
        }
        private int ObterMaiorFaixaDePagamento()
        {
            var faixaPagamento = FaixaPagamento ?? 0;

            if (ArtSubstituida == null) return faixaPagamento;

            var art = ArtSubstituida;
            while (art != null)
            {
                if (art.FaixaPagamento.HasValue && faixaPagamento < art.FaixaPagamento) faixaPagamento = art.FaixaPagamento.Value;

                art = art.ArtSubstituida;
            }

            return faixaPagamento;
        }
        private bool HouveAlteracaoEnderecoObra(List<EnderecoArt> enderecosArtSubstituicao)
        {
            var enderecosOriginal = EnderecosDaObra();

            if (enderecosOriginal.Count != enderecosArtSubstituicao.Count) return true;

            foreach (var novoEndereco in enderecosArtSubstituicao)
                if (!enderecosOriginal.Any(e => e.GetHashcode(novoEndereco))) return true;

            return false;
        }
        private void ConfigurarCamposEmpresaContratada()
        {
            if (!EmpresaContratadaID.HasValue) return;

            CnpjEmpresaContratada = EmpresaContratada?.CpfCnpj;
            NomeEmpresaContratada = EmpresaContratada?.Nome;
            RazaoSocialEmpresaContratada = EmpresaContratada?.RazaoSocial;
            NumeroRegistroEmpresaContratada = EmpresaContratada?.NumeroRegistro;
            NumeroVistoEmpresaContratada = EmpresaContratada?.NumeroVisto;
        }
        private void ConfigurarTitulosProfissionais()
        {
            foreach (var tituloProfissional in Profissional.TitulosValidos.Where(x => Titulos.All(t => t.ProfissionalTituloID != x.ProfissionalTituloID)))
            {
                Titulos.Add(new TituloProfissionalArt { ProfissionalTituloID = tituloProfissional.ProfissionalTituloID });
            }

            foreach (var tituloProfissionalArt in Titulos.Where(x => !Profissional.TitulosValidos.Any(tv => tv.ProfissionalTituloID == x.ProfissionalTituloID)))
            {
                tituloProfissionalArt.Excluir = true;
            }
        }
    }
}