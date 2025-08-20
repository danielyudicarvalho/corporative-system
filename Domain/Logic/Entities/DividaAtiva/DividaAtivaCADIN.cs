namespace Domain.Logic.Entities.DividaAtiva
{
    using Architecture;
    using Cadastro;
    using Commons.Util;
    using ConstantTypes.DividaAtiva;
    using Processo.Administrativo;
    using Processo.Administrativo.Postagem;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class DividaAtivaCADIN : BaseEntity
    {
        public DividaAtivaCADIN()
        {
            DataEnvio = Now;
        }

        public int DividaAtivaCADINID { get; set; }
        public DateTime? DataEnvio { get; set; }
        public string NumeroAR { get; set; }
        public DateTime? DataRecebimentoAR { get; set; }
        public DateTime? DataPostagemAR { get; set; }
        public int? ProcessoAdmPostagemID { get; set; }

        public virtual ProcessoAdmPostagem ProcessoAdmPostagem { get; set; }

        public virtual ICollection<DividaAtivaCobranca> Cobrancas { get; set; } = new List<DividaAtivaCobranca>();
        public virtual ICollection<DividaAtivaCADINHistorico> Historicos { get; set; } = new List<DividaAtivaCADINHistorico>();

        internal void Atualizar(DividaAtivaCADIN cadin)
        {
            DataEnvio = cadin.DataEnvio;
            NumeroAR = cadin.NumeroAR;
            DataRecebimentoAR = cadin.DataRecebimentoAR;
            DataPostagemAR = cadin.DataPostagemAR;

            foreach (var historicoTela in cadin.Historicos)
            {
                var historico = Historicos.LastOrDefault(h => h.TipoDataValorID == historicoTela.TipoDataValorID);
                if (historico == null)
                    Historicos.Add(historicoTela);
                else
                    historico.Data = historicoTela.Data;
            }
        }

        internal void CriarVinculoDePostagem(ProcessoAdministrativo processoAdm, Pessoa pessoa, int usuarioID)
        {
            VerificaSePodeCriarVinculoDePostagem();
            if (!EhValido) return;

            var postagem = new ProcessoAdmPostagem(processoAdm, pessoa, Now, usuarioID);
            if (postagem.EstadoValido())
                ProcessoAdmPostagem = postagem;
            else
                AdicionarQuebrasDeRegra(postagem.ObterMensagens());
        }

        internal void EstadoValidoFisico(DateTime dataRecebimentoProcesso)
        {
            EstadoValido();
            if (!EhValido) return;

            if (DataEnvio < dataRecebimentoProcesso)
                AdicionarQuebraDeRegra("A data de envio ao CADIN não pode ser inferior a data de recebimento do processo na dívida ativa!");

            if (DataPostagemAR.HasValue)
            {
                if (DataPostagemAR < DataEnvio)
                    AdicionarQuebraDeRegra("A Data da Postagem do AR não pode ser menor que a data de envio!");

                if (string.IsNullOrWhiteSpace(NumeroAR))
                    AdicionarQuebraDeRegra("Obrigatório informar o Número do AR quando a data da postagem do AR for informada!");

                if (DataPostagemAR > Today)
                    AdicionarQuebraDeRegra($"A data da postagem do AR não pode ser maior que {Today.ToShortDateString()}!");
            }

            if (DataRecebimentoAR.HasValue)
            {
                if (!DataPostagemAR.HasValue)
                    AdicionarQuebraDeRegra("Obrigatório informar a data da postagem do AR quando a data do recebimento do AR for informada!");

                if (DataRecebimentoAR < DataPostagemAR)
                    AdicionarQuebraDeRegra("A data do recebimento do AR não pode ser menor que a data da postagem do AR!");

                if (DataRecebimentoAR > Today)
                    AdicionarQuebraDeRegra($"A data do recebimento do AR não pode ser maior que {Today.ToShortDateString()}!");
            }

            if (!Historicos.Any()) return;

            foreach (var historico in Historicos)
            {
                if (historico.EstadoValidoAtualizarDataFisico()) continue;

                AdicionarQuebrasDeRegra(historico.ObterMensagens());
            }

            if (!EhValido) return;

            var historicoInclusao = Historicos.LastOrDefault(historico => historico.TipoDataValorID == ETipoDataCADIN.Inclusão);
            if (historicoInclusao != null && historicoInclusao.Data < DataEnvio)
                AdicionarQuebraDeRegra($"A data de inclusão do CADIN não poder ser menor que a data de envio ({DataEnvio.DateToStr()})!");

            var historicoSuspensao = Historicos.LastOrDefault(historico => historico.TipoDataValorID == ETipoDataCADIN.Suspensão);
            if (historicoSuspensao != null)
            {
                if (historicoSuspensao.Data < DataEnvio && historicoInclusao == null)
                    AdicionarQuebraDeRegra($"A data de suspensão do CADIN não poder ser menor que a data de envio ({DataEnvio.DateToStr()})!");
                else if (historicoInclusao != null && historicoSuspensao.Data <= historicoInclusao.Data)
                    AdicionarQuebraDeRegra($"A data de suspensão do CADIN não poder ser menor que a data de inclusão ({historicoInclusao.Data.DateToStr()})!");
            }

            var historicoReativacao = Historicos.LastOrDefault(historico => historico.TipoDataValorID == ETipoDataCADIN.Reativação);
            if (historicoReativacao != null)
            {

                if (historicoReativacao.Data < DataEnvio && historicoInclusao == null && historicoSuspensao == null)
                    AdicionarQuebraDeRegra(
                        $"A data de reativação do CADIN não poder ser menor que a data de envio ({DataEnvio.DateToStr()})!");
                else if (historicoSuspensao != null && historicoReativacao.Data < historicoSuspensao.Data)
                    AdicionarQuebraDeRegra(
                        $"A data de reativação do CADIN não poder ser menor que a data de suspensão ({historicoSuspensao.Data.DateToStr()})!");
                else if (historicoInclusao != null && historicoReativacao.Data < historicoInclusao.Data)
                    AdicionarQuebraDeRegra(
                        $"A data de reativação do CADIN não poder ser menor que a data de inclusão ({historicoInclusao.Data.DateToStr()})!");
            }

            var historicoExclusao = Historicos.LastOrDefault(h => h.TipoDataValorID == ETipoDataCADIN.Exclusão);

            if(historicoExclusao == null) return;

            if (historicoInclusao == null)
                AdicionarQuebraDeRegra("Para informar data de exclusão é necessário informar a data de inclusão!");

            if (historicoExclusao.Data < DataEnvio)
                AdicionarQuebraDeRegra($"A data de exclusão do CADIN não poder ser menor que a data de envio ({DataEnvio.DateToStr()})!");

            if(historicoExclusao.Data < historicoInclusao?.Data)
                AdicionarQuebraDeRegra($"A data de exclusão do CADIN não poder ser menor que a data de inclusão ({historicoInclusao.Data.DateToStr()})!");
        }

        internal DateTime? ObterDataRecebimentoAROuDataPublicacaoDiarioOficial()
        {
            return DataRecebimentoAR ?? ProcessoAdmPostagem?.UltimoControlePostagem?.DataRecebimento ?? ProcessoAdmPostagem?.DataPublicacao;
        }

        public override bool EstadoValido()
        {
            if (!DataEnvio.HasValue || DataEnvio == MinValue)
            {
                AdicionarQuebraDeRegra("Obrigatório informar a data de envio!");
                return false;
            }

            if (DataEnvio > Now)
                AdicionarQuebraDeRegra($"A data de envio não pode ser maior que {Today.ToShortDateString()}!");

            if (ProcessoAdmPostagem != null && !ProcessoAdmPostagem.EstadoValido())
                AdicionarQuebrasDeRegra(ProcessoAdmPostagem.ObterMensagens());

            return EhValido;
        }

        internal void InformarDataCADIN(DividaAtivaCADINHistorico informarDataCADINTela, int usuarioID)
        {
            var historico = new DividaAtivaCADINHistorico(EAcaoDividaAtivaCADIN.Atualizar_Data, informarDataCADINTela.TipoDataValorID ?? 0, informarDataCADINTela.Data ?? MinValue, informarDataCADINTela.Justificativa, usuarioID);
            if (historico.EstadoValidoAtualizarData(Historicos.OrderBy(x => x.Data).LastOrDefault()))
            {
                Historicos.Add(historico);
                return;
            }

            AdicionarQuebrasDeRegra(historico.ObterMensagens());
        }

        private void VerificaSePodeCriarVinculoDePostagem()
        {
            if (ProcessoAdmPostagem != null || ProcessoAdmPostagemID.HasValue)
                AdicionarQuebraDeRegra("CADIN já possui vínculo de postagem!");
        }
    }
}