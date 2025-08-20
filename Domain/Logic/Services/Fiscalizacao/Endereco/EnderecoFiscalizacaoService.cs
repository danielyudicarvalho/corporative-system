using Commons.Util;
using Domain.Architecture;
using Domain.Logic.Entities.Fiscalizacao;
using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Endereco;
using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Endereco;

namespace Domain.Logic.Services.Fiscalizacao.Endereco
{
    public class EnderecoFiscalizacaoService : BaseService<EnderecoFiscalizacao>, IEnderecoFiscalizacaoService
    {

        private readonly IEnderecoFiscalizacaoRepository repository;

        public EnderecoFiscalizacaoService(IEnderecoFiscalizacaoRepository repository) : base(repository)
        {
            this.repository = repository;
        }

        public EnderecoFiscalizacao AtualizarCoordenadaMaps(int enderecoFiscalizacaoID, decimal latitude, decimal longitude)
        {
            var endereco = repository.ObterPorID(enderecoFiscalizacaoID);

            if (endereco == null)
            {
                endereco = new EnderecoFiscalizacao();
                endereco.AdicionarMensagem("Endereço não encontrado", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                endereco.EhValido = false;
                return endereco;
            }

            endereco.AdicionarCoordenadaDD(latitude, longitude);

            if (endereco.EhValido)
                endereco.EhValido = repository.Atualizar(endereco);

            if (endereco.EhValido)
                endereco.AdicionarMensagem("Endereço atulizado com sucesso!", ETipoMensagem.SUCESSO);
            else
                endereco.AdicionarMensagem("Não foi possível atualizar o endereço!", ETipoMensagem.ERRO);

            return endereco;
        }

        public EnderecoFiscalizacao AtualizarEnderecoNaoEncontradoNoGoogleMaps(int enderecoFiscalizacaoID)
        {
            var endereco = repository.ObterPorID(enderecoFiscalizacaoID);

            if (endereco == null)
            {
                endereco = new EnderecoFiscalizacao();
                endereco.AdicionarMensagem("Endereço não encontrado", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                endereco.EhValido = false;
                return endereco;
            }
            endereco.NaoEncontradoNoGoogle = true;
            endereco.EhValido = repository.Atualizar(endereco);

            if (endereco.EhValido)
                endereco.AdicionarMensagem("Endereço atulizado com sucesso!", ETipoMensagem.SUCESSO);
            else
                endereco.AdicionarMensagem("Não foi possível atualizar o endereço!", ETipoMensagem.ERRO);

            return endereco;
        }


        public EnderecoFiscalizacao AtualizarEndereco(EnderecoFiscalizacao enderecoFiscalizacao)
        {
            var endereco = repository.ObterPorID(enderecoFiscalizacao.EnderecoFiscalizacaoID);

            if (endereco == null)
            {
                endereco = new EnderecoFiscalizacao();
                endereco.AdicionarMensagem("Endereço não encontrado", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                endereco.EhValido = false;
                return endereco;
            }

            endereco.Atualizar(enderecoFiscalizacao);

            if (endereco.EhValido)
                endereco.EhValido = repository.Atualizar(endereco);

            if (endereco.EhValido)
                endereco.AdicionarMensagem("Endereço atulizado com sucesso!", ETipoMensagem.SUCESSO);
            else
                endereco.AdicionarMensagem("Não foi possível atualizar o endereço!", ETipoMensagem.ERRO);

            return endereco;
        }
    }
}
