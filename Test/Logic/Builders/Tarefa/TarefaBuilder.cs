namespace Test.Logic.Builders.Tarefa
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Tarefa;
    internal class TarefaBuilder
    {
        private int _tarefaID;
        private int _areaOrigemID;
        private int _areaDestinoID;
        private int _servicoID;
        private ESituacaoTarefa _situacaoValorID;
        private EPrioridade _prioridadeValorID;
        private int? _empresaProfissionalPessoaID;
        private string _descricao;
        private DateTime _dataAbertura;
        private DateTime _dataPrevisaoAtendimento;
        private string _contato;
        private bool _ehOrigemExterna;
        private bool _possuiAnexo;
        private bool _encerradaLida;
        private int? _ultimoApontamentoID;
        private DateTime dataCadastro;
        private int usuarioCadastroID;

        private Area _areaOrigem;
        private Area _areaDestino;
        private Pessoa _pessoa;
        private Servico _servico;
        private Apontamento _ultimoApontamento;
        private readonly List<Apontamento> _apontamentos = new List<Apontamento>();
        private readonly List<TarefaClassificacao> _classificacoes = new List<TarefaClassificacao>();
        private readonly List<TarefaAnotacao> _anotacoes = new List<TarefaAnotacao>();
        private readonly List<Anexo> _anexos = new List<Anexo>();

        internal static TarefaBuilder CriarUmaNovaTarefa()
        {
            return new TarefaBuilder();
        }

        internal TarefaBuilder ComTarefaID(int tarefaID)
        {
            _tarefaID = tarefaID;
            return this;
        }

        internal TarefaBuilder ComAreaOrigemID(int areaOrigemID)
        {
            _areaOrigemID = areaOrigemID;
            return this;
        }

        internal TarefaBuilder ComAreaOrigem(Area areaOrigem)
        {
            _areaOrigem = areaOrigem;
            _areaOrigemID = areaOrigem.AreaID;
            return this;
        }

        internal TarefaBuilder ComAreaDestinoID(int areaDestinoID)
        {
            _areaDestinoID = areaDestinoID;
            return this;
        }

        internal TarefaBuilder ComAreaDestino(Area areaDestino)
        {
            _areaDestino = areaDestino;
            _areaDestinoID = areaDestino.AreaID;
            return this;
        }

        internal TarefaBuilder ComServicoID(int servicoID)
        {
            _servicoID = servicoID;
            return this;
        }

        internal TarefaBuilder ComServico(Servico servico)
        {
            _servico = servico;
            _servicoID = servico.ServicoID;
            return this;
        }

        internal TarefaBuilder ComSituacao(ESituacaoTarefa situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal TarefaBuilder ComPrioridade(EPrioridade prioridadeValorID)
        {
            _prioridadeValorID = prioridadeValorID;
            return this;
        }

        internal TarefaBuilder ComEmpresaProfissionalPessoaID(int empresaProfissionalPessoaID)
        {
            _empresaProfissionalPessoaID = empresaProfissionalPessoaID;
            return this;
        }

        internal TarefaBuilder ComPessoa(Pessoa pessoa)
        {
            _pessoa = pessoa;
            _empresaProfissionalPessoaID = pessoa.PessoaID;
            return this;
        }

        internal TarefaBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal TarefaBuilder ComDataAbertura(DateTime dataAbertura)
        {
            _dataAbertura = dataAbertura;
            return this;
        }

        internal TarefaBuilder ComDataPrevisaoAtendimento(DateTime dataPrevisaoAtendimento)
        {
            _dataPrevisaoAtendimento = dataPrevisaoAtendimento;
            return this;
        }

        internal TarefaBuilder ComContato(string contato)
        {
            _contato = contato;
            return this;
        }

        internal TarefaBuilder SendoDeOrigemExterna()
        {
            _ehOrigemExterna = true;
            return this;
        }

        internal TarefaBuilder PossuindoAnexo()
        {
            _possuiAnexo = true;
            return this;
        }

        internal TarefaBuilder SendoEncerradaLida()
        {
            _encerradaLida = true;
            return this;
        }

        internal TarefaBuilder ComUltimoApontamentoID(int ultimoApontamentoID)
        {
            _ultimoApontamentoID = ultimoApontamentoID;
            return this;
        }


        internal TarefaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID= usuarioCadastroID;
            return this;
        }
        internal TarefaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }
        internal TarefaBuilder ComUltimoApontamento(Apontamento ultimoApontamento)
        {
            _ultimoApontamento = ultimoApontamento;
            _ultimoApontamentoID = ultimoApontamento.ApontamentoID;
            return this;
        }

        internal TarefaBuilder AdicionarApontamento(Apontamento apontamento)
        {
            _apontamentos.Add(apontamento);
            return this;
        }

        internal TarefaBuilder AdicionarClassificacao(TarefaClassificacao classificacao)
        {
            _classificacoes.Add(classificacao);
            return this;
        }

        internal TarefaBuilder AdicionarAnotacao(TarefaAnotacao anotacao)
        {
            _anotacoes.Add(anotacao);
            return this;
        }

        internal TarefaBuilder AdicionarAnexo(Anexo anexo)
        {
            _anexos.Add(anexo);
            return this;
        }

        internal Domain.Logic.Entities.Tarefa.Tarefa Criar()
        {
            return new Domain.Logic.Entities.Tarefa.Tarefa
            {
                Anexos = _anexos,
                Anotacoes = _anotacoes,
                Apontamentos = _apontamentos,
                AreaDestino = _areaDestino,
                AreaDestinoID = _areaDestinoID,
                AreaOrigem = _areaOrigem,
                AreaOrigemID = _areaOrigemID,
                Classificacoes = _classificacoes,
                Contato = _contato,
                DataAbertura = _dataAbertura,
                DataCadastro = dataCadastro,
                DataPrevisaoAtendimento = _dataPrevisaoAtendimento,
                Descricao = _descricao,
                EhOrigemExterna = _ehOrigemExterna,
                EmpresaProfissionalPessoaID = _empresaProfissionalPessoaID,
                EncerradaLida = _encerradaLida,
                Pessoa = _pessoa,
                PossuiAnexo = _possuiAnexo,
                PrioridadeValorID = _prioridadeValorID,
                Servico = _servico,
                ServicoID = _servicoID,
                SituacaoValorID = _situacaoValorID,
                TarefaID = _tarefaID,
                UsuarioCadastroID = usuarioCadastroID,
                UltimoApontamento = _ultimoApontamento,
                UltimoApontamentoID = _ultimoApontamentoID
            };
        }
    }
}