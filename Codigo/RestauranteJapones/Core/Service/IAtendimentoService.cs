using Core;

namespace Core.Service
{
    public interface IAtendimentoService
    {
        Atendimento Iniciar(int idMesa);
        Atendimento? Get(int id);
        IEnumerable<Atendimento> GetAtivos();
        int AdicionarPedido(int idAtendimento, uint idGarcom, IEnumerable<Pedidoitemcardapio> itens);
        void Finalizar(int id);
        void Cancelar(int id);
    }
}
