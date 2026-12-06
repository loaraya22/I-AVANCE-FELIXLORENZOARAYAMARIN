using System;

namespace CafeteriaElEspumoso.Entidades
{
    /// <summary>
    /// Cliente de la cafetería. Hereda los datos personales de Persona.
    /// </summary>
    public class Cliente : Persona
    {
        private decimal porcentajeDescuento;

        public int ClienteID { get; set; }
        public DateTime FechaRegistro { get; set; }

        public decimal PorcentajeDescuento
        {
            get { return porcentajeDescuento; }
            set
            {
                if (value < 0 || value > 100)
                {
                    throw new ArgumentOutOfRangeException("PorcentajeDescuento",
                        "El descuento debe estar entre 0 y 100.");
                }
                porcentajeDescuento = value;
            }
        }

        /// <summary>Calcula el monto de descuento que le corresponde sobre un subtotal.</summary>
        public decimal CalcularDescuento(decimal subtotal)
        {
            return Math.Round(subtotal * porcentajeDescuento / 100m, 2, MidpointRounding.AwayFromZero);
        }

        public override string ObtenerResumen()
        {
            return base.ObtenerResumen() + " - Descuento: " + porcentajeDescuento + "%";
        }

        // Permite mostrar al cliente directamente en un ComboBox
        public override string ToString()
        {
            return NombreCompleto;
        }
    }
}
