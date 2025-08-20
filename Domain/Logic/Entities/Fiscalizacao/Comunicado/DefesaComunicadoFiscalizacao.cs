namespace Domain.Logic.Entities.Fiscalizacao.Comunicado
{
    using System;
    using ConstantTypes;
    using DefesaRecurso;
    using Autenticacao;
    using Cadastro;
    using System.Collections.Generic;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro.Arquivo;

    public class DefesaComunicadoFiscalizacao : BaseEntity
    {
        public DefesaComunicadoFiscalizacao()
        {
            HistoricoDefesas = new List<HistoricoComunicadoFiscalizacao>();
            Anexos = new List<Anexo>();
        }

        public int DefesaComunicadoFiscalizacaoID { get; set; }
        public int ComunicadoFiscalizacaoID { get; set; }
        public int DefesaRecursoID { get; set; }
        public ESituacaoAnalisarDefesa? SituacaoDefesaValorID { get; set; }
        public int? Prazo { get; set; }
        public string JustificativaIndeferimento { get; set; }
        public DateTime? DataAnalise { get; set; }
        public int? UsuarioAnaliseID { get; set; }
        public int? MotivoFiscalizacaoID { get; set; }

        public virtual ComunicadoFiscalizacao ComunicadoFiscalizacao { get; set; }
        public virtual DefesaRecurso DefesaRecurso { get; set; }
        public virtual Usuario UsuarioAnalise { get; set; }
        public virtual MotivoFiscalizacao MotivoFiscalizacao { get; set; }

        public virtual ICollection<HistoricoComunicadoFiscalizacao> HistoricoDefesas { get; set; }
        public List<Anexo> Anexos { get; set; }

        public bool PodeAnalisarDefesa()
        {
            if (SituacaoDefesaValorID.HasValue)
            {
                AdicionarMensagem("Essa defesa já foi analisada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (!ComunicadoFiscalizacao.EstaComASituacao(ESituacaoComunicado.AGUARDANDO_APROVAÇÃO_DA_DEFESA))
            {
                AdicionarMensagem($"Defesa não pode ser analisada, pois situação do comunicado está diferente de {ESituacaoComunicado.AGUARDANDO_APROVAÇÃO_DA_DEFESA.Descricao()}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido;
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}