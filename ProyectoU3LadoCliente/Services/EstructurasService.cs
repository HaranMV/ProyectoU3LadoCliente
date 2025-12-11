using ProyectoU3LadoCliente.Models.DTOs;
using ProyectoU3LadoCliente.Models.Entities;
using ProyectoU3LadoCliente.Repositories;

namespace ProyectoU3LadoCliente.Services
{
    public class EstructurasService
    {
        private readonly Repository<Estructuras> estructurasRepo;

        public EstructurasService(Repository<Estructuras> estructurasRepo)
        {
            this.estructurasRepo = estructurasRepo;
        }

        public IEnumerable<EstructuraDTO> GetInformacion()
        {
            return estructurasRepo.GetAll()
                .Select(e => new EstructuraDTO
                {
                    Id = e.Id,  
                    Titulo = e.Titulo,
                    Subtitulo = e.Subtitulo,
                    Descripcion = e.Descripcion,
                    Ejemplo = e.Ejemplo
                });
        }

    }
}
