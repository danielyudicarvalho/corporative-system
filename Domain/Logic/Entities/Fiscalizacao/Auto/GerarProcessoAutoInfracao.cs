namespace Domain.Logic.Entities.Fiscalizacao.Auto
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Processo.Administrativo;
    using ConstantTypes.Processo.AutoInfracao;
    using Processo.Administrativo;
    using System.Collections.Generic;

    public partial class AutoInfracao
    {
        public void VerificaSePodeGerarProcesso()
        {
            if (SituacaoValorID != ESituacaoAutoInfracao.GERAR_PROCESSO)
            {
                AdicionarQuebraDeRegra($"Só é permitido gerar processo de autos que estejam com a situação {ESituacaoAutoInfracao.GERAR_PROCESSO.Descricao()}!");
                return;
            }
        }

        public ProcessoAdministrativo MontarProcessoAdministrativo(ETipoProcessoAutoInfracao tipoProcessoAutoInfracao, string emailAutuado, int usuarioID)
        {
            var processoAdministrativo = new ProcessoAdministrativo
            {
                NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Público________Interno,
                Assunto = $"{Protocolo.ProtocoloFormatado} - {tipoProcessoAutoInfracao.Descricao()}",
                AreaAtualID = (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA,
                AreaInteressadaID = (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA,
                AreaOrigemID = (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA,
                NaturezaProcessoAdministrativo = ENaturezaProcessoAdministrativo.Digital,
                Protocolo = Protocolo,
                ServicoID = (int)EServico.Auto_de_Infração,
                UsuarioRecebimentoAtualID = usuarioID,
                Interessados = new List<ProcessoAdmInteressado>
                {
                    new ProcessoAdmInteressado
                    {
                        CpfCnpj = CpfCnpj,
                        Nome = NomeAutuado,
                        Email = emailAutuado,
                        PessoaID = PessoaAutuadoID
                    }
                }
            };
            return processoAdministrativo;
        }
    }
}