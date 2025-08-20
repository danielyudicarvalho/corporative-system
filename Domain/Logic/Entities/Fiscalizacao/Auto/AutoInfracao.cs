namespace Domain.Logic.Entities.Fiscalizacao.Auto
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Commons.Util;
    using Comunicado;
    using ConstantTypes;
    using ConstantTypes.Fiscalizacao;    
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using Entities.Cadastro;
    using Entities.Cadastro.Arquivo;
    using Entities.Cadastro.PF;
    using Entities.Postagem;
    using FichaVisita;
    using Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class AutoInfracao : BaseEntity
    {
        public AutoInfracao() { }

        public AutoInfracao(IrregularidadeAtividadeResponsavelFichaVisita irregularidade, EnderecoFiscalizacao endereco, int usuarioID)
        {
            IrregularidadeAtividadeID = irregularidade.IrregularidadeAtividadeID;
            EnderecoAutuado = endereco;
            EnderecoObraServicoFiscalizacaoID = irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.PossuiEnderecoObraServico ? irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.EnderecosObraServico.First().EnderecoFiscalizacaoID : (int?)null;
            EnderecoPropriedadeRural = irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.EnderecoPropriedadeRural;
            Email = irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.Email;
            CpfCnpj = irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.CpfCnpj;
            NomeAutuado = irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.Nome;
            PessoaAutuadoID = irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.PessoaID;
            EhDoSistema = irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.EhDoSistema;
            SituacaoValorID = ESituacaoAutoInfracao.AGUARDANDO_ASSINATURA;
            SituacaoPostagemValorID = ESituacaoPostagem.NÃO_POSTADO;
            FiscalPessoaID = irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.FiscalPessoaID ?? 0;
            ModalidadeValorID = irregularidade.AtividadeResponsavelFichaVisita.ModalidadeValorID;
            irregularidade.AtividadeResponsavelFichaVisita.AreasModalidade.ToList().ForEach(area => AreasModalidade.Add(new Area { AreaID = area.AreaID }));
            EhGrauMaximo = Convert.ToBoolean(EGrauMulta.Máximo);
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            Numero = Guid.NewGuid();
        }

        public AutoInfracao(ComunicadoFiscalizacao comunicado, int usuarioID)
        {
            IrregularidadeAtividadeID = comunicado.IrregularidadeAtividadeID;
            FiscalPessoaID = comunicado.FichaVisita.FiscalPessoaID ?? 0;
            EhDoSistema = comunicado.EhDoSistema;
            PessoaAutuadoID = comunicado.PessoaID;
            NomeAutuado = comunicado.Nome;
            CpfCnpj = comunicado.CpfCnpj;
            Email = comunicado.Email;
            EnderecoAutuadoFiscalizacaoID = comunicado.EnderecoFiscalizacaoID.Value;
            EnderecoObraServicoFiscalizacaoID = comunicado.FichaVisita.PossuiEnderecoObraServico ? comunicado.FichaVisita.EnderecosObraServico.First().EnderecoFiscalizacaoID : (int?)null;
            EnderecoPropriedadeRural = comunicado.FichaVisita.EnderecoPropriedadeRural;
            SituacaoValorID = ESituacaoAutoInfracao.AGUARDANDO_ASSINATURA;
            SituacaoPostagemValorID = ESituacaoPostagem.NÃO_POSTADO;
            ComunicadoFiscalizacaoID = comunicado.ComunicadoFiscalizacaoID;
            comunicado.AreasModalidade.ToList().ForEach(area => AreasModalidade.Add(new Area { AreaID = area.AreaID }));

            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            Numero = Guid.NewGuid();
        }

        public int AutoInfracaoID { get; set; }
        public int IrregularidadeAtividadeID { get; set; }
        public long ProtocoloID { get; set; }
        public int FiscalPessoaID { get; set; }
        public bool EhDoSistema { get; set; }
        public int? PessoaAutuadoID { get; set; }
        public string NomeAutuado { get; set; }
        public string CpfCnpj { get; set; }
        public string Email { get; set; }
        public int EnderecoAutuadoFiscalizacaoID { get; set; }
        public int? EnderecoObraServicoFiscalizacaoID { get; set; }
        public string EnderecoPropriedadeRural { get; set; }
        public Guid Numero { get; set; }
        public bool EhGrauMaximo { get; set; }
        public ESituacaoAutoInfracao SituacaoValorID { get; set; }
        public ESituacaoPostagem SituacaoPostagemValorID { get; set; }
        public DateTime? DataEnvio { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? AutoInfracaoPaiID { get; set; }
        public int? ControlePostagemAutoInfracaoID { get; set; }
        public int? ComunicadoFiscalizacaoID { get; set; }
        public bool EmailEnviado { get; set; }
        public int? TituloID { get; set; }
        public int CriterioCobrancaID { get; set; }
        public DateTime? DataLeituraECrea { get; set; }
        public int? UsuarioLeituraECreaID { get; set; }
        public string JustificativaArquivamento { get; set; }
        public int? MotivoFiscalizacaoID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public EModalidadeCurso? ModalidadeValorID { get; set; }
        public int? PublicacaoDiarioOficialID { get; set; }

        //Não Mapeado
        public Anexo Anexo { get; set; }

        public virtual AutoInfracao AutoInfracaoPai { get; set; }
        public virtual IrregularidadeAtividadeResponsavelFichaVisita IrregularidadeAtividadeResponsavelFichaVisita { get; set; }
        public virtual Protocolo Protocolo { get; set; }
        public virtual PessoaFisica Fiscal { get; set; }
        public virtual Pessoa PessoaAutuada { get; set; }
        public virtual EnderecoFiscalizacao EnderecoAutuado { get; set; }
        public virtual EnderecoFiscalizacao EnderecoObra { get; set; }
        public virtual ComunicadoFiscalizacao ComunicadoFiscalizacao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Titulo TituloFinanceiro { get; set; }
        public virtual CriterioCobranca CriterioCobranca { get; set; }
        public virtual Usuario UsuarioLeituraECrea { get; set; }
        public virtual MotivoFiscalizacao MotivoFiscalizacao { get; set; }
        public virtual ControlePostagem UltimoControlePostagem { get; set; }
        public virtual PublicacaoDiarioOficial PublicacaoDiarioOficial { get; set; }

        public virtual ICollection<ControlePostagem> ControlesPostagem { get; set; } = new List<ControlePostagem>();
        public virtual ICollection<HistoricoAutoInfracao> Historicos { get; set; } = new List<HistoricoAutoInfracao>();
        public virtual ICollection<Area> AreasModalidade { get; set; } = new List<Area>();
        public virtual ICollection<DefesaAutoInfracao> Defesas { get; set; } = new List<DefesaAutoInfracao>();
        public virtual ICollection<AutoInfracao> AutoInfracaoFilhos { get; set; } = new List<AutoInfracao>();
        public virtual ICollection<AutoInfracaoInstrucao> Instrucoes { get; set; } = new List<AutoInfracaoInstrucao>();
        public virtual ICollection<AutoInfracaoComplementacao>  Complementacoes { get; set; } = new List<AutoInfracaoComplementacao>();
        public virtual ICollection<ProcessoAutoInfracao> ProcessosAI { get; set; } = new List<ProcessoAutoInfracao>();
        public bool PodeGerarAISubstituto => EstaComASituacao(ESituacaoAutoInfracao.GERAR_PROCESSO);
        public bool PodeAnexarAIAssinado => EstaComASituacao(new[] { ESituacaoAutoInfracao.AGUARDANDO_ASSINATURA, ESituacaoAutoInfracao.GERADO });
        public bool PodeGerarBoleto => !TituloID.HasValue && EstaComASituacao(new[] { ESituacaoAutoInfracao.GERADO, ESituacaoAutoInfracao.DEFESA_APRESENTADA });
        public bool PodeImprimirBoleto => TituloID.HasValue && TituloFinanceiro.GuiasAtivas.Any(g => g.Boleto.PermiteImpressaoBoleto()) && EstaComASituacao(new[] { ESituacaoAutoInfracao.GERADO, ESituacaoAutoInfracao.DEFESA_APRESENTADA });
        public bool PodeGerarSegundaViaBoleto => TituloID.HasValue && EstaComASituacao(new[] { ESituacaoAutoInfracao.GERADO, ESituacaoAutoInfracao.DEFESA_APRESENTADA });
        public bool PodeTrocarDeArea => !EstaComASituacao(new[] { ESituacaoAutoInfracao.ARQUIVADO, ESituacaoAutoInfracao.REGULARIZADO, ESituacaoAutoInfracao.SUBSTITUÍDO });
        public bool PodeAlterarSituacao => EstaComASituacao(new[] { ESituacaoAutoInfracao.AGUARDANDO_ASSINATURA, ESituacaoAutoInfracao.GERADO, ESituacaoAutoInfracao.GERAR_PROCESSO, ESituacaoAutoInfracao.DEFESA_APRESENTADA });
        public bool AutoJaFoiAssinado => Historicos.Any(x => x.AcaoHistoricoValorID == EAcaoAutoInfracao.DOCUMENTO_ASSINADO);
        public bool ExisteBoletoParaImpressao => TituloID.HasValue && TituloFinanceiro != null && TituloFinanceiro.GuiasAtivas.Any(x => x.Boleto.PermiteImpressaoBoleto());
        public bool PodeApresentarDefesa => EstaComASituacao(ESituacaoAutoInfracao.GERADO) || EstaComASituacao(ESituacaoAutoInfracao.DEFESA_APRESENTADA);
        public bool EstaComASituacao(ESituacaoAutoInfracao situacaoAutoInfracao) => SituacaoValorID == situacaoAutoInfracao;
        public bool EstaComASituacao(ESituacaoAutoInfracao[] situacaoAutoInfracao) => situacaoAutoInfracao.Contains(SituacaoValorID);

        public void VerificaSeEstaComSituacao(ESituacaoAutoInfracao situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A situação não é {situacao.Descricao()}");
        }

        public void VerificaSeEstaComSituacao(ESituacaoAutoInfracao[] situacoes)
        {
            if (situacoes.Contains(SituacaoValorID)) return;

            AdicionarQuebraDeRegra($"A situação não é {string.Join(",", situacoes.Select(x => x.Descricao()))}!");
        }

        public int ObterFichaVisitaID()
        {
            return IrregularidadeAtividadeResponsavelFichaVisita?.AtividadeResponsavelFichaVisita?.ResponsavelFichaVisita?.FichaVisitaID ?? 0;
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public string NovaAcao
        {
            get
            {
                //Se Situação do AI é igual a Gerado ou Defesa Apresentada e a situação da Postagem é igual a Recebido AR, 
                //então verificar se da data de recebimento do AR até a data atual transcorreu o prazo.
                //E se não houver boleto gerado ou se houver boleto gerado desde que esteja vencido acrescido 3 dias uteis do vencimento até a data atual.
                if (new[] { ESituacaoAutoInfracao.GERADO, ESituacaoAutoInfracao.DEFESA_APRESENTADA }.Contains(SituacaoValorID)
                    && SituacaoPostagemValorID == ESituacaoPostagem.RECEBIDO_AR
                    && ControlePostagemAutoInfracaoID.HasValue
                    && UltimoControlePostagem.DataRecebimento.HasValue
                    && (Today - UltimoControlePostagem.DataRecebimento.Value).Days >= 10
                    && (!TituloID.HasValue
                        || TituloFinanceiro.DataVencimento.Value.AddDays(3) < Today
                        || !TituloFinanceiro.TituloEstaQuitado && TituloFinanceiro.GuiasAtivas.Any(x => x.Boleto.SituacaoValorID == ESituacaoBoleto.PENDENTE && x.Boleto.DataVencimento.AddDays(3) < Today)))
                    return EFiltroAutoInfracaoAcao.Gerar_Processo.Descricao();


                if (new[] { ESituacaoAutoInfracao.GERADO, ESituacaoAutoInfracao.DEFESA_APRESENTADA }.Contains(SituacaoValorID)
                    && SituacaoPostagemValorID == ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL
                    && PublicacaoDiarioOficial  != null
                    && (Today - PublicacaoDiarioOficial.DataPublicacao).Days >= 10                    
                    && (!TituloID.HasValue
                        || TituloFinanceiro.DataVencimento.Value.AddDays(3) < Today
                        || !TituloFinanceiro.TituloEstaQuitado && TituloFinanceiro.GuiasAtivas.Any(x => x.Boleto.SituacaoValorID == ESituacaoBoleto.PENDENTE && x.Boleto.DataVencimento.AddDays(3) < Today)))


                    return EFiltroAutoInfracaoAcao.Gerar_Processo.Descricao();


                return string.Empty;
            }
        }

        public AutoInfracao Clone()
        {
            var autoInfracao = new AutoInfracao
            {
                IrregularidadeAtividadeID = IrregularidadeAtividadeID,
                FiscalPessoaID = FiscalPessoaID,
                EhDoSistema = EhDoSistema,
                PessoaAutuadoID = PessoaAutuadoID,
                NomeAutuado = NomeAutuado,
                CpfCnpj = CpfCnpj,
                Email = Email,
                EnderecoPropriedadeRural = EnderecoPropriedadeRural,
                AutoInfracaoPaiID = AutoInfracaoID,
                ComunicadoFiscalizacaoID = ComunicadoFiscalizacaoID,
                EnderecoAutuado = EnderecoAutuado?.Clone(),
                EnderecoObra = EnderecoObra?.Clone(),
                AreasModalidade = AreasModalidade.Select(area => new Area { AreaID = area.AreaID }).ToList()
            };

            return autoInfracao;
        }

        public void ValidaSituacaoEPrazoParaGerarBoleto(UsuarioLogado usuarioLogado)
        {
            if (!PodeGerarBoleto && !PodeGerarSegundaViaBoleto)
                AdicionarQuebraDeRegra($"A situação do auto de infração é {SituacaoValorID.Descricao()}, portanto não é possível Gerar o boleto!");

            if (!usuarioLogado.EhFuncionarioDoCrea && ControlePostagemAutoInfracaoID.HasValue && UltimoControlePostagem.DataRecebimento.HasValue
                && (Today - UltimoControlePostagem.DataRecebimento.Value).Days >= 10)
                AdicionarQuebraDeRegra("O prazo de apresentação de defesa transcorreu, então apenas o funcionários do CREA podem gerar 2ª via boleto");
        }

        public int? ObterBoletoIDParaImpressao()
        {
            if (TituloID.HasValue && TituloFinanceiro != null && TituloFinanceiro.GuiasAtivas.Any(x => x.Boleto.PermiteImpressaoBoleto()))
                return TituloFinanceiro.GuiasAtivas.First(g => g.Boleto.PermiteImpressaoBoleto()).BoletoID;

            return null;
        }

        public void AdicionarHistorico(EAcaoAutoInfracao acaoAutoInfracaoID, int usuarioID)
        {
            var historico = new HistoricoAutoInfracao(acaoAutoInfracaoID, usuarioID) { AutoInfracao = this };
            historico.CriarHistorico();

            if (historico.EstadoValido())
                Historicos.Add(historico);
            else
            {
                AdicionarMensagens(historico.ObterMensagens());
                EhValido = false;
            }
        }

        public void AtribuirSituacao(ESituacaoAutoInfracao situacaoAutoInfracaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoAutoInfracaoValorID;
            AtribuirDataUsuarioAtualizacao(usuarioID);
        }

        public void AtribuirSituacaoAdicionandoHistorico(ESituacaoAutoInfracao situacaoAutoInfracaoValorID, EAcaoAutoInfracao acaoAutoInfracao, int usuarioID)
        {
            AtribuirSituacao(situacaoAutoInfracaoValorID, usuarioID);
            AdicionarHistorico(acaoAutoInfracao, usuarioID);
        }

        private void AtribuirDataUsuarioAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
    }
}