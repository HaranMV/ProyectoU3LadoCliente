using System;
using System.Collections.Generic;

namespace ProyectoU3LadoCliente.Models.Entities;

public partial class Estructuras
{
    public int Id { get; set; }

    public string Titulo { get; set; } = null!;

    public string Subtitulo { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string Ejemplo { get; set; } = null!;
}
