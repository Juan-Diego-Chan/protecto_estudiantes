using System.Collections.Generic;
using Core.Entities;

namespace Application
{
    public interface IConsultarEstudiantes
    {
        List<Estudiante> ObtenerTodos();
    }
}