using Domain.Logic.ConstantTypes;

namespace Business.Logic.Cadastro.Curriculo
{
    using Architecture;
    using Commons.Util;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Domain.Logic.Entities.Cadastro.Curriculo;
    public class ConsultaPublicaCurriculoBusiness : BaseBusiness<ConsultaPublicaCurriculo>
    {
        private CurriculoBusiness _curriculoBusiness;
        private CurriculoBusiness curriculoBusiness => _curriculoBusiness ?? (_curriculoBusiness = new CurriculoBusiness());
        
        public IList<Curriculo> Curriculos { get; set; } = new List<Curriculo>();

        public override void ConsultarPaginacao()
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

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        private bool PodeConsultarRandomicamente()
        {
            if (Entidade == null)
            {
                return EhValido = false;
            }

            if (Entidade.MunicipioID == 0)
            {
                AdicionarMensagem("Informe o município!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.TituloProfissionalID == 0)
            {
                AdicionarMensagem("Informe o título!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.QuantidadeMaximaApresentar <= 0)
            {
                AdicionarMensagem("Informe a quantidade máxima de registros que deseja apresentar!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido;
        }

        public void ConsultarRandomicamente(string valorGerado, string valorRecebido)
        {
            ValidarCaptcha(valorGerado, valorRecebido);
            if (!EhValido)
                return;

            if (!PodeConsultarRandomicamente())
                return;
            
            var curriculosValidosParaDivulgacao = curriculoBusiness.ObterCurriculosValidosParaDivulgacao(Entidade.MunicipioID,Entidade.TituloProfissionalID);

            Random rmd = new Random();


            var  curriculos = curriculosValidosParaDivulgacao.Where(x => string.IsNullOrEmpty(Entidade.Nome) || x.ProfissionalSistema.Nome.Contains(Entidade.Nome));

            curriculos = curriculos.OrderBy(o => rmd.Next());

            foreach (var curriculo in curriculos)
            {
                curriculo.VerficaSePodeSerVisualizadoPelaConsultaPublica();

                if(curriculo.EhValido)
                    Curriculos.Add(curriculo);


                if(Curriculos.Count == ELimite.VINTE_POR_PAGINA.ToInt16())
                    break;
            }
            
            //Curriculos = Curriculos.Where(x=>x.EhValido).ToList().OrderBy(o => rmd.Next()).Take(20);

        }
      
    }
}