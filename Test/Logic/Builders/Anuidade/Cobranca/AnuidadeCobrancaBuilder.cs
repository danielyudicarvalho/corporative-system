namespace Test.Logic.Builders.Anuidade.Cobranca
{
    using Castle.Components.DictionaryAdapter;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Anuidade.Cobranca;
    using Domain.Logic.Entities.Anuidade.Cobranca;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Processo.Administrativo;
    using System;
    using System.Collections.Generic;

    internal class AnuidadeCobrancaBuilder
    {
        private int _anuidadeCobrancaID;
        private int _processoAdministrativoID;
        private int? _profissionalSistemaID;
        private int? _empresaSistemaID;
        private string _justificativa;
        private int? _processoMotivoID;
        private ENovaAcaoAnuidadeCobranca? _novaAcaoValorID;
        private ESituacaoAnuidadeCobranca _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private int? _usuarioAtualizacaoID;
        private DateTime? _dataAtualizacao;
        private ProfissionalSistema _profissionalSistema;
        private EmpresaSistema _empresaSistema;
        private ProcessoAdministrativo _processoAdministrativo;
        private readonly List<AnuidadeCobrancaExercicio> _exercicios = new EditableList<AnuidadeCobrancaExercicio>();

        internal static AnuidadeCobrancaBuilder CriarUmaNovaAnuidadeCobranca()
        {
            return new AnuidadeCobrancaBuilder();
        }

        internal AnuidadeCobrancaBuilder AdicionarExercicio(AnuidadeCobrancaExercicio exercicio)
        {
            _exercicios.Add(exercicio);
            return this;
        }

        internal AnuidadeCobrancaBuilder ComAnuidadeCobrancaID(int anuidadeCobrancaID)
        {
            _anuidadeCobrancaID = anuidadeCobrancaID;
            return this;
        }

        internal AnuidadeCobrancaBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            _processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        internal AnuidadeCobrancaBuilder ComProcessoAdministrativo(ProcessoAdministrativo processoAdministrativo)
        {
            _processoAdministrativo = processoAdministrativo;
            _processoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            return this;
        }

        internal AnuidadeCobrancaBuilder ComProfissionalSistemaID(int profissionalSistemaID)
        {
            _profissionalSistemaID = profissionalSistemaID;
            return this;
        }

        internal AnuidadeCobrancaBuilder ComProfissionalSistema(ProfissionalSistema profissionalSistema)
        {
            _profissionalSistema = profissionalSistema;
            _profissionalSistemaID = profissionalSistema.PessoaID;
            return this;
        }

        internal AnuidadeCobrancaBuilder ComEmpresaSistemaID(int empresaSistemaID)
        {
            _empresaSistemaID = empresaSistemaID;
            return this;
        }

        internal AnuidadeCobrancaBuilder ComEmpresaSistema(EmpresaSistema empresaSistema)
        {
            _empresaSistema = empresaSistema;
            _empresaSistemaID = empresaSistema.PessoaID;
            return this;
        }

        internal AnuidadeCobrancaBuilder ComJustificativa(string justificativa)
        {
            _justificativa = justificativa;
            return this;
        }

        internal AnuidadeCobrancaBuilder ComProcessoMotivoID(int processoMotivoID)
        {
            _processoMotivoID = processoMotivoID;
            return this;
        }

        internal AnuidadeCobrancaBuilder ComSituacaoValorID(ESituacaoAnuidadeCobranca situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal AnuidadeCobrancaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal AnuidadeCobrancaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal AnuidadeCobrancaBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal AnuidadeCobrancaBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal AnuidadeCobrancaBuilder ComNovaAcao(ENovaAcaoAnuidadeCobranca novaAcaoValorID)
        {
            _novaAcaoValorID = novaAcaoValorID;
            return this;
        }

        internal AnuidadeCobranca Criar()
        {
            return new AnuidadeCobranca
            {
                AnuidadeCobrancaID = _anuidadeCobrancaID,
                ProcessoAdministrativoID = _processoAdministrativoID,
                ProfissionalSistemaID = _profissionalSistemaID,
                EmpresaSistemaID = _empresaSistemaID,
                Justificativa = _justificativa,
                ProcessoMotivoID = _processoMotivoID,
                SituacaoValorID = _situacaoValorID,
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                DataAtualizacao = _dataAtualizacao,
                Exercicios = _exercicios,
                ProfissionalSistema = _profissionalSistema,
                EmpresaSistema = _empresaSistema,
                NovaAcaoValorID = _novaAcaoValorID,
                ProcessoAdministrativo = _processoAdministrativo
            };
        }
    }
}