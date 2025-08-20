using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Processo.Administrativo.Postagem.Consulta
{
    public class ResultadoConsultaProcessoAdmPostagemViewModel
    {
        public ResultadoConsultaProcessoAdmPostagemViewModel()
        {
            MotivosDevolucao = new List<string>();
        }
        public int ProcessoAdmPostagemID { get; set; }
        public int ProcessoAdministrativoID { get; set; }

        [Display(Name = "Protocolo:")]
        public string NumeroProtocolo { get; set; }
        public string NumeroAR { get; set; }

        [Display(Name = "CPF/CNPJ Interessado:")]
        public string CpfCnpjInteressado { get; set; }

        [Display(Name = "Nome Interessado:")]
        public string NomeInteressado { get; set; }

        [Display(Name = "Município")]
        public string MunicipioNome { get; set; }

        [Display(Name = "Situação Postagem")]
        public ESituacaoPostagem? SituacaoPostagemValorID { get; set; }
        public bool SituacaoPostagemPermiteInformarNumeroAR { get; protected set; }

        public string Area { get; protected set; }
        public string AreaAtualProcessoAdm { get; protected set; }

        public DateTime? DataPostagem { get; set; }
        public DateTime? DataDevolucao { get; set; }
        public ESituacaoProcessoAdministrativo? SituacaoProcesso { get; set; }
        public string TituloDocumento { get; set; }
        public string UsuarioCadastroDocumento { get; set; }

        public List<string> MotivosDevolucao { get; set; }
    }
}
