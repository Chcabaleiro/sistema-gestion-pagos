using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ExcepcionesPropias.Excepciones;
using LogicaNegocio.InterfacesDominio;
using Microsoft.EntityFrameworkCore;

namespace LogicaNegocio.ValueObjects
{
    public class NumeroRecibo : IValidable
    {
        public string Valor { get; private set; }

        protected NumeroRecibo() { }

        public NumeroRecibo(string valor)
        {
            Valor = valor;
            Validar();
        }

        public void Validar()
        {
            if (string.IsNullOrEmpty(Valor)) throw new DatosInvalidosException("El número de recibo es obligatorio");
            if (Valor.Length > 50) throw new DatosInvalidosException("El número de recibo no puede superar los 50 caracteres");
        }

        public override bool Equals(object? obj)
        {
            NumeroRecibo otro = obj as NumeroRecibo;
            if (otro == null) return false;
            return this.Valor == otro.Valor;
        }

    }
}
