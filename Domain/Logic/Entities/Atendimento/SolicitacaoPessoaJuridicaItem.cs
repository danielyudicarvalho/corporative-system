namespace Domain.Logic.Entities.Atendimento
{
    using Architecture;
    using Art;
    using Cadastro;
    using Cadastro.PF.Profissional;
    using Cadastro.PJ;
    using Cadastro.PJ.Empresa;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Atendimento;
    using ConstantTypes.Cadastro;
    using System.Collections.Generic;
    using System.Linq;

    public class SolicitacaoPessoaJuridicaItem : BaseEntity
    {
        public int SolicitacaoPessoaJuridicaItemID { get; set; }
        public int SolicitacaoPessoaJuridicaID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public int? TituloProfissionalID { get; set; }
        public int? CargaHorariaTrabalhoDiaria { get; set; }
        public EFormaContratacao? FormaContratacaoValorID { get; set; }
        public decimal? ProlaboreRemuneracao { get; set; }
        public ECargoDesempenho? CargoDesempenhoValorID { get; set; }
        public EVinculoEmpregaticio? VinculoEmpregaticioValorID { get; set; }
        public int? ArtID { get; set; }
        public string NumeroArt { get; set; }
        public bool ConstaComoResponsavelNaCertidao { get; set; }
        public bool RequerExcepcionalidade { get; set; }
        public int? SolicitacaoExcepcionalidadeID { get; set; }
        public bool VincularSolicitacaoExcepcionalidade { get; set; }

        public virtual SolicitacaoPessoaJuridica SolicitacaoPessoaJuridica { get; set; }
        public virtual ProfissionalSistema ResponsavelTecnico { get; set; }
        public virtual TituloProfissional TituloProfissional { get; set; }
        public virtual Art Art { get; set; }
        public virtual Solicitacao SolicitacaoExcepcionalidade { get; set; }

        public virtual List<SolicitacaoItem> Anexos { get; set; } = new List<SolicitacaoItem>();

        /// <summary>
        /// Campo utilizado na solicitação do serviço de regularização da PJ
        /// </summary>
        public bool ProfissionalParaExclusao => !CargaHorariaTrabalhoDiaria.HasValue && !FormaContratacaoValorID.HasValue && !ProlaboreRemuneracao.HasValue;


        public void InformarART(Art art)
        {
            ArtID = art?.ArtID;
            Art = art;
            InformarNumeroART(art?.Numero);
        }

        public void InformarNumeroART(string numero)
        {
            NumeroArt = numero;
        }

        public override bool EstadoValido()
        {
            throw new System.NotImplementedException();
        }

        public void EstadoValido(EServicoPessoaJuridica servicoPJ, decimal salarioMinimo)
        {
            //TFS 3115
            //EstadoValido(ResponsavelTecnico, TituloProfissional, salarioMinimo, true);
            EstadoValido(servicoPJ, ResponsavelTecnico, TituloProfissional, salarioMinimo, false);
        }

        public void EstadoValido(EServicoPessoaJuridica servicoPJ, decimal salarioMinimo, ProfissionalSistema profissionalSistema, TituloProfissional tituloProfissional)
        {
            //TFS 3115
            //EstadoValido(profissionalSistema, tituloProfissional, salarioMinimo, true);
            EstadoValido(servicoPJ, profissionalSistema, tituloProfissional, salarioMinimo, false);
        }

        public void EstadoValidoSemValidarProlaboreOuRemuneracaoComSalarioMinimo(EServicoPessoaJuridica servicoPJ)
        {
            EstadoValido(servicoPJ, ResponsavelTecnico, TituloProfissional, 0, false);
        }

        public void EstadoValidoSemValidarProlaboreOuRemuneracaoComSalarioMinimo(EServicoPessoaJuridica servicoPJ, ProfissionalSistema profissionalSistema, TituloProfissional tituloProfissional)
        {
            EstadoValido(servicoPJ, profissionalSistema, tituloProfissional, 0, false);
        }

        public bool DeveInformarART(EServicoPessoaJuridica servicoPJ, EmpresaSistema empresaSistema)
        {
            if (servicoPJ == EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços
                || (empresaSistema != null && empresaSistema.TipoEmpresaSistemaValorID == ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO)) return false;

            return true;
        }

        private void EstadoValido(EServicoPessoaJuridica servicoPJ, ProfissionalSistema profissionalSistema, TituloProfissional tituloProfissional, decimal salarioMinimo, bool validarProlaboreOuRemuneracaoComSalarioMinimo)
        {
            var pessoaJuridica = (PessoaJuridica)SolicitacaoPessoaJuridica.Solicitacao.Pessoa;
            //Tarefa 53050
            var validarSalarioMinimoPorServico = new[]
            {
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico,
                EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços
            }.Contains(servicoPJ);

            if (!TituloProfissionalID.HasValue && tituloProfissional == null)
                AdicionarQuebraDeRegra("Obrigatório informar o Título do Profissional!");

            if (ProfissionalSistemaID == 0 && profissionalSistema == null)
                AdicionarQuebraDeRegra("Obrigatório informar o Profissional Sistema!");
            else
            {
                if ((pessoaJuridica.TipoEmpresaValorID == ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA || new[] { EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial, EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial }.Contains((EServicoPessoaJuridica)SolicitacaoPessoaJuridica.Solicitacao.ServicoID))
                    && !profissionalSistema.TitulosValidos.Any(t => t.TituloProfissional.ModalidadeCurso.AreasModalidadesCurso.Any(x => x.AreaID == (int)EAreaInstancia.Câmara_Especializada_de_Engenharia_Elétrica_e_Mecânica)))
                    AdicionarQuebraDeRegra($"Profissional não pode ser adicionado, pois não contém nenhum título que pertence a Câmara {EAreaInstancia.Câmara_Especializada_de_Engenharia_Elétrica_e_Mecânica.Descricao()}!");

                if (tituloProfissional != null)
                {
                    profissionalSistema.VerificaSePossuiTituloAtivo(tituloProfissional);
                    if (!profissionalSistema.EhValido)
                    {
                        AdicionarMensagens(profissionalSistema.ObterMensagens());
                        EhValido = false;
                        return;
                    }
                }
            }

            if (!CargaHorariaTrabalhoDiaria.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Carga horária de trabalho diária!");

            if (!VinculoEmpregaticioValorID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar o vínculo empregatício!");
            else if (VinculoEmpregaticioValorID == EVinculoEmpregaticio.SÓCIO)
                FormaContratacaoValorID = EFormaContratacao.SÓCIO;

            if (!FormaContratacaoValorID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a forma de contratação!");

            if ((!ProlaboreRemuneracao.HasValue || ProlaboreRemuneracao <= 0) && FormaContratacaoValorID != EFormaContratacao.SÓCIO)
                AdicionarQuebraDeRegra("Obrigatório informar o valor do campo prolabore/remuneração!");

            if (salarioMinimo == 0 && validarProlaboreOuRemuneracaoComSalarioMinimo)
                AdicionarQuebraDeRegra("Obrigatório informar o salário mínimo!");

            //Tarefa 53050
            //if (ProlaboreRemuneracao.HasValue && ProlaboreRemuneracao.Value < salarioMinimo && FormaContratacaoValorID != EFormaContratacao.SÓCIO && validarProlaboreOuRemuneracaoComSalarioMinimo)
            if (ProlaboreRemuneracao.HasValue && ProlaboreRemuneracao.Value < salarioMinimo && FormaContratacaoValorID != EFormaContratacao.SÓCIO && (validarProlaboreOuRemuneracaoComSalarioMinimo || validarSalarioMinimoPorServico))
                AdicionarQuebraDeRegra($"O valor da(o) prolabore/remuneração não pode ser menor que o salário mínimo de {salarioMinimo:C}!");

            if (tituloProfissional != null && VinculoEmpregaticioValorID != EVinculoEmpregaticio.SÓCIO && validarProlaboreOuRemuneracaoComSalarioMinimo)
            {
                if (tituloProfissional.EhDeEngenhariaComNivelGraduacao() && FormaContratacaoValorID == EFormaContratacao.CLT)
                {
                    if (CargaHorariaTrabalhoDiaria == 8 && ProlaboreRemuneracao < salarioMinimo * 9)
                        AdicionarQuebraDeRegra($"O valor da(o) prolabore/remuneração não pode ser menor que {salarioMinimo * 9:C} quando o profissional for um ENGENHEIRO(A), a carga horária de trabalho diária for 8 e a forma de contratação for do tipo CLT!");

                    if (new int?[] { 4, 6 }.Contains(CargaHorariaTrabalhoDiaria) && ProlaboreRemuneracao < salarioMinimo * 6)
                        AdicionarQuebraDeRegra($"O valor da(o) prolabore/remuneração não pode ser menor que {salarioMinimo * 6:C} quando o profissional for um ENGENHEIRO(A), a carga horária de trabalho diária for 4 ou 6 e a forma de contratação for do tipo CLT!");

                    if (CargaHorariaTrabalhoDiaria == 2 && ProlaboreRemuneracao < salarioMinimo * 2)
                        AdicionarQuebraDeRegra($"O valor da remuneração não pode ser menor que {salarioMinimo * 2:C} quando o profissional for um ENGENHEIRO(A), a carga horária de trabalho diária for 2 e a forma de contratação for do tipo CLT e o serviço for '{EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial} ou {EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial}'!");
                }
            }

            if (!CargoDesempenhoValorID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar o cargo que desempenha!");

            if (!VinculoEmpregaticioValorID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar o vínculo empregatício!");

            //TFS 3115
            //if (string.IsNullOrWhiteSpace(NumeroArt))
            if (DeveInformarART(servicoPJ, pessoaJuridica as EmpresaSistema) && string.IsNullOrWhiteSpace(NumeroArt))
                AdicionarQuebraDeRegra("Obrigatório informar a ART de cargo/função!");


            if (servicoPJ == EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica)
            {
                if(Art == null)
                    AdicionarQuebraDeRegra($"Informe a ART de cargo e função do(a) {ResponsavelTecnico?.Nome}!");
                else
                {
                    Art.VerificaSeEstaComSituacao(ESituacaoART.ATIVA);
                    Art.VerificaSePertenceAoProfissional(ProfissionalSistemaID);
                    if (!Art.EhValido)
                        AdicionarQuebrasDeRegra(Art.ObterMensagens());
                }
            }

            if (profissionalSistema != null
                && (new[] { EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial, EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial }.Contains((EServicoPessoaJuridica)SolicitacaoPessoaJuridica.Solicitacao.ServicoID)
                    || EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico == (EServicoPessoaJuridica)SolicitacaoPessoaJuridica.Solicitacao.ServicoID && ((EmpresaSistema)pessoaJuridica).EhEmpresaEspecial))
            {
                profissionalSistema.VerificaSePossuiEnderecoEmMS();
                if (!profissionalSistema.EhValido)
                {
                    AdicionarMensagens(profissionalSistema.ObterMensagens());
                    EhValido = false;
                    return;
                }
            }

            //if (!RequerExcepcionalidade || !VincularSolicitacaoExcepcionalidade) return;

            //if (!SolicitacaoExcepcionalidadeID.HasValue) AdicionarQuebraDeRegra("Obrigatório informar a Solicitação de Excepcionalidade!");
        }
    }
}