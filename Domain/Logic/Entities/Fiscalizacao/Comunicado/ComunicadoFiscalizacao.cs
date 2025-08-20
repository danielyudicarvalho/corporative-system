namespace Domain.Logic.Entities.Fiscalizacao.Comunicado
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Auto;
    using Cadastro;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Fiscalizacao;
    using Entities.Cadastro;
    using FichaVisita;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class ComunicadoFiscalizacao : BaseEntity
    {
        public ComunicadoFiscalizacao()
        {
            AreasModalidade = new List<Area>();
            Defesas = new List<DefesaComunicadoFiscalizacao>();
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
        public virtual ICollection<DefesaComunicadoFiscalizacao> Defesas { get; set; }
        public virtual ICollection<HistoricoComunicadoFiscalizacao> HistoricoComunicados { get; set; }
        public virtual ICollection<AutoInfracao> AutosInfracao { get; set; }

        public bool PodeApresentarDefesa => EstaComASituacao(ESituacaoComunicado.GERADO);
        public bool PodeApontarNoHistorico => EstaComASituacao(new[] { ESituacaoComunicado.GERADO, ESituacaoComunicado.AGUARDANDO_APROVAÇÃO_DA_DEFESA });

        public string NovaAcaoDescricao(int? acaoEnviadoPorEmailPrazoNovaAcao, int? acaoPostadoPelosCorreiosPrazoNovaAcao)
        {
            if (!acaoEnviadoPorEmailPrazoNovaAcao.HasValue || !acaoPostadoPelosCorreiosPrazoNovaAcao.HasValue) return string.Empty;

            if (EstaComASituacao(ESituacaoComunicado.GERADO)
                && !DataLeituraECrea.HasValue
                && !DataLeituraEmail.HasValue
                && !DataEnvioCorreio.HasValue
                && ((
                        // enviou email
                        DataEnvioEmail.HasValue &&
                        // usando TruncateTime pq não funciona com .Date
                        // passou os 7 dias
                        DataEnvioEmail.Value.Date.AddDays(acaoEnviadoPorEmailPrazoNovaAcao.Value) < Today
                    )
                    ||
                        // não enviou email
                        !DataEnvioEmail.HasValue
                ))
                return EFiltroComunicadoAcao.Postar_pelos_correios.Descricao();

            if (EstaComASituacao(ESituacaoComunicado.GERADO) 
                &&((DataControleDefesa.HasValue 
                    && DataControleDefesa.Value.Date.AddDays(DiasPrazoDefesa ?? 0) < Today)
                    ||
                    (!DataControleDefesa.HasValue 
                        && DataEnvioCorreio.HasValue 
                        && DataEnvioCorreio.Value.Date.AddDays(acaoPostadoPelosCorreiosPrazoNovaAcao.Value) < Today)
                    ))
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

        public void ComputarPrazoDefesa(AcaoComunicadoFiscalizacao acaoComunicadoFiscalizacaoLido)
        {
            // só preenche prazo se não estiver computando
            if (DiasPrazoDefesa == null)
            {
                DiasPrazoDefesa = acaoComunicadoFiscalizacaoLido.PrazoNovaAcao;
                DataControleDefesa = DataAtualizacao;
            }
        }

        public bool EstaComASituacao(ESituacaoComunicado situacaoComunicado) => SituacaoValorID == situacaoComunicado;

        public bool EstaComASituacao(ESituacaoComunicado[] situacaoComunicado) => situacaoComunicado.Contains(SituacaoValorID);

        public bool PodeProrrogarDefesa()
        {
            if (HistoricoComunicados.Any(x => x.AcaoHistoricoValorID == EAcaoHistoricoComunicado.DEFESA_JULGADA && x.DefesaComunicadoFiscalizacaoID.HasValue && x.DefesaComunicadoFiscalizacao.Prazo > 0))
            {
                AdicionarMensagem("Só é permitido prorrogar o comunicado uma única vez! E esse comunicado já foi prorrogado anteriormente!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}