namespace Domain.Logic.Entities.Cadastro
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using Fiscalizacao.Auto;
    using Fiscalizacao.Comunicado;
    using Processo.Administrativo;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class Protocolo : BaseEntity
    {
        public Protocolo()
        {
            DataCadastro = Now;
        }

        public Protocolo(ETipoProtocolo tipoProtocolo)
        {
            Tipo = Funcoes.DescricaoEnum(tipoProtocolo);
            TipoProtocoloValorID = tipoProtocolo;
            DataCadastro = Now;
        }

        public Protocolo(ETipoProtocolo tipoProtocolo, long protocoloPaiID)
        {
            ProtocoloPaiID = protocoloPaiID;
            Tipo = Funcoes.DescricaoEnum(tipoProtocolo);
            TipoProtocoloValorID = tipoProtocolo;
            DataCadastro = Now;
        }

        public long ProtocoloID { get; set; }
        public string NumeroProtocolo { get; set; }
        public string Tipo { get; set; }
        public ETipoProtocolo TipoProtocoloValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public long? ProtocoloPaiID { get; set; }

        public virtual Protocolo ProtocoloPai { get; set; }

        public virtual ICollection<Protocolo> ProtocolosFilhos { get; set; } = new List<Protocolo>();
        public virtual ICollection<ComunicadoFiscalizacao> Comunicados { get; set; } = new List<ComunicadoFiscalizacao>();
        public virtual ICollection<AutoInfracao> AutosDeInfracao { get; set; } = new List<AutoInfracao>();
        public virtual ICollection<ProcessoAdministrativo> ProcessosAdministrativos { get; set; } = new List<ProcessoAdministrativo>();

        public string ProtocoloFormatado => $"{Tipo}{NumeroProtocolo.FormatarProtocolo()}";

        public void PodeApresentarDefesaRecurso()
        {
            if (Comunicados.Any())
            {
                var comunicado = Comunicados.Last();
                EhValido = comunicado.PodeApresentarDefesa;

                if (!EhValido) AdicionarMensagem($"Não é possível apresentar defesa para o comunicado nº {ProtocoloFormatado} pois o mesmo está com a situação '{comunicado.SituacaoValorID.Descricao()}'!", ETipoMensagem.INFORMATIVO);

                return;
            }

            if (AutosDeInfracao.Any())
            {
                var autoInfracao = AutosDeInfracao.Last();
                EhValido = autoInfracao.PodeApresentarDefesa;

                if (!EhValido) AdicionarMensagem($"Não é possível apresentar defesa para o auto de infração nº {ProtocoloFormatado} pois o mesmo está com a situação '{autoInfracao.SituacaoValorID.Descricao()}'!", ETipoMensagem.INFORMATIVO);

                return;
            }

            AdicionarMensagem($"Protocolo com o nº {ProtocoloFormatado} de {TipoProtocoloValorID.Descricao()} não pode apresentar defesa!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            EhValido = false;
        }

        public bool PessoaNotificadaAutuadaEhDoSistema()
        {
            if (Comunicados.Any())
            {
                var comunicado = Comunicados.Last();
                return comunicado.EhDoSistema;
            }

            if (!AutosDeInfracao.Any()) return false;

            var autoInfracao = AutosDeInfracao.Last();
            return autoInfracao.EhDoSistema;
        }

        public Pessoa ObterPessoaNotificadaAutuada()
        {
            if (Comunicados.Any())
            {
                var comunicado = Comunicados.Last();
                return comunicado.Pessoa;
            }

            if (!AutosDeInfracao.Any()) return null;

            var autoInfracao = AutosDeInfracao.Last();
            return autoInfracao.PessoaAutuada;
        }

        public string ObterCpfCnpjPessoaNotificadaAutuadaDefesaRecurso()
        {
            if (Comunicados.Any())
            {
                var comunicado = Comunicados.Last();
                return comunicado.Pessoa?.CpfCnpj ?? comunicado.CpfCnpj;
            }

            if (!AutosDeInfracao.Any()) return string.Empty;

            var autoInfracao = AutosDeInfracao.Last();
            return autoInfracao.PessoaAutuada?.CpfCnpj ?? autoInfracao.CpfCnpj;
        }

        public string ObterNomePessoaNotificadaAutuadaDefesaRecurso()
        {
            if (Comunicados.Any())
            {
                var comunicado = Comunicados.Last();
                return comunicado.Pessoa?.Nome ?? comunicado.Nome;
            }

            if (!AutosDeInfracao.Any()) return string.Empty;

            var autoInfracao = AutosDeInfracao.Last();
            return autoInfracao.PessoaAutuada?.Nome ?? autoInfracao.NomeAutuado;
        }

        public void PertenceAPessoaComOCpfCnpj(string cpfCnpj)
        {
            cpfCnpj = cpfCnpj.RemoveMascara();
            if (ObterCpfCnpjPessoaNotificadaAutuadaDefesaRecurso() == cpfCnpj) return;

            EhValido = false;
            AdicionarMensagem($"O protocolo nº {ProtocoloFormatado} não pertence ao proprietário {cpfCnpj.FormatarIeCpfCnpj()}!", ETipoMensagem.INFORMATIVO);
        }

        public override bool EstadoValido()
        {
            if (TipoProtocoloValorID <= 0 || string.IsNullOrEmpty(Tipo))
                AdicionarQuebraDeRegra("Informe o Tipo do Protocolo!");

            if (!string.IsNullOrEmpty(Tipo) && Tipo.Length != 1)
                AdicionarQuebraDeRegra("Tipo do Protocolo inválido!");

            return EhValido;
        }

        public override string ToString()
        {
            return ProtocoloFormatado;
        }
    }
}