using Business.Architecture;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Fiscalizacao.Denuncia;
using Repository.Logic.Modules.Fiscalizacao.Denuncia;
using Repository.Logic.Modules.IFiscalizacao.Denuncia;
using System;

namespace Business.Logic.Fiscalizacao.Denuncia
{
    public class ApontamentoDenunciaFiscalizacaoBusiness : BaseBusiness<ApontamentoDenunciaFiscalizacao>
    {
        private readonly IApontamentoDenunciaFiscalizacaoRepository repository;

        public ApontamentoDenunciaFiscalizacaoBusiness()
        {
            repository = new ApontamentoDenunciaFiscalizacaoRepository();
        }

        public void Obter(int id)
        {
            Entidade = repository.Obter(x => x.ApontamentoDenunciaFiscalizacaoID == id);
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public ApontamentoDenunciaFiscalizacao Montar(ApontarDenunciaFiscalizacao apontar, DateTime dataCadastro, int usuarioID)
        {
            var apontamento = new ApontamentoDenunciaFiscalizacao();
            apontamento.DenunciaFiscalizacaoID = apontar.DenunciaFiscalizacaoID;
            apontamento.DataOcorrencia = apontar.DataOcorrencia.Value;
            apontamento.Descricao = apontar.Descricao;
            apontamento.UsuarioCadastroID = usuarioID;
            apontamento.DataCadastro = dataCadastro;

            if (apontar.RealizouFiscalizacao.HasValue)
            {
                apontamento.RealizouFiscalizacao = apontar.RealizouFiscalizacao == EBoleano.SIM ? true : false;
                if (apontamento.RealizouFiscalizacao.Value)
                    apontamento.FichaVisitaID = apontar.FichaVisitaID;
            }

            return apontamento;
        }
    }
}