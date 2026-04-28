using GestorClientesApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestorClientesApp.Interfaces
{
    public interface IClienteRepository
    {
        List<Cliente> ObtenerTodos();
        int ObtenerTotalErrores();
    }
}