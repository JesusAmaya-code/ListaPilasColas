using System;
using System.Collections.Generic;

namespace Listas
{
    internal class Pila
    {
        private List<string> _lista;

        public Pila()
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
                throw new Exception("La pila está vacía");
            }

            _lista.RemoveAt(_lista.Count - 1);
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