using System;
using System.Collections.Generic;
using System.Linq;
using GestorClientesApp.Models;
using GestorClientesApp.Interfaces;

namespace GestorClientesApp.Controllers
{
    /// <summary>
    /// Controlador responsable de orquestar la lógica de negocio para la entidad Cliente.
    /// Actúa como intermediario entre la capa de presentación y la capa de acceso a datos.
    /// </summary>
    public class ClienteController
    {
        private readonly IClienteRepository _repository;
        private List<Cliente> _clientesCache;

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="ClienteController"/>.
        /// </summary>
        /// <param name="repository">Instancia concreta que implementa el acceso a datos mediante <see cref="IClienteRepository"/>.</param>
        /// <exception cref="ArgumentNullException">Se lanza si el repositorio inyectado es nulo.</exception>
        public ClienteController(IClienteRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _clientesCache = new List<Cliente>();
        }

        /// <summary>
        /// Extrae los registros desde la capa de datos y los almacena en la caché local del controlador.
        /// </summary>
        public void CargarDatos()
        {
            _clientesCache = _repository.ObtenerTodos();
        }

        /// <summary>
        /// Obtiene la cantidad de registros corruptos o inválidos descartados durante el proceso de extracción.
        /// </summary>
        /// <returns>Un valor entero con el total de errores de formato.</returns>
        public int ObtenerTotalErrores()
        {
            return _repository.ObtenerTotalErrores();
        }

        /// <summary>
        /// Realiza una búsqueda exacta sobre la colección de clientes en memoria utilizando el identificador.
        /// </summary>
        /// <param name="id">Identificador único del cliente.</param>
        /// <returns>Una colección que contiene el <see cref="Cliente"/> coincidente, o una colección vacía si no existe.</returns>
        public List<Cliente> BuscarPorId(int id)
        {
            return _clientesCache.Where(c => c.Id == id).ToList();
        }

        /// <summary>
        /// Filtra los registros de clientes según la ciudad de residencia especificada.
        /// La evaluación ignora las diferencias entre mayúsculas y minúsculas (Case-Insensitive).
        /// </summary>
        /// <param name="ciudad">Cadena de texto con el nombre de la ciudad.</param>
        /// <returns>Una lista de tipo <see cref="Cliente"/> filtrada por el criterio establecido.</returns>
        public List<Cliente> ListarPorCiudad(string ciudad)
        {
            if (string.IsNullOrWhiteSpace(ciudad))
                return new List<Cliente>();

            return _clientesCache
                .Where(c => c.Ciudad.Equals(ciudad, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        /// <summary>
        /// Aplica un algoritmo de ordenamiento ascendente sobre la colección actual de clientes utilizando la edad como pivote.
        /// </summary>
        /// <returns>Una lista ordenada de objetos <see cref="Cliente"/>.</returns>
        public List<Cliente> ListarOrdenadosPorEdad()
        {
            return _clientesCache.OrderBy(c => c.Edad).ToList();
        }
    }
}