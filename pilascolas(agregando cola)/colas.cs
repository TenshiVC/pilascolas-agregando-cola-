using System;

namespace Arreglos
{
    internal class Colas
    {
        private string[] _cola;
        private int _frente;
        private int _final;
        private int _tamaño;
        private int _capacidad;

        public Colas(int capacidad)
        {
            _capacidad = capacidad;
            _cola = new string[capacidad];
            _frente = 0;
            _final = -1;
            _tamaño = 0;
        }

        public void Encolar(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new Exception("No se ha especificado valor.");

            if (_tamaño == _capacidad)
                throw new Exception("Cola llena");

            _final = (_final + 1) % _capacidad;
            _cola[_final] = valor;
            _tamaño++;
        }

        public void Desencolar()
        {
            if (_tamaño == 0)
                throw new Exception("Cola vacía");

            _cola[_frente] = "";
            _frente = (_frente + 1) % _capacidad;
            _tamaño--;
        }

        public string ObtenerDatos()
        {
            if (_tamaño == 0)
                return "Cola vacía";

            string datos = "";

            for (int i = 0; i < _tamaño; i++)
            {
                int index = (_frente + i) % _capacidad;
                datos += _cola[index];

                if (i < _tamaño - 1)
                    datos += ",";
            }

            return datos;
        }
    }
}