namespace Domain.Logic.Entities.Atendimento
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes.Atendimento;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class SolicitacaoPessoaJuridica : BaseEntity
    {
        public int SolicitacaoID { get; set; }
        public int? NumeroEmpregados { get; set; }
        public decimal? QuantidadeArt { get; set; }

        public virtual Solicitacao Solicitacao { get; set; }
        public virtual ICollection<SolicitacaoPessoaJuridicaItem> ResponsaveisTecnicos { get; set; } = new List<SolicitacaoPessoaJuridicaItem>();

        public void VerificaSePodeFinalizarRegistroPessoaJuridicaRegimeEmpresaEspecialOuRenovacaoRegistroEmpresaEspecial(decimal salarioMinimo)
        {
            if (!NumeroEmpregados.HasValue || NumeroEmpregados.Value <= 0)
                AdicionarQuebraDeRegra($"Obrigatório informar o Número de Empregados quando a solicitação for do tipo {((EServicoPessoaJuridica)Solicitacao.ServicoID).Descricao()}!");

            EstadoValido(salarioMinimo);
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public void EstadoValido(decimal salarioMinimo)
        {
            EstadoValido(salarioMinimo, true);
        }

        public void EstadoValidoSemValidarProlaboreOuRemuneracaoComSalarioMinimo()
        {
            EstadoValido(0, false);
        }

        private void EstadoValido(decimal salarioMinimo, bool validarProlaboreOuRemuneracaoComSalarioMinimo)
        {
            VerificaSeInformouResponsaveisTecnicos();
            if (!EhValido) return;

            if (!DeveValidarResponsavelTecnico()) return;

            foreach (var responsavelTecnico in ResponsaveisTecnicos)
            {
                var servicoPJ = (EServicoPessoaJuridica)Solicitacao.ServicoID;

                if (validarProlaboreOuRemuneracaoComSalarioMinimo)
                    responsavelTecnico.EstadoValido(servicoPJ, salarioMinimo);
                else
                    responsavelTecnico.EstadoValidoSemValidarProlaboreOuRemuneracaoComSalarioMinimo(servicoPJ);

                if (responsavelTecnico.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(responsavelTecnico.ObterMensagens());
            }
        }
        private bool DeveValidarResponsavelTecnico()
        {
            return new[]
            {
                EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços,
                EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio,

            }.Contains((EServicoPessoaJuridica)Solicitacao.ServicoID);
        }
        private void VerificaSeInformouResponsaveisTecnicos()
        {
            if (ResponsaveisTecnicos.Any()) return;

            AdicionarQuebraDeRegra($"Obrigatório informar ao menos um Responsável Técnico quando a solicitação for do tipo {((EServicoPessoaJuridica)Solicitacao.ServicoID).Descricao()}!");
        }
    }
}