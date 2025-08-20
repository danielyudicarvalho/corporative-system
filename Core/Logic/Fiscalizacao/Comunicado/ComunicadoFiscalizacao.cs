using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Fiscalizacao.Comunicado;

namespace Core.Logic.Fiscalizacao.Comunicado
{
    using Commons.Util;
    using Autenticacao;
    using Logic.Cadastro;
    using ConstantTypes;
    using Cadastro;
    using System;
    using System.Collections.Generic;
    using Administracao;
    using ConstantTypes.Fiscalizacao;
    using Auto;
    using FichaVisita;
    using static System.DateTime;

    public class ComunicadoFiscalizacao
    {
        public ComunicadoFiscalizacao()
        {
            AreasModalidade = new List<Area>();
            Defesas = new List<DefesaRecursoComunicadoFiscalizacao>();
            HistoricoComunicados = new List<HistoricoComunicadoFiscalizacao>();
            AutosInfracao = new List<AutoInfracao>();
        }

        public int ComunicadoFiscalizacaoID { get; set; }
        public int IrregularidadeAtividadeID { get; set; }
        public long ProtocoloID { get; set; }
        public string Email { get; set; }
        public ESituacaoComunicado SituacaoValorID { get; set; }
        public ESituacaoEnvioComunicado? SituacaoEnvioValorID { get; set; }
        public DateTime? DataEnvioEmail { get; set; }
        public DateTime? DataLeituraEmail { get; set; }
        public DateTime? DataEnvioCorreio { get; set; }
        public DateTime? DataControleDefesa { get; set; }
        public int? DiasPrazoDefesa { get; set; }
        public int? EnderecoFiscalizacaoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public DateTime? DataLeituraECrea { get; set; }
        public Guid Numero { get; set; }
        public string JustificativaArquivamento { get; set; }
        public int? MotivoFiscalizacaoArquivamentoID { get; set; }
        public string CpfCnpj { get; set; }
        public string Nome { get; set; }
        public int? PessoaID { get; set; }
        public bool EhDoSistema { get; set; }
        public int FichaVisitaID { get; set; }

        public virtual MotivoFiscalizacao MotivoFiscalizacaoArquivamento { get; set; }
        public virtual IrregularidadeAtividadeResponsavelFichaVisita IrregularidadeAtividade { get; set; }
        public virtual Protocolo Protocolo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual EnderecoFiscalizacao EnderecoComunicado { get; set; }
        public virtual Pessoa Pessoa { get; set; }
        public virtual FichaVisita FichaVisita { get; set; }

        public virtual ICollection<Area> AreasModalidade { get; set; }
        public virtual ICollection<DefesaRecursoComunicadoFiscalizacao> Defesas { get; set; }
        public virtual ICollection<HistoricoComunicadoFiscalizacao> HistoricoComunicados { get; set; }
        public virtual ICollection<AutoInfracao> AutosInfracao { get; set; }

        public bool PodeApresentarDefesa => SituacaoValorID == ESituacaoComunicado.GERADO;
        public bool PodeApontarNoHistorico => SituacaoValorID == ESituacaoComunicado.GERADO || SituacaoValorID == ESituacaoComunicado.AGUARDANDO_APROVAÇÃO_DA_DEFESA;
        public string NovaAcaoDescricao(int? acaoEnviadoPorEmailPrazoNovaAcao, int? acaoPostadoPelosCorreiosPrazoNovaAcao)
        {
            if (!acaoEnviadoPorEmailPrazoNovaAcao.HasValue || !acaoPostadoPelosCorreiosPrazoNovaAcao.HasValue)
                return string.Empty;


            if (SituacaoValorID == ESituacaoComunicado.GERADO &&
               !DataLeituraECrea.HasValue &&
               !DataLeituraEmail.HasValue &&
               !DataEnvioCorreio.HasValue &&
                (
                    (
                        // enviou email
                        DataEnvioEmail.HasValue &&
                        // usando TruncateTime pq nao funciona com .Date
                        // passou os 7 dias
                        DataEnvioEmail.Value.Date.AddDays(acaoEnviadoPorEmailPrazoNovaAcao.Value) < Today
                    )
                    ||

                        // nao enviou email
                        !DataEnvioEmail.HasValue

                ))
                return EFiltroComunicadoAcao.Postar_pelos_correios.Descricao();



            if (SituacaoValorID == ESituacaoComunicado.GERADO &&
                    (
                        (DataControleDefesa.HasValue &&
                            DataControleDefesa.Value.Date.AddDays(DiasPrazoDefesa ?? 0) < Today)
                    ||
                        (!DataControleDefesa.HasValue &&
                            DataEnvioCorreio.HasValue &&
                            DataEnvioCorreio.Value.Date.AddDays(acaoPostadoPelosCorreiosPrazoNovaAcao.Value) < Today)
                    )
               )
                return EFiltroComunicadoAcao.Gerar_AI.Descricao();



            return string.Empty;
        }
        public int PrazoParaApresentarDefesa
        {
            get
            {
                int dias = DiasPrazoDefesa ?? 0;

                //Somente subtrair os dias, quando o mesmo não tiver aguardando aprovação da defesa
                if (SituacaoValorID != ESituacaoComunicado.AGUARDANDO_APROVAÇÃO_DA_DEFESA)
                {
                    if (DataControleDefesa.HasValue)
                    {
                        TimeSpan ts = Today - DataControleDefesa.Value;
                        dias -= ts.Days;
                    }
                }

                return dias;
            }
        }
        public DateTime PrazoFinalParaApresentarDefesa
        {
            get
            {
                int dias = DiasPrazoDefesa ?? 0;
                DateTime dataLimite = DataControleDefesa ?? Today;

                //Se a defesa foi apresenta, a contagem para até que a análise seja feita
                if (SituacaoValorID == ESituacaoComunicado.AGUARDANDO_APROVAÇÃO_DA_DEFESA)
                    dataLimite = Today;

                dataLimite = dataLimite.AddDays(dias);
                return dataLimite;
            }
        }
    }
}