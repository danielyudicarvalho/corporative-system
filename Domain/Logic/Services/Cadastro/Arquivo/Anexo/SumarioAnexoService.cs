namespace Domain.Logic.Services.Cadastro.Arquivo.Anexo
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Interfaces.Repository.Modules.Cadastro.Arquivo.Anexo;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using System;
    using System.Collections.Generic;

    public class SumarioAnexoService : BaseService<SumarioAnexo>, ISumarioAnexoService
    {
        private new readonly ISumarioAnexoRepository _repository;

        public SumarioAnexoService(ISumarioAnexoRepository repository) : base(repository)
        {
            _repository = repository;
        }

        public SumarioAnexo Inserir(Anexo anexo, UsuarioLogado usuarioLogado)
        {
            var sumario = new SumarioAnexo(anexo);

            if (!sumario.EstadoValido()) return sumario;

            if (!_repository.Inserir(sumario))
            {
                sumario.AdicionarMensagem("Não foi possível salvar o anexo!", ETipoMensagem.ERRO);
                sumario.EhValido = false;
            }

            return sumario;
        }

        public void Editar(SumarioAnexo sumarioAnexo, UsuarioLogado usuarioLogado)
        {
            if (!sumarioAnexo.EstadoValido()) return;

            sumarioAnexo.UsuarioAtualizacaoID = usuarioLogado.UsuarioID;
            sumarioAnexo.DataAtualizacao = DateTime.Now;

            if (_repository.Atualizar(sumarioAnexo))
                sumarioAnexo.AdicionarMensagem("Anexo atualizado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                sumarioAnexo.AdicionarMensagem("Não foi possível atualizar o anexo!", ETipoMensagem.ERRO);
                sumarioAnexo.EhValido = false;
            }
        }

        public SumarioAnexo Inserir(List<Anexo> anexos, UsuarioLogado usuarioLogado)
        {
            var sumario = new SumarioAnexo();

            foreach (var anexo in anexos)
            {
                sumario = new SumarioAnexo(anexo);

                if (!sumario.EstadoValido())
                    break;

                if (_repository.Inserir(sumario)) continue;


                sumario.EhValido = false;
                break;
            }
            if (!sumario.EhValido)
                sumario.AdicionarMensagem("Não foi possível salvar os anexos!", ETipoMensagem.ERRO);
            return sumario;
        }

        public SumarioAnexo Cancelar(int anexoID, UsuarioLogado usuarioLogado)
        {
            var anexo = _repository.ObterPorAnexoID(anexoID);
            return CancelarAnexo(anexo, usuarioLogado);
        }

        private SumarioAnexo CancelarAnexo(SumarioAnexo sumarioAnexo, UsuarioLogado usuarioLogado)
        {
            if (sumarioAnexo == null)
            {
                sumarioAnexo = new SumarioAnexo();

                sumarioAnexo.AdicionarMensagem("Sumario Anexo não encontrado", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                sumarioAnexo.EhValido = false;
                return sumarioAnexo;
            }

            if (usuarioLogado.UsuarioID == 0)
            {
                sumarioAnexo.AdicionarMensagem("Usuário não encontrado", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                sumarioAnexo.EhValido = false;
                return sumarioAnexo;
            }

            sumarioAnexo.SituacaoValorID = ESituacaoSumarioAnexo.CANCELADO;
            sumarioAnexo.UsuarioAtualizacaoID = usuarioLogado.UsuarioID;
            sumarioAnexo.UsuarioAtualizacao = usuarioLogado.Nome;

            if (!_repository.Atualizar(sumarioAnexo))
            {
                sumarioAnexo.AdicionarMensagem("Não foi possível remover o sumario do anexo!", ETipoMensagem.ERRO);
                sumarioAnexo.EhValido = false;
            }

            return sumarioAnexo;
        }
    }
}