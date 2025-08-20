using Core.Logic.Administracao;
using Core.Logic.Autenticacao;
using Core.Logic.Cadastro;
using Core.Logic.Cadastro.Postagem;
using Core.Logic.ConstantTypes;
using Core.Logic.Financeiro;
using Core.Logic.Fiscalizacao.Comunicado;
using Core.Logic.Fiscalizacao.FichaVisita;
using System;
using System.Collections.Generic;
using System.Linq;
using Core.Logic.ConstantTypes.Fiscalizacao;
using Core.Logic.Fiscalizacao.Cadastro;

namespace Core.Logic.Fiscalizacao.Auto
{
    public class AutoInfracao
    {
        public AutoInfracao()
        {
            AreasModalidade = new List<Area>();
            ControlesPostagem = new List<ControlePostagem>();
            Historicos = new List<HistoricoAutoInfracao>();
            Defesas = new List<DefesaAutoInfracao>();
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


        //Não Mapeado
        public Anexo Anexo { get; set; }

        public virtual AutoInfracao AutoInfracaoPai { get; set; }

        public virtual IrregularidadeAtividadeResponsavelFichaVisita IrregularidadeAtividadeResponsavelFichaVisita
        {
            get; set;
        }

        public virtual Protocolo Protocolo { get; set; }
        public virtual PessoaFisica Fiscal { get; set; }
        public virtual Pessoa PessoaAutuada { get; set; }
        public virtual EnderecoFiscalizacao EnderecoAutuado { get; set; }
        public virtual EnderecoFiscalizacao EnderecoObra { get; set; }
        public virtual ComunicadoFiscalizacao ComunicadoFiscalizacao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Titulo TituloFinanceiro { get; set; }
        public virtual CriterioCobranca CriterioCobranca { get; set; }
        public virtual Usuario UsuarioLeituraECrea { get; set; }
        public virtual MotivoFiscalizacao MotivoFiscalizacao { get; set; }

        public virtual ControlePostagem UltimoControlePostagem { get; set; }
        public virtual ICollection<ControlePostagem> ControlesPostagem { get; set; }
        public virtual ICollection<HistoricoAutoInfracao> Historicos { get; set; }
        public virtual ICollection<Area> AreasModalidade { get; set; }
        public virtual ICollection<DefesaAutoInfracao> Defesas { get; set; }
        public virtual ICollection<AutoInfracao> AutoInfracaoFilhos { get; set; }

        public string NovaAcao
        {
            get
            {
                //Se Situação do AI é igual a Gerado ou Defesa Apresentada e a situação da Postagem é igual a Recebido AR, 
                //então verificar se da data de recebimento do AR até a data atual transcorreu o prazo.
                //E se não houver boleto gerado ou se houver boleto gerado desde que esteja vencido acrescido 3 dias uteis do vencimento até a data atual.

                if ((SituacaoValorID == ESituacaoAutoInfracao.GERADO ||
                     SituacaoValorID == ESituacaoAutoInfracao.DEFESA_APRESENTADA) &&
                    SituacaoPostagemValorID == ESituacaoPostagem.RECEBIDO_AR && ControlePostagemAutoInfracaoID.HasValue
                    &&
                    (!TituloID.HasValue || 
                    (!TituloFinanceiro.TituloEstaQuitado && 
                    TituloFinanceiro.Guias.Any(x=>x.Boleto.SituacaoValorID == ESituacaoBoleto.PENDENTE && x.Boleto.DataVencimento.AddDays(3) < DateTime.Today))))

                {
                    if (UltimoControlePostagem.DataRecebimento.HasValue &&
                        (DateTime.Today - UltimoControlePostagem.DataRecebimento.Value).Days >= 10)
                    {
                        if (!TituloID.HasValue || TituloFinanceiro.DataVencimento < DateTime.Today.AddDays(3))
                            return "Gerar Processo";
                    }
                }

                return null;
            }
        }

        public bool PodeGerarAISubstituto => SituacaoValorID == ESituacaoAutoInfracao.PROCESSO_GERADO;


        public bool PodeAnexarAIAssinado
            =>
                new[] { ESituacaoAutoInfracao.AGUARDANDO_ASSINATURA, ESituacaoAutoInfracao.GERADO }.Contains(
                    SituacaoValorID);


        public bool PodeInformarAR => new[]
        {
            ESituacaoAutoInfracao.GERADO,
            ESituacaoAutoInfracao.DEFESA_APRESENTADA,
            ESituacaoAutoInfracao.PROCESSO_GERADO
        }.Contains(SituacaoValorID) &&
                                      new[]
                                      {
                                          ESituacaoPostagem.NÃO_POSTADO,
                                          ESituacaoPostagem.DEVOLVIDO_COM_MOTIVO,
                                          ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR
                                      }.Contains(SituacaoPostagemValorID);

        public bool PodeReceberAR => new[]
        {
            ESituacaoAutoInfracao.GERADO,
            ESituacaoAutoInfracao.DEFESA_APRESENTADA,
            ESituacaoAutoInfracao.PROCESSO_GERADO
        }.Contains(SituacaoValorID) &&
                                     SituacaoPostagemValorID == ESituacaoPostagem.ENVIADO_AOS_CORREIOS;


        public bool PodeGerarBoleto => !TituloID.HasValue &&
                                       new[]
                                       {
                                           ESituacaoAutoInfracao.GERADO,
                                           ESituacaoAutoInfracao.DEFESA_APRESENTADA
                                       }.Contains(SituacaoValorID);


        public bool PodeGerarSegundaViaBoleto()
        {
            return TituloID.HasValue &&  new[]
                {
                    ESituacaoAutoInfracao.GERADO,
                    ESituacaoAutoInfracao.DEFESA_APRESENTADA
                }.Contains(SituacaoValorID);
        }

        public bool PodeTrocarDeArea()
        {
            return
                !new[]
                    {
                        ESituacaoAutoInfracao.ARQUIVADO, ESituacaoAutoInfracao.REGULARIZADO,ESituacaoAutoInfracao.SUBSTITUÍDO
                    }.Contains(SituacaoValorID);
        }


        public bool PodeAlterarSituacao()
        {
            return
                new[]
                    {
                        ESituacaoAutoInfracao.GERADO, ESituacaoAutoInfracao.PROCESSO_GERADO,ESituacaoAutoInfracao.DEFESA_APRESENTADA
                    }.Contains(SituacaoValorID);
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
                ComunicadoFiscalizacaoID = ComunicadoFiscalizacaoID

            };

            if (EnderecoAutuado != null)
                autoInfracao.EnderecoAutuado = EnderecoAutuado.Clone();

            if (EnderecoObra != null)
                autoInfracao.EnderecoObra = EnderecoObra.Clone();

            foreach (var area in AreasModalidade)
                autoInfracao.AreasModalidade.Add(new Area { AreaID = area.AreaID });

            return autoInfracao;
        }

        public bool AutoJaFoiAssinado()
        {
            return Historicos.Any(x => x.AcaoHistoricoValorID == EAcaoAutoInfracao.DOCUMENTO_ASSINADO);
        }

        public bool ExisteBoletoParaImpressao()
        {
            return TituloID.HasValue && TituloFinanceiro != null && TituloFinanceiro.Guias.Any(x => x.Boleto.PermiteImpressaoBoleto);
        }

        public int? ObterBoletoIDParaImpressao()
        {
            if (TituloID.HasValue && TituloFinanceiro != null && TituloFinanceiro.Guias.Any(x => x.Boleto.PermiteImpressaoBoleto))
                return TituloFinanceiro.Guias.First(g => g.Boleto.PermiteImpressaoBoleto).BoletoID;

            return null;
        }
    }
}
