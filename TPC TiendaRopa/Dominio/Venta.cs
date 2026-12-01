using System;
using System.Collections.Generic;
using System.Linq;

namespace Dominio
{
    public class Venta
    {
        public int Id { get; set; }

        public string TipoFactura { get; set; }

        public string NumeroComprobante { get; set; }

        public DateTime Fecha { get; set; }

        public Cliente Cliente { get; set; }

        public Usuario Vendedor { get; set; }

        public decimal DescuentoEfectivoPorcentaje { get; set; }

        public decimal Total { get; set; }

        public string FormaPago { get; set; }

        public string CAE { get; set; }

        public DateTime? VencimientoCAE { get; set; }

        public List<DetalleVenta> Detalles { get; set; }
            = new List<DetalleVenta>();

        public decimal CalcularTotal()
        {
            decimal subtotal = Detalles != null
                ? Detalles.Sum(d => d.Subtotal)
                : 0m;

            bool esEfectivo = !string.IsNullOrWhiteSpace(FormaPago) &&
                              FormaPago.Trim().ToLower().Contains("efectivo");

            if (esEfectivo && DescuentoEfectivoPorcentaje > 0m)
            {
                decimal porcentajeValido = DescuentoEfectivoPorcentaje;
                if (porcentajeValido > 100m) porcentajeValido = 100m;

                decimal descuento = subtotal * (porcentajeValido / 100m);
                Total = subtotal - descuento;
            }
            else
            {
                Total = subtotal;
            }

            return Total;
        }
    }
}