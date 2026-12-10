namespace Core.Service
{
    public interface ITipoRestauranteService
    {
        uint Create(Tiporestaurante tipoRestaurante);
        void Edit(Tiporestaurante tipoRestaurante);
        bool Delete(uint id);
        Tiporestaurante Get(uint id);
        IEnumerable<Tiporestaurante> GetAll();
    }
}
