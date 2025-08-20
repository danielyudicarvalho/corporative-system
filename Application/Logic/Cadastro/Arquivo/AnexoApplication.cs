namespace Application.Logic.Cadastro.Arquivo
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Anexo;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro.Arquivo;
    using System;
    using System.Collections.Generic;
    using ViewModel.Cadastro.Arquivo.Anexo.Sumario;

    public class AnexoApplication : BaseApplication<Anexo>, IAnexoApplication
    {
        private readonly IAnexoService _anexoService;
        private readonly ISumarioAnexoRepository _sumarioAnexoRepository;

        public AnexoApplication(IAnexoService anexoService, ISumarioAnexoRepository sumarioAnexoRepository)
        {
            _anexoService = anexoService;
            _sumarioAnexoRepository = sumarioAnexoRepository;
        }

        public List<Anexo> ObterAtivosPorChaveENomeTabela(int chavePrimaria, string nomeClass)
        {
            return _anexoService.ObterAtivosPorChaveENomeTabela(chavePrimaria, nomeClass);
        }

        public List<Anexo> ObterAtivosSemArquivoPorChaveENomeTabela(int chavePrimaria, string nomeClass)
        {
            return _anexoService.ObterAtivosSemArquivoPorChaveENomeTabela(chavePrimaria, nomeClass);
        }

        public Anexo ObterAtivoPorChaveENomeTabela(int chavePrimaria, string nomeClass)
        {
            return _anexoService.ObterAtivoPorChaveENomeTabela(chavePrimaria, nomeClass);
        }

        public Anexo ObterPorArquivoID(Guid arquivoID)
        {
            return _anexoService.ObterPorArquivoID(arquivoID);
        }

        public string ObterAnexoPdfBase64PorArquivoID(Guid arquivoID)
        {
            return _anexoService.ObterAnexoPdfBase64PorArquivoID(arquivoID);
        }

        public void Inserir(Anexo anexo, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            _anexoService.Inserir(anexo, nomeBanco, usuarioLogado);
        }

        public void Editar(Anexo anexo, UsuarioLogado usuarioLogado)
        {
            _anexoService.Editar(anexo, usuarioLogado);
        }

        public void Cancelar(Guid arquivoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _anexoService.Cancelar(arquivoID, usuarioLogado);
        }

        public SumarioAnexoViewModel ObterSumarioPorArquivoID(Guid arquivoID)
        {
            return Mapper.Map<SumarioAnexoViewModel>(_sumarioAnexoRepository.ObterPorArquivoID(arquivoID));
        }

        public List<SumarioAnexoViewModel> ObterSumarioPorChaveENomeTabela(int chavePrimaria, string nomeClass)
        {
            return Mapper.Map<List<SumarioAnexoViewModel>>(_sumarioAnexoRepository.ObterAtivosPorChaveENomeTabela(chavePrimaria, nomeClass));
        }
    }
}