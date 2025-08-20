using Domain.Logic.Entities.Cadastro.Arquivo;

namespace Domain.Logic.Entities.Fiscalizacao.Comunicado
{
    using ConstantTypes;
    using Architecture;
    using Commons.Util;
    using System;
    using System.Collections.Generic;

    public class AnalisarDefesaComunicadoFiscalizacao : BaseEntity
    {
        public AnalisarDefesaComunicadoFiscalizacao()
        {
            Anexos = new List<Anexo>();
        }

        public int DefesaComunicadoFiscalizacaoID { get; set; }
        public ESituacaoAnalisarDefesa? SituacaoDefesaValorID { get; set; }
        public int? Prazo { get; set; }
        public int? MotivoFiscalizacaoDefesaID { get; set; }
        public string JustificativaIndeferimento { get; set; }
        public List<Anexo> Anexos { get; set; }
        public DefesaComunicadoFiscalizacao DefesaComunicadoFiscalizacao { get; set; }

        public void ValidarInserir()
        {
            if (!SituacaoDefesaValorID.HasValue)
            {
                EhValido = false;
                AdicionarMensagem("Informe a situação!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            if (SituacaoDefesaValorID == ESituacaoAnalisarDefesa.INDEFERIR)
            {
                if (!MotivoFiscalizacaoDefesaID.HasValue)
                {
                    AdicionarMensagem("Informe a decisão!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                }

                if (string.IsNullOrEmpty(JustificativaIndeferimento))
                {
                    AdicionarMensagem("Informe a Justificativa do Indeferimento!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                }
            }

            if (SituacaoDefesaValorID == ESituacaoAnalisarDefesa.PRORROGAR)
            {
                if (!DefesaComunicadoFiscalizacao.ComunicadoFiscalizacao.PodeProrrogarDefesa())
                {
                    EhValido = false;
                    AdicionarMensagens(DefesaComunicadoFiscalizacao.ComunicadoFiscalizacao.ObterMensagens());
                }

                if (!Prazo.HasValue || Prazo.Value <= 0)
                {
                    AdicionarMensagem("Informe a quantidade de dias que deseja prorrogar!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                }
            }
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}