using System;
using System.Collections.Generic;
using System.IO;
using GestorClientesApp.Models;
using GestorClientesApp.Interfaces;
using GestorClientesApp.Utils;

namespace GestorClientesApp.DataAccess
{
    // Esta clase hereda/implementa la interfaz IClienteRepository
    public class CsvRepository : IClienteRepository
    {
        private int _erroresEncontrados = 0;

        public List<Cliente> ObtenerTodos()
        {
            var listaClientes = new List<Cliente>();
            _erroresEncontrados = 0; // Reiniciamos el contador cada vez que leemos

            // Usamos la ruta que guardamos en nuestra clase de utilidades
            string ruta = Configuracion.RutaArchivoCsv;

            if (!File.Exists(ruta))
            {
                // Si el archivo no existe aún, devolvemos la lista vacía para no romper el programa
                return listaClientes;
            }

            try
            {
                string[] lineas = File.ReadAllLines(ruta);

                // Empezamos el bucle en 1 para saltar la cabecera (id, nombre, email, ciudad, edad)
                for (int i = 1; i < lineas.Length; i++)
                {
                    string linea = lineas[i];

                    // Si hay una línea totalmente en blanco, la saltamos
                    if (string.IsNullOrWhiteSpace(linea)) continue;

                    string[] columnas = linea.Split(',');

                    try
                    {
                        // Validación 1: El archivo tiene al menos 5 columnas
                        if (columnas.Length < 5) throw new Exception();

                        int id = int.Parse(columnas[0].Trim());
                        string nombre = columnas[1].Trim();
                        string email = columnas[2].Trim();
                        string ciudad = columnas[3].Trim();
                        int edad = int.Parse(columnas[4].Trim());

                        // Validación 2: Que no haya dejado campos de texto vacíos
                        if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(ciudad))
                        {
                            throw new Exception();
                        }

                        // Si sobrevivió a todas las validaciones, es un registro válido
                        // Pasa las variables en minúscula directamente al constructor
                        listaClientes.Add(new Cliente(id, nombre, email, ciudad, edad));
                    }
                    catch
                    {
                        // Entra aquí si falla algo (ej: falta una coma, la edad dice "veinte" en letras, faltan datos).
                        // Sumamos silenciosamente el error y el programa continúa.
                        _erroresEncontrados++;
                    }
                }
            }
            catch (Exception)
            {
                // Entra aquí si hay un error mayor (el archivo está siendo usado por otro programa, falta de permisos, etc.)
            }

            return listaClientes;
        }

        public int ObtenerTotalErrores()
        {
            return _erroresEncontrados;
        }
    }
}