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

        public int CantidadCuotas { get; set; } = 1;

        public decimal RecargoTarjetaPorcentaje { get; set; } = 0m;

        public decimal CalcularTotalTarjeta()
        {
            decimal subtotal = Detalles != null ? Detalles.Sum(d => d.Subtotal) : 0m;

            if (FormaPago == "EFECTIVO" && DescuentoEfectivoPorcentaje > 0m)
            {
                decimal descuento = subtotal * (DescuentoEfectivoPorcentaje / 100m);
                return subtotal - descuento;
            }

            if (FormaPago == "TARJETA CRÉDITO" && RecargoTarjetaPorcentaje > 0m)
            {
                decimal recargo = subtotal * (RecargoTarjetaPorcentaje / 100m);
                return subtotal + recargo;
            }

            return subtotal;
        }

        public decimal CalcularValorCuota()
        {
            int cuotas = CantidadCuotas > 0 ? CantidadCuotas : 1;
            return CalcularTotal() / cuotas;
        }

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