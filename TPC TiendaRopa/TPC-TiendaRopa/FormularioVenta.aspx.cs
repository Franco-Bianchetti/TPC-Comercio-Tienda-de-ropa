using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using Dominio;
using Negocio;

namespace TPC_TiendaRopa
{
    public partial class FormularioVenta : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ActualizarEstadoDescuento();

                btnCancelarEdicion.Enabled = false;

                cargarClientes();

                cargarProductos();

                Session["DetalleVenta"] =
                    new List<DetalleVenta>();

                Session["IndiceEdicion"] = null;

                actualizarGrilla();

                lblDescuento.Text = "$0,00";

                lblTotal.Text = "$0,00";

                string idProducto = Request.QueryString["idProducto"];

                int id;

                if (int.TryParse(idProducto, out id))
                {
                    ListItem productoSeleccionado =
                        ddlProducto.Items.FindByValue(id.ToString());

                    if (productoSeleccionado != null)
                    {
                        ddlProducto.SelectedValue = id.ToString();

                        cargarDatosProducto();
                    }
                }
            }
        }

        private void cargarClientes()
        {
            ClienteNegocio negocio =
                new ClienteNegocio();

            ddlCliente.DataSource =
                negocio.listar();

            ddlCliente.DataTextField =
                "NombreCompleto";

            ddlCliente.DataValueField =
                "Id";

            ddlCliente.DataBind();

            ddlCliente.Items.Insert(
                0,
                new ListItem(
                    "Seleccione cliente",
                    "0"));
        }

        private void cargarProductos()
        {
            ProductoNegocio negocio =
                new ProductoNegocio();

            ddlProducto.DataSource =
                negocio.listarConStock();

            ddlProducto.DataTextField =
                "DescripcionCompra";

            ddlProducto.DataValueField =
                "Id";

            ddlProducto.DataBind();

            ddlProducto.Items.Insert(
                0,
                new ListItem(
                    "Seleccione producto",
                    "0"));
        }

        protected void ddlProducto_SelectedIndexChanged(
            object sender,
            EventArgs e)
                {
                    cargarDatosProducto();
                }

                private void cargarDatosProducto()
                {
                    txtPrecioUnitario.Text = "";
                    txtStock.Text = "";

                    if (ddlProducto.SelectedValue == "0")
                        return;

                    VentaNegocio negocio = new VentaNegocio();

                    Producto producto = negocio.obtenerProducto(
                        int.Parse(ddlProducto.SelectedValue));

                    if (producto == null)
                        return;

                    txtStock.Text = producto.StockActual.ToString();

                    txtPrecioUnitario.Text =
                        producto.ObtenerPrecioVenta().ToString("0.00");
                }

        protected void ddlFormaPago_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            ActualizarEstadoPago();
            ActualizarEstadoDescuento();
            actualizarGrilla();
        }

        private void actualizarGrilla()
        {

            List<DetalleVenta> lista =
                Session["DetalleVenta"] as
                List<DetalleVenta>;

            if (lista == null)
            {
                lista = new List<DetalleVenta>();
            }

            gvDetalle.DataSource =
                lista;

            gvDetalle.DataBind();

            decimal subtotal =
                lista.Sum(x => x.Subtotal);

            lblSubtotal.Text =
                "$" + subtotal.ToString("N2");
            decimal porcentajeDescuento =
                    ObtenerPorcentajeDescuento();


            int cuotas = int.Parse(ddlCuotas.SelectedValue);
            decimal porcentajeRecargo = ObtenerPorcentajeRecargo();

            Venta ventaTemp = new Venta
            {
                FormaPago = ddlFormaPago.SelectedValue,
                DescuentoEfectivoPorcentaje = porcentajeDescuento,
                CantidadCuotas = cuotas,
                RecargoTarjetaPorcentaje = porcentajeRecargo,
                Detalles = lista
            };

            decimal totalFinal = ventaTemp.CalcularTotal();
            decimal descuento = subtotal > totalFinal ? subtotal - totalFinal : 0m;
            decimal recargo = totalFinal > subtotal ? totalFinal - subtotal : 0m;

            lblDescuento.Text = "$" + descuento.ToString("N2");
            lblRecargo.Text = "$" + recargo.ToString("N2");
            lblTotal.Text = "$" + totalFinal.ToString("N2");

            if (ddlFormaPago.SelectedValue == "TARJETA CRÉDITO")
            {
                decimal valorCuota = ventaTemp.CalcularValorCuota();
                lblValorCuota.Text = $"{cuotas} cuota(s) de ${valorCuota:N2}";
            }

        }


        private void limpiarFormulario()
        {
            ddlProducto.SelectedIndex = 0;

            txtCantidad.Text = "";

            txtPrecioUnitario.Text = "";

            txtStock.Text = "";
        }

        private void mostrarError(
            string mensaje)
        {
            lblError.CssClass =
                "text-danger";

            lblError.Text =
                mensaje;

            lblError.Visible =
                true;
        }

        private void mostrarExito(
            string mensaje)
        {
            lblError.CssClass =
                "text-success";

            lblError.Text =
                mensaje;

            lblError.Visible =
                true;
        }

        protected void btnAgregar_Click(
            object sender,
            EventArgs e)
        {
            lblError.Visible = false;

            if (ddlCliente.SelectedValue == "0")
            {
                mostrarError(
                    "Debe seleccionar un cliente.");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                    ddlTipoFactura.SelectedValue))
            {
                mostrarError(
                    "Debe seleccionar un tipo de factura.");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                    ddlFormaPago.SelectedValue))
            {
                mostrarError(
                    "Debe seleccionar una forma de pago.");

                return;
            }

            if (ddlProducto.SelectedValue == "0")
            {
                mostrarError(
                    "Debe seleccionar un producto.");

                return;
            }

            int cantidad;

            if (!int.TryParse(
                    txtCantidad.Text.Trim(),
                    out cantidad))
            {
                mostrarError(
                    "La cantidad debe ser numérica.");

                return;
            }

            if (cantidad <= 0)
            {
                mostrarError(
                    "La cantidad debe ser mayor a cero.");

                return;
            }



            VentaNegocio negocio =
                new VentaNegocio();

            Producto producto =
                negocio.obtenerProducto(
                    int.Parse(
                        ddlProducto.SelectedValue));

            if (producto == null)
            {
                mostrarError(
                    "No se encontró el producto.");

                return;
            }

            if (cantidad > producto.StockActual)
            {
                mostrarError(
                    "Stock insuficiente. Disponible: "
                    + producto.StockActual);

                return;
            }

            List<DetalleVenta> lista =
                Session["DetalleVenta"] as
                List<DetalleVenta>;

            if (lista == null)
            {
                lista = new List<DetalleVenta>();
            }

            int idProducto =
                producto.Id;

            object indiceEdicion =
                Session["IndiceEdicion"];

            if (indiceEdicion == null)
            {
                if (lista.Any(
                    x => x.Producto.Id ==
                         idProducto))
                {
                    mostrarError(
                        "El producto ya se encuentra agregado a la venta.");

                    return;
                }
            }

            DetalleVenta detalle =
                new DetalleVenta();

            detalle.Producto =
                producto;

            detalle.Cantidad =
                cantidad;

            detalle.PrecioUnitario =
                producto.ObtenerPrecioVenta();

            if (indiceEdicion != null)
            {
                lista[(int)indiceEdicion] =
                    detalle;

                Session["IndiceEdicion"] =
                    null;

                btnCancelarEdicion.Enabled =
                    false;

                btnAgregar.Text =
                    "Agregar";
            }
            else
            {
                lista.Add(detalle);
            }

            Session["DetalleVenta"] =
                lista;

            ddlCliente.Enabled = false;

            ddlTipoFactura.Enabled = false;

            ddlFormaPago.Enabled = true;

            actualizarGrilla();

            limpiarFormulario();

            lblError.Visible = false;


        }



        protected void btnCancelarEdicion_Click(
            object sender,
            EventArgs e)
        {
            Session["IndiceEdicion"] =
                null;

            btnCancelarEdicion.Enabled =
                false;

            btnAgregar.Text =
                "Agregar";

            limpiarFormulario();
        }

        protected void gvDetalle_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            List<DetalleVenta> lista =
                Session["DetalleVenta"] as
                List<DetalleVenta>;

            if (lista == null)
            {
                lista = new List<DetalleVenta>();
            }

            int indice =
                int.Parse(
                    e.CommandArgument.ToString());

            if (indice < 0 ||
                indice >= lista.Count)
                return;

            if (e.CommandName == "Eliminar")
            {
                lista.RemoveAt(indice);

                Session["DetalleVenta"] =
                    lista;

                if (lista.Count == 0)
                {
                    ddlCliente.Enabled = true;

                    ddlTipoFactura.Enabled = true;

                    ddlFormaPago.Enabled = true;
                }

                actualizarGrilla();

                return;
            }

            if (e.CommandName == "Editar")
            {
                DetalleVenta detalle =
                    lista[indice];

                ddlProducto.SelectedValue =
                    detalle.Producto.Id.ToString();

                txtCantidad.Text =
                    detalle.Cantidad.ToString();

                txtPrecioUnitario.Text =
                    detalle.PrecioUnitario
                        .ToString("0.00");

                txtStock.Text =
                    detalle.Producto.StockActual
                        .ToString();

                btnAgregar.Text =
                    "Guardar cambios";

                Session["IndiceEdicion"] =
                    indice;

                btnCancelarEdicion.Enabled =
                    true;
            }
        }

        protected void btnConfirmar_Click(
            object sender,
            EventArgs e)
        {
            List<DetalleVenta> lista =
                Session["DetalleVenta"] as List<DetalleVenta>;

            if (lista == null)
            {
                mostrarError(
                    "La venta está vacía.");

                return;
            }

            if (lista == null ||
                lista.Count == 0)
            {
                mostrarError(
                    "Debe agregar al menos un producto.");

                return;
            }

            if (ddlCliente.SelectedValue == "0")
            {
                mostrarError(
                    "Debe seleccionar un cliente.");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                    ddlTipoFactura.SelectedValue))
            {
                mostrarError(
                    "Debe seleccionar un tipo de factura.");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                    ddlFormaPago.SelectedValue))
            {
                mostrarError(
                    "Debe seleccionar una forma de pago.");

                return;
            }

            Venta venta =
                new Venta();

            venta.Fecha =
                DateTime.Now;

            venta.Cliente =
                new Cliente();

            venta.Cliente.Id =
                int.Parse(
                    ddlCliente.SelectedValue);

            if (Session["IdUsuario"] == null)
            {
                mostrarError(
                    "La sesión ha expirado.");

                return;
            }
            venta.Vendedor =
                new Usuario();

            venta.Vendedor.Id =
                (int)Session["IdUsuario"];

            venta.TipoFactura =
                ddlTipoFactura.SelectedValue;

            venta.FormaPago =
                ddlFormaPago.SelectedValue;

            VentaNegocio negocio =
                new VentaNegocio();

            if (venta.TipoFactura ==
                "PRESUPUESTO")
            {
                venta.NumeroComprobante =
                    "N/A";

                venta.CAE =
                    "N/A";

                venta.VencimientoCAE =
                    null;
            }
            else
            {
                venta.NumeroComprobante =
                    negocio.ObtenerProximoNumeroComprobante();

                venta.CAE =
                    DateTime.Now.ToString("yyyyMMdd")
                    + new Random().Next(1000, 9999);

                venta.VencimientoCAE =
                    DateTime.Today.AddDays(10);
            }

            foreach (DetalleVenta detalle
                 in lista)
            {
                venta.Detalles.Add(
                    detalle);
            }

            venta.DescuentoEfectivoPorcentaje =
                ObtenerPorcentajeDescuento();

            decimal subtotal =
                lista.Sum(x => x.Subtotal);

            decimal totalFinal =
                venta.FormaPago == "EFECTIVO"
                    ? venta.CalcularTotal()
                    : subtotal;

            venta.Total = totalFinal;

            negocio.guardar(
                venta);

            Session["DetalleVenta"] =
                new List<DetalleVenta>();

            Session["IndiceEdicion"] =
                null;

            btnCancelarEdicion.Enabled =
                false;

            btnAgregar.Text =
                "Agregar";

            ddlCliente.SelectedIndex = 0;

            ddlTipoFactura.SelectedIndex = 0;

            ddlFormaPago.SelectedIndex = 0;

            ddlCliente.Enabled = true;

            ddlTipoFactura.Enabled = true;

            ddlFormaPago.Enabled = true;

            limpiarFormulario();

            actualizarGrilla();

            lblDescuento.Text =
                "$0,00";

            lblSubtotal.Text =
                "$0,00";

            lblTotal.Text =
                "$0,00";

            mostrarExito(
                "Venta registrada correctamente y stock actualizado.");
        }

        private void resetearPantallaVenta()
        {
            Session["DetalleVenta"] = new List<DetalleVenta>();
            Session["IndiceEdicion"] = null;

            btnCancelarEdicion.Enabled = false;
            btnAgregar.Text = "Agregar";

            ddlCliente.SelectedIndex = 0;
            ddlTipoFactura.SelectedIndex = 0;
            ddlFormaPago.SelectedIndex = 0;

            ddlCliente.Enabled = true;
            ddlTipoFactura.Enabled = true;
            ddlFormaPago.Enabled = true;

            txtDescuentoEfectivo.Text = "0";
            ddlCuotas.SelectedValue = "1";
            txtRecargoTarjeta.Text = "0";
            lblValorCuota.Text = "";

            limpiarFormulario();
            ActualizarEstadoPago();
            actualizarGrilla();

            lblError.Visible = false;
        }

        protected void btnVaciarVenta_Click(
            object sender,
            EventArgs e)
        {
            Session["DetalleVenta"] =
                new List<DetalleVenta>();

            Session["IndiceEdicion"] =
                null;

            btnCancelarEdicion.Enabled =
                false;

            btnAgregar.Text =
                "Agregar";

            ddlCliente.SelectedIndex = 0;

            ddlTipoFactura.SelectedIndex = 0;

            ddlFormaPago.SelectedIndex = 0;

            limpiarFormulario();

            actualizarGrilla();

            lblDescuento.Text = "$0,00";

            lblSubtotal.Text =   "$0,00";

            lblTotal.Text = "$0,00";

            ddlCliente.Enabled = true;

            ddlTipoFactura.Enabled = true;

            ddlFormaPago.Enabled = true;
        }
        private decimal ObtenerPorcentajeDescuento()
        {
            if (ddlFormaPago.SelectedValue != "EFECTIVO")
                return 0m;

            string texto = txtDescuentoEfectivo.Text.Trim().Replace(',', '.');
            if (decimal.TryParse(
                texto,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal porcentaje))
            {
                if (porcentaje < 0m) porcentaje = 0m;
                if (porcentaje > 100m) porcentaje = 100m;
                return porcentaje;
            }

            return 0m;
        }

        private void ActualizarEstadoDescuento()
        {
            bool esEfectivo = ddlFormaPago.SelectedValue == "EFECTIVO";
            txtDescuentoEfectivo.Enabled = esEfectivo;

            if (!esEfectivo)
            {
                txtDescuentoEfectivo.Text = "0";
            }
            else if (string.IsNullOrWhiteSpace(txtDescuentoEfectivo.Text))
            {
                txtDescuentoEfectivo.Text = "10";
            }
        }

        protected void txtDescuentoEfectivo_TextChanged(object sender, EventArgs e)
        {
            decimal porcentaje = ObtenerPorcentajeDescuento();
            txtDescuentoEfectivo.Text = porcentaje.ToString("0.##");
            actualizarGrilla();
        }

        private decimal ObternerPorcentajeRecargoTarjeta()
        {
            if (ddlFormaPago.SelectedValue != "TARJETA CRÉDITO")
                return 0m;
            string texto = txtRecargoTarjeta.Text.Trim().Replace(',', '.');
            if (decimal.TryParse(
                texto,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal porcentaje))
            {
                if (porcentaje < 0m) porcentaje = 0m;
                if (porcentaje > 200m) porcentaje = 200m;
                return porcentaje;
            }
            return 0m;
        }

        private void ActualizarEstadoPago()
        {
            // Habilitar o deshabilitar el campo de recargo según la forma de pago
            string formaPago = ddlFormaPago.SelectedValue;

            bool esEfectivo = formaPago == "EFECTIVO";  
            txtDescuentoEfectivo.Enabled = esEfectivo;
            if (!esEfectivo)
            {
                txtDescuentoEfectivo.Text = "0";
            }
            else if (string.IsNullOrWhiteSpace(txtDescuentoEfectivo.Text))
            {
                txtDescuentoEfectivo.Text = "10";
            }

            // Credito
            bool esTarjetaCredito = formaPago == "TARJETA CRÉDITO";
            ddlCuotas.Enabled = esTarjetaCredito;
            h5ValorCuota.Visible = esTarjetaCredito;

            if (!esTarjetaCredito)
            {
                ddlCuotas.SelectedValue = "1";
                txtRecargoTarjeta.Text = "0";
            }
        }

        protected void ddlCuotas_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (ddlCuotas.SelectedValue)
            {
                case "1": txtRecargoTarjeta.Text = "0"; break;
                case "3": txtRecargoTarjeta.Text = "10"; break;
                case "6": txtRecargoTarjeta.Text = "20"; break;
                case "12": txtRecargoTarjeta.Text = "35"; break;
            }

            actualizarGrilla();
        }

        protected void txtRecargoTarjeta_TextChanged(object sender, EventArgs e)
        {
            decimal porcentaje = ObtenerPorcentajeRecargo();
            txtRecargoTarjeta.Text = porcentaje.ToString("0.##");
            actualizarGrilla();
        }

        private decimal ObtenerPorcentajeRecargo()
        {
            if (ddlFormaPago.SelectedValue != "TARJETA CRÉDITO")
                return 0m;

            string texto = txtRecargoTarjeta.Text.Trim().Replace(',', '.');
            if (decimal.TryParse(
                texto,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal porcentaje))
            {
                if (porcentaje < 0m) porcentaje = 0m;
                if (porcentaje > 200m) porcentaje = 200m;
                return porcentaje;
            }

            return 0m;
        }

    }
}