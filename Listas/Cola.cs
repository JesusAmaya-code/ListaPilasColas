using System;
using System.Collections.Generic;

namespace Listas
{
    internal class Cola
    {
        private List<string> _lista;

        public Cola()
        {
            _lista = new List<string>();
        }

        public void Agregar(string dato)
        {
            _lista.Add(dato);
        }

        public void Eliminar()
        {
            if (_lista.Count == 0)
            {
                throw new Exception("La cola está vacía");
            }

            _lista.RemoveAt(0);
        }

        public string ObtenerDatos()
        {
            string datos = string.Empty;
            foreach (var item in _lista)
            {
                datos += item + Environment.NewLine;
            }
            return datos;
        }
    }
}