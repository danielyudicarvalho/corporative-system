namespace Domain.Logic.Entities.Atendimento
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Cadastro.PJ;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Art;
    using ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
    using System.Linq;
    using static System.DateTime;

    public partial class Solicitacao : BaseEntity
    {
        public int LimiteQuantidadeArtBaixa => 10;       

        public int SolicitacaoID { get; set; }
        public int ServicoID { get; set; }
        public int PessoaID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public ESituacaoSolicitacao SituacaoValorID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public long? ProtocoloID { get; set; }
        public ETipoEntregaDocumento? TipoEntregaDocumentoValorID { get; set; }
        public int? MunicipioID { get; set; }
        public bool? ComRegistroAtestado { get; set; }
        public bool? ComBaixaArt { get; set; }
        public EMotivosCancelamentoART? MotivoCancelamentoArtValorID { get; set; }
        public string JustificativaExcepcionalidade { get; set; }
        public int? PessoaJuridicaExcepcionalidadeID { get; set; }

        public bool DeclaracaoObrigatoria { get; set; }

        public int? MensagemPadraoID { get; set; }

        public int? UsuarioDeclaracaoID { get; set; }

        public DateTime? DataDeclaracao { get; set; }


        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Servico Servico { get; set; }
        public virtual Pessoa Pessoa { get; set; }
        public virtual Protocolo Protocolo { get; set; }
        public virtual Municipio Municipio { get; set; }
        public virtual SolicitacaoMotivo SolicitacaoMotivo { get; set; }
        public virtual SolicitacaoPessoaJuridica SolicitacaoPessoaJuridica { get; set; }
        public virtual Processo Processo { get; set; }
        public virtual PessoaJuridica PessoaJuridicaExcepcionalidade { get; set; }

        public virtual ICollection<SolicitacaoItem> Itens { get; set; } = new List<SolicitacaoItem>();
        public virtual ICollection<SolicitacaoSituacao> Situacoes { get; set; } = new List<SolicitacaoSituacao>();
        public virtual ICollection<Titulo> Titulos { get; set; } = new List<Titulo>();
        public virtual ICollection<SolicitacaoItemRegistro> Registros { get; set; } = new List<SolicitacaoItemRegistro>();
        public virtual ICollection<SolicitacaoItemArt> Arts { get; set; } = new List<SolicitacaoItemArt>();
        public virtual ICollection<SolicitacaoPFExclusaoResponsabilidade> ResponsabilidadesTecnicasExclusao { get; set; } = new List<SolicitacaoPFExclusaoResponsabilidade>();

        public string NumeroProtocoloFormatado => Protocolo?.ProtocoloFormatado;
        public IEnumerable<SolicitacaoItemRegistro> RegistrosAtivos => Registros.Where(x => x.SituacaoValorID == ESituacao.ATIVO);
        public IEnumerable<SolicitacaoPFExclusaoResponsabilidade> ResponsabilidadesTecnicasExclusaoAtivas => ResponsabilidadesTecnicasExclusao.Where(x => x.SituacaoValorID == ESituacaoSolicitacaoPFExclusaoResponsabilidade.ATIVO);
        public IEnumerable<Titulo> TitulosComSituacao(ESituacaoTitulo situacaoTituloValorID) => Titulos.Where(x => x.SituacaoValorID == situacaoTituloValorID);
        public IEnumerable<SolicitacaoItem> ItensConferencia => Itens.Where(i => !new[] { ESituacao.SUBSTITUÍDO, ESituacao.CANCELADO }.Contains(i.SituacaoValorID));
        public IEnumerable<SolicitacaoItem> ItensComSituacao(ESituacao situacao) => Itens.Where(i => i.SituacaoValorID == situacao);
        public bool PodeReceberDocumentacao => ProtocoloID.HasValue && ItensConferencia.Any() && new[] { ESituacaoSolicitacao.AGUARDANDO_DOCUMENTAÇÃO, ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO }.Contains(SituacaoValorID) && !new[] { ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO, ESituacaoSolicitacao.DOCUMENTAÇÃO_RECEBIDA }.Contains(Situacoes.Last().SituacaoValorID);
        public bool PodeConferirDocumentacao => ProtocoloID.HasValue && (ItensConferencia.Any() && SituacaoValorID == ESituacaoSolicitacao.DOCUMENTAÇÃO_RECEBIDA || Situacoes.Last().SituacaoValorID == ESituacaoSolicitacao.DOCUMENTAÇÃO_RECEBIDA && SituacaoValorID == ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO);
        public bool PodeReenviarDocumentacao => SituacaoValorID == ESituacaoSolicitacao.DOCUMENTO_NÃO_CONFERE || Situacoes.Any() && Situacoes.Last().SituacaoValorID == ESituacaoSolicitacao.DOCUMENTO_NÃO_CONFERE;
        public bool PodeVisualizar => SituacaoValorID != ESituacaoSolicitacao.PENDENTE && SituacaoValorID != ESituacaoSolicitacao.CANCELADO;
        public string SituacaoDescricao => SituacaoValorID == ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO ? $"{SituacaoValorID.Descricao().FormatarNomeEnum()} / {Situacoes.LastOrDefault(x => x.SituacaoValorID != ESituacaoSolicitacao.PAGO || x.SituacaoValorID != ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO)?.SituacaoValorID.Descricao().FormatarNomeEnum()}"
            : SituacaoValorID.Descricao().FormatarNomeEnum();
        public bool ConversaoVistoParaRegistro { get; set; }
        public bool? VincularResponsaveisSolicitacao { get; set; }

        public bool PodeEmitirBoleto => !new[] { ESituacaoSolicitacao.PENDENTE, ESituacaoSolicitacao.CANCELADO }.Contains(SituacaoValorID) && Servico != null && Servico.ServicosCriterioCobranca.Any(u => !u.GerarNoDeferimento && u.CriterioCobranca.Valor != 0) && Titulos.All(x => x.SituacaoValorID != ESituacaoTitulo.ATIVO);

        public string ObterUltimaSituacaoParaEnviarEmailOuNotificacao()
        {
            return Situacoes.Last()?.ObterParaEnviarEmailOuNotificacao();
        }

        public DateTime? ObterDataConclusaoSolicitacaoAguardandoPagamento()
        {
            return Situacoes.FirstOrDefault(ss => ss.SituacaoValorID == ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO)?.DataCadastro;
        }

        public ETipoFormacaoCriterio ObterTipoFormacaoCriterio()
        {
            return RegistrosAtivos.Any(x => x.TituloProfissional.NivelFormacaoID != ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO) ? ETipoFormacaoCriterio.GRADUAÇÃO : ETipoFormacaoCriterio.TÉCNICO_DE_NÍVEL_MÉDIO;
        }

        public override bool EstadoValido()
        {
            if (ServicoID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Serviço!");

            if (PessoaID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Solicitante!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            return EhValido;
        }

        public void AdicionarExclusaoDeResponsabilidadeTecnica(SolicitacaoPFExclusaoResponsabilidade exclusaoResponsabilidade)
        {
            if (!exclusaoResponsabilidade.EstadoValido()) 
            {
                AdicionarQuebrasDeRegra(exclusaoResponsabilidade.ObterMensagens());
                return;
            }
            
            VerificaSeJaPossuiItemDeExclusaoDeResponsabilidadeTecnica();

            if(!EhValido) return;

            ResponsabilidadesTecnicasExclusao.Add(exclusaoResponsabilidade);
        }


        private void VerificaSeJaPossuiItemDeExclusaoDeResponsabilidadeTecnica() 
        {
            if (ResponsabilidadesTecnicasExclusaoAtivas.Any())
                AdicionarQuebraDeRegra("Não é permitido solicitar a exclusão de responsabilidade técnica para mais de uma empresa na mesma solicitação!");
        }

        public void VerificaSePossuiMaisDeUmItemDeExclusaoDeResponsabilidadeTecnica()
        {
            if (ResponsabilidadesTecnicasExclusaoAtivas.Count() > 1)
                AdicionarQuebraDeRegra("Não é permitido solicitar a exclusão de responsabilidade técnica para mais de uma empresa na mesma solicitação!");
        }

        public void RemoverArt(string numero)
        {
            var art = Arts.FirstOrDefault(x => x.NumeroArt == numero);

            if (art == null)
            {
                AdicionarQuebraDeRegra($"Art {numero} não encontrada!");
                return;
            }
            if (!Arts.Remove(art))
                AdicionarQuebraDeRegra($"Não foi possivel remover a Art {numero}!");
        }
        public void AdicionarArt(SolicitacaoItemArt art)
        {
            ValidarQuantidadeDeArtsParaBaixa(1);
            VerificaSeArtJaFoiAdicionada(art.NumeroArt);
            if (!EhValido) return;
            if (art.EstadoValido())
                Arts.Add(art);
            else
                AdicionarQuebrasDeRegra(art.ObterMensagens());
        }
        public void ValidarQuantidadeDeArtsParaBaixa()
        {
            ValidarQuantidadeDeArtsParaBaixa(0);
        }

        public void ValidarQuantidadeDeArtsParaBaixa(int quantidade)
        {
            if (ServicoID != EServicoPF.Baixa_de_ART.ToInt32() || Arts.Count + quantidade <= LimiteQuantidadeArtBaixa) return;

            AdicionarQuebraDeRegra($"A quantidade de arts para solicitação de baixa não pode ultrapassar {LimiteQuantidadeArtBaixa}!");
        }

        public void VerificaSeArtJaFoiAdicionada(string numero)
        {
            if (Arts.Any(x => x.NumeroArt == numero))
                AdicionarQuebraDeRegra($"A ART N° {numero} já foi adicionada!");
        }

        public void VerificaSePossuiArtInformada()
        {
            if (Arts.Any()) return;

            AdicionarQuebraDeRegra("Nenhuma ART foi adicionada!");
        }

        public void EmissaoCAO() 
        {
            VerificaSePodeEmitirCAO();

            if(!EhValido)  return;

            SolicitacaoPessoaJuridica.QuantidadeArt = Arts.Count;
            
        }

        public void VerificaSePodeEmitirCAO() 
        {
            if (ServicoID != EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO.ToInt16())
                AdicionarQuebraDeRegra($"O serviço {Servico?.Descricao} não permite a emissão de {EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO.Descricao()}!");

            VerificaSePossuiArtInformada();

        }

        public void ConfigurarCamposInsercao(int usuarioID)
        {
            SituacaoValorID = ESituacaoSolicitacao.PENDENTE;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public void EstadoValidoFinalizar()
        {
            if (Servico?.SituacaoValorID != ESituacao.ATIVO)
                AdicionarQuebraDeRegra($"O serviço {Servico?.Descricao} não está Ativo!");

            if (ServicoID == (int)EServicoPF.Registro_Definitivo__________Diplomados_no_exterior && !TipoEntregaDocumentoValorID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Forma de Entrega da Documentação!");

            if (TipoEntregaDocumentoValorID == ETipoEntregaDocumento.Apresentar_todos_documentos_originais_em_uma_unidade_do_CREA___MS && !MunicipioID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Unidade para a Entrega da Documentação!");

            if (SolicitacaoMotivo == null && Servico.TemMotivo)
                AdicionarQuebraDeRegra("Obrigatório informar o Motivo!");

            if (DeveSelecionarInspetoriaParaRetiradaDaCarteira() && !MunicipioID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar o Local para a Retirada da Carteira!");

            if (ServicoID == EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO.ToInt32())
            {
                VerificaSePossuiArtInformada();

                if (SolicitacaoPessoaJuridica?.QuantidadeArt != Arts.Count)
                    AdicionarQuebraDeRegra("A quantidade de ART(s) não foi informada!");
            }

        }

        public void AtribuirSituacaoDeAcordoComTitulosFinanceirosParaFinalizar(int usuarioID)
        {
            SituacaoValorID = Titulos.Any() && !SolicitacaoEhDeInterrupcao() ? ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO : ItensComSituacao(ESituacao.ATIVO).Any() ? ESituacaoSolicitacao.AGUARDANDO_DOCUMENTAÇÃO : ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO;
            AdicionarSituacao(new SolicitacaoSituacao(this, usuarioID));
            InformarUsuarioEDataAtualizacao(usuarioID);
        }

        public void Cancelar(int usuarioID) 
        {
            AdicionarSituacao(new SolicitacaoSituacao(ESituacaoSolicitacao.CANCELADO, usuarioID));
            
            if(!EhValido) return;
            
            SituacaoValorID = ESituacaoSolicitacao.CANCELADO;

            InformarUsuarioEDataAtualizacao(usuarioID);
        }

        public void InformarUsuarioEDataAtualizacao(int usuarioID) 
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }

        private void AdicionarSituacao(SolicitacaoSituacao solicitacaoSituacao)
        {            
            if (solicitacaoSituacao.EstadoValido())
            {
                Situacoes.Add(solicitacaoSituacao);
                return;
            }
            
            AdicionarQuebrasDeRegra(solicitacaoSituacao.ObterMensagens());
        }

        public bool DeveValidarResponsaveisTecnicos()
        {
            return new[]
            {
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços,
                EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico,
                EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio
            }.Contains((EServicoPessoaJuridica)ServicoID);
        }

        public bool DeveValidarAnexosResponsaveisTecnicos()
        {
            return new[]
            {
                EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio
            }.Contains((EServicoPessoaJuridica)ServicoID);
        }

        public bool SolicitacaoGeraCertidaoPessoaFisica()
        {
            return new[]
            {
                (int) EServicoPF.Baixa_de_ART_com_Registro_de_Atestado,
                (int) EServicoPF.Registro_de_Atestado

            }.Contains(ServicoID) || ComRegistroAtestado == true;
        }

        public bool SolicitacaoEhDeInterrupcao()
        {
            return new[]
            {
                EServicoPF.Interrupção_de_Registro.ToInt32(),
                EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica.ToInt32()
            }.Contains(ServicoID);
        }

        public void ConfiguarCamposParaFinalizarSolicitacao(Solicitacao solicitacao)
        {
            TipoEntregaDocumentoValorID = solicitacao.TipoEntregaDocumentoValorID;
            MunicipioID = solicitacao.MunicipioID;
            SolicitacaoMotivo = solicitacao.SolicitacaoMotivo;

            DeclaracaoObrigatoria = solicitacao.DeclaracaoObrigatoria;
            UsuarioDeclaracaoID = solicitacao.UsuarioDeclaracaoID;
            MensagemPadraoID = solicitacao.MensagemPadraoID;
            DataDeclaracao = Now;
        }

        public bool DeveSelecionarInspetoriaParaRetiradaDaCarteira()
        {
            return (Servico.ServicosCriterioCobranca.Any(c => ObterTipoCriterioIDsExpedicaoDeCarteiras().Contains(c.CriterioCobrancaID)));
        }

        public void VerificaSePodeCancelar()
        {
            VerificaSePossuiTituloComSaldoZero();
            VerificaSeOProcessoEstaEmPreCadastro();
        }

        internal void VerificaSePossuiTituloComSaldoZero()
        {
            if (TitulosComSituacao(ESituacaoTitulo.ATIVO).Any(t => t.Saldo == 0))
                AdicionarQuebraDeRegra($"A Solicitação {NumeroProtocoloFormatado} NÃO Pode ser cancelada porque POSSUI pagamentos já realizados!");
        }

        internal void VerificaSeOProcessoEstaEmPreCadastro()
        {
            if (Processo == null || Processo.SituacaoValorID != ESituacaoProcessoAtendimento.PRÉ_CADASTRO)
                AdicionarQuebraDeRegra($"A Solicitação {NumeroProtocoloFormatado} NÃO Possui Processo em PRÉ-CADASTRO!");
        }

        public void SolicitacaoPodeSerFinalizadaPorFuncionario(UsuarioLogado usuariologado)
        {
            if ((usuariologado.PessoaID == PessoaID) || usuariologado.PessoaJuridicaID == PessoaID || SolicitacaoPodeSerDeclaradoPorFuncionario(usuariologado))
                return;
            AdicionarQuebraDeRegra("Usuário NÃO Autorizado para Finalizar a Solicitação!");
        }

        private bool SolicitacaoPodeSerDeclaradoPorFuncionario(UsuarioLogado usuariologado)
        {
            return usuariologado.EhFuncionarioDoCrea
                    && UsuarioPertenceAreaAtendimentoRegistro(usuariologado)
                    && ObterServicoIDsQuePodemSerDeclaradosPorFuncionario().Contains(ServicoID);

        }

        private bool UsuarioPertenceAreaAtendimentoRegistro(UsuarioLogado usuariologado)
        {
            return usuariologado.PertenceAhArea(EArea.DEPARTAMENTO_DE_ATENDIMENTO_E_REGISTRO)
                                                            || usuariologado.PertenceAhArea(EArea.ÁREA_DE_ATENDIMENTO)
                                                            || usuariologado.PertenceAhArea(EArea.ÁREA_DE_REGISTRO_E_CADASTRO);
        }

        private List<int> ObterTipoCriterioIDsExpedicaoDeCarteiras()
        {
            return new List<int> { (int)ETipoCriterioCobranca.Expedição_de_2ª_Via_ou_Substituição_de_Carteira_de_Identidade_Profissional,
                                         (int)ETipoCriterioCobranca.Expedição_de_Carteira_de_Identidade_Profissional_,
                                         (int)ETipoCriterioCobranca.Expedição_de_Carteira_de_Identidade_Profissional________Solicitação_Anotação_de_Curso };
        }
        private List<int> ObterServicoIDsQuePodemSerDeclaradosPorFuncionario()
        {
            return new List<int> {  (int)EServicoPF.Desconto_por_Tempo_de_Registro_no_Sistema_Confea__Crea______35_anos_Masculino_e_30_anos_Feminino______,
                                    (int)EServicoPF.Regularização,
                                    (int)EServicoPF.Regularização_de_Título__________Cadastrado_em_outro_Crea,
                                    (int)EServicoPF.Comunicação_de_Falecimento,
                                    (int)EServicoPessoaJuridica.Regularização };
        }

    }
}