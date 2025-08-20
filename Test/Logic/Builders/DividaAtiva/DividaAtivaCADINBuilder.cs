namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using System;
    using System.Collections.Generic;

    internal class DividaAtivaCADINBuilder
    {
        private int _dividaAtivaCADINID;
        private DateTime? _dataEnvio;
        private string _numeroAR;
        private DateTime? _dataRecebimentoAR;
        private DateTime? _dataPostagemAR;
        private int? _processoAdmPostagemID;
        private ProcessoAdmPostagem _processoAdmPostagem;
        private readonly List<DividaAtivaCADINHistorico> _historicos = new List<DividaAtivaCADINHistorico>();

        internal static DividaAtivaCADINBuilder CriarUmaNovaDividaAtivaCadinBuilder()
        {
            return new DividaAtivaCADINBuilder();
        }

        internal DividaAtivaCADINBuilder ComDividaAtivaCADINID(int dividaAtivaCADINID)
        {
            _dividaAtivaCADINID = dividaAtivaCADINID;
            return this;
        }

        internal DividaAtivaCADINBuilder ComDataEnvio(DateTime dataEnvio)
        {
            _dataEnvio = dataEnvio;
            return this;
        }

        internal DividaAtivaCADINBuilder ComNumeroAR(string numeroAR)
        {
            _numeroAR = numeroAR;
            return this;
        }

        internal DividaAtivaCADINBuilder ComDataRecebimentoAR(DateTime dataRecebimentoAR)
        {
            _dataRecebimentoAR = dataRecebimentoAR;
            return this;
        }

        internal DividaAtivaCADINBuilder ComDataPostagemAR(DateTime dataPostagemAR)
        {
            _dataPostagemAR = dataPostagemAR;
            return this;
        }

        internal DividaAtivaCADINBuilder ComProcessoAdmPostagemID(int processoAdmPostagemID)
        {
            _processoAdmPostagemID = processoAdmPostagemID;
            return this;
        }

        internal DividaAtivaCADINBuilder ComProcessoAdmPostagem(ProcessoAdmPostagem processoAdmPostagem)
        {
            _processoAdmPostagem = processoAdmPostagem;
            _processoAdmPostagemID = processoAdmPostagem.ProcessoAdmPostagemID;
            return this;
        }

        internal DividaAtivaCADINBuilder AdicionarHistorico(DividaAtivaCADINHistorico historico)
        {
            _historicos.Add(historico);
            return this;
        }

        internal DividaAtivaCADIN Criar()
        {
            return new DividaAtivaCADIN
            {
                DividaAtivaCADINID = _dividaAtivaCADINID,
                DataEnvio = _dataEnvio,
                NumeroAR = _numeroAR,
                DataRecebimentoAR = _dataRecebimentoAR,
                DataPostagemAR = _dataPostagemAR,
                ProcessoAdmPostagemID = _processoAdmPostagemID,
                ProcessoAdmPostagem = _processoAdmPostagem,
                Historicos = _historicos
            };
        }
    }
}