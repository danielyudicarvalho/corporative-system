using System.Dynamic;
using Core.Logic.ConstantTypes.Art;
using Core.Logic.ConstantTypes.Atendimento;

namespace Core.Logic.Atendimento
{
    using Administracao;
    using Autenticacao;
    using Cadastro;
    using ConstantTypes;
    using Financeiro;
    using Commons.Util;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class Solicitacao
    {
        public Solicitacao()
        {
            Itens = new List<SolicitacaoItem>();
            Situacoes = new List<SolicitacaoSituacao>();
            Titulos = new HashSet<Titulo>();
            Registros = new List<SolicitacaoItemRegistro>();
            Arts = new List<SolicitacaoItemArt>();
        }

        public int SolicitacaoID { get; set; }
        public int ServicoID { get; set; }
        public int PessoaID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public ESituacao SituacaoValorID { get; set; }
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
        //public int? ProcessoID { get; set; }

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

        public virtual ICollection<SolicitacaoItem> Itens { get; set; }
        public virtual ICollection<SolicitacaoSituacao> Situacoes { get; set; }
        public virtual ICollection<Titulo> Titulos { get; set; }
        public virtual ICollection<SolicitacaoItemRegistro> Registros { get; set; }
        public virtual ICollection<SolicitacaoItemArt> Arts { get; set; }
        public IEnumerable<SolicitacaoItem> ItensConferencia => Itens.Where(i => !new[] { ESituacao.SUBSTITUÍDO, ESituacao.CANCELADO }.Contains(i.SituacaoValorID));
        public bool PodeReceberDocumentacao => ProtocoloID.HasValue && (ItensConferencia.Any() && new[] { ESituacao.AGUARDANDO_DOCUMENTAÇÃO, ESituacao.AGUARDANDO_PAGAMENTO }.Contains(SituacaoValorID) && !new[] { ESituacao.DOCUMENTO_CONFIRMADO, ESituacao.DOCUMENTAÇÃO_RECEBIDA }.Contains(Situacoes.Last().SituacaoValorID));
        public bool PodeConferirDocumentacao => ProtocoloID.HasValue && (ItensConferencia.Any() && SituacaoValorID == ESituacao.DOCUMENTAÇÃO_RECEBIDA || (Situacoes.Last().SituacaoValorID == ESituacao.DOCUMENTAÇÃO_RECEBIDA && SituacaoValorID == ESituacao.AGUARDANDO_PAGAMENTO));
        public bool PodeReenviarDocumentacao => SituacaoValorID == ESituacao.DOCUMENTO_NÃO_CONFERE || (Situacoes.Any() && Situacoes.Last().SituacaoValorID == ESituacao.DOCUMENTO_NÃO_CONFERE);
        public bool PodeVisualizar => SituacaoValorID != ESituacao.PENDENTE && SituacaoValorID != ESituacao.CANCELADO;
        public string SituacaoDescricao => SituacaoValorID == ESituacao.AGUARDANDO_PAGAMENTO ? string.Format("{0} / {1}", SituacaoValorID.Descricao().FormatarNomeEnum(), Situacoes.LastOrDefault(x => x.SituacaoValorID != ESituacao.PAGO || x.SituacaoValorID != ESituacao.AGUARDANDO_PAGAMENTO)?.SituacaoValorID.Descricao().FormatarNomeEnum()) : SituacaoValorID.Descricao().FormatarNomeEnum();
        public bool ConversaoVistoParaRegistro { get; set; }
        public bool? VincularResponsaveisSolicitacao { get; set; }

        public bool PodeEmitirBoleto => !new[] { ESituacao.PENDENTE, ESituacao.CANCELADO }.Contains(SituacaoValorID) && Servico != null && Servico.ServicosCriterioCobranca.Any(u=>u.CriterioCobranca.Valor != 0) && Titulos.All(x => x.SituacaoValorID != ESituacaoTitulo.ATIVO);


    }
}
