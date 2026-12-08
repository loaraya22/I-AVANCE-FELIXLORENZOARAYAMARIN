using System;

namespace CafeteriaElEspumoso.Entidades
{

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

        
        public decimal CalcularDescuento(decimal subtotal)
        {
            return Math.Round(subtotal * porcentajeDescuento / 100m, 2, MidpointRounding.AwayFromZero);
        }

        public override string ObtenerResumen()
        {
            return base.ObtenerResumen() + " - Descuento: " + porcentajeDescuento + "%";
        }

       
        public override string ToString()
        {
            return NombreCompleto;
        }
    }
}
