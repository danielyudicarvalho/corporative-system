using System;
using System.Collections.Generic;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.Entities.Administracao;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Cadastro.Arquivo;
using Domain.Logic.Entities.Tarefa;

namespace Test.Logic.Builders.Tarefa
{
    internal class ApontamentoBuilder
    {
        private int _apontamentoID;
        private int _tarefaID;
        private ESituacao _situacaoValorApontamentoID;
        private ESituacaoAcaoApontamento _situacaoValorAcaoID;
        private EPrioridade? _prioridadeValorID;
        private int? _previsaoDeAtendimento;
        private int? _apontamentoPaiID;
        private int? _usuarioID;
        private int _areaID;
        private int? _servicoID;
        private int? _servicoAnteriorID;
        private DateTime _dataCadastro;
        private DateTime? _dataApontamento;
        private TimeSpan? _horaGastaApontamento;
        private string _descricao;
        private Domain.Logic.Entities.Tarefa.Tarefa _tarefa;
        private Servico _servico;
        private Servico _servicoAnterior;
        private Area _area;
        private Usuario _usuario;
        private Apontamento _apontamentoPai;
        private readonly List<Apontamento> _apontamentosFilhos = new List<Apontamento>();
        private readonly List<Anexo> _anexos = new List<Anexo>();

        internal static ApontamentoBuilder CriarUmNovoApontamento()
        {
            return new ApontamentoBuilder();
        }

        internal ApontamentoBuilder ComApontamentoID(int apontamentoID)
        {
            _apontamentoID = apontamentoID;
            return this;
        }

        internal ApontamentoBuilder ComTarefaID(int tarefaID)
        {
            _tarefaID = tarefaID;
            return this;
        }

        internal ApontamentoBuilder ComSituacaoApontamento(ESituacao situacaoValorApontamentoID)
        {
            _situacaoValorApontamentoID = situacaoValorApontamentoID;
            return this;
        }

        internal ApontamentoBuilder ComSituacaoAcao(ESituacaoAcaoApontamento situacaoValorAcaoID)
        {
            _situacaoValorAcaoID = situacaoValorAcaoID;
            return this;
        }

        internal ApontamentoBuilder ComPrioridade(EPrioridade prioridadeValorID)
        {
            _prioridadeValorID = prioridadeValorID;
            return this;
        }

        internal ApontamentoBuilder ComPrevisaoDeAtendimento(int previsaoDeAtendimento)
        {
            _previsaoDeAtendimento = previsaoDeAtendimento;
            return this;
        }

        internal ApontamentoBuilder ComApontamentoPaiID(int apontamentoPaiID)
        {
            _apontamentoPaiID = apontamentoPaiID;
            return this;
        }

        internal ApontamentoBuilder ComUsuarioID(int usuarioID)
        {
            _usuarioID = usuarioID;
            return this;
        }

        internal ApontamentoBuilder ComAreaID(int areaID)
        {
            _areaID = areaID;
            return this;
        }

        internal ApontamentoBuilder ComServicoID(int servicoID)
        {
            _servicoID = servicoID;
            return this;
        }

        internal ApontamentoBuilder ComServicoAnteriorID(int servicoAnteriorID)
        {
            _servicoAnteriorID = servicoAnteriorID;
            return this;
        }

        internal ApontamentoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ApontamentoBuilder ComDataApontamento(DateTime dataApontamento)
        {
            _dataApontamento = dataApontamento;
            return this;
        }

        internal ApontamentoBuilder ComHoraGastaApontamento(TimeSpan horaGastaApontamento)
        {
            _horaGastaApontamento = horaGastaApontamento;
            return this;
        }

        internal ApontamentoBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal ApontamentoBuilder ComTarefa(Domain.Logic.Entities.Tarefa.Tarefa tarefa)
        {
            _tarefa = tarefa;
            _tarefaID = tarefa.TarefaID;
            return this;
        }

        internal ApontamentoBuilder ComServico(Servico servico)
        {
            _servico = servico;
            _servicoID = servico.ServicoID;
            return this;
        }

        internal ApontamentoBuilder ComServicoAnterior(Servico servicoAnterior)
        {
            _servicoAnterior = servicoAnterior;
            _servicoAnteriorID = servicoAnterior.ServicoID;
            return this;
        }

        internal ApontamentoBuilder ComArea(Area area)
        {
            _area = area;
            _areaID = area.AreaID;
            return this;
        }

        internal ApontamentoBuilder ComUsuario(Usuario usuario)
        {
            _usuario = usuario;
            _usuarioID = usuario.UsuarioID;
            return this;
        }

        internal ApontamentoBuilder ComApontamentoPai(Apontamento apontamentoPai)
        {
            _apontamentoPai = apontamentoPai;
            return this;
        }

        internal ApontamentoBuilder AdicionarApontamentoFilho(Apontamento apontamentoFilho)
        {
            _apontamentosFilhos.Add(apontamentoFilho);
            return this;
        }

        internal ApontamentoBuilder AdicionarAnexo(Anexo anexo)
        {
            _anexos.Add(anexo);
            return this;
        }

        internal Apontamento Criar()
        {
            return new Apontamento
            {
                Anexos = _anexos,
                ApontamentoID = _apontamentoID,
                ApontamentoPai = _apontamentoPai,
                ApontamentoPaiID = _apontamentoPaiID,
                ApontamentosFilhos = _apontamentosFilhos,
                Area = _area,
                AreaID = _areaID,
                DataApontamento = _dataApontamento,
                DataCadastro = _dataCadastro,
                Descricao = _descricao,
                HoraGastaApontamento = _horaGastaApontamento,
                PrevisaoDeAtendimento = _previsaoDeAtendimento,
                PrioridadeValorID = _prioridadeValorID,
                Servico = _servico,
                ServicoAnterior = _servicoAnterior,
                ServicoAnteriorID = _servicoAnteriorID,
                ServicoID = _servicoID,
                SituacaoValorAcaoID = _situacaoValorAcaoID,
                SituacaoValorApontamentoID = _situacaoValorApontamentoID,
                Tarefa = _tarefa,
                TarefaID = _tarefaID,
                Usuario = _usuario,
                UsuarioID = _usuarioID
            };
        }
    }
}