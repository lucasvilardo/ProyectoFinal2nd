using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using ModeloEF;

public partial class _Default : System.Web.UI.Page
{
    List<Paquete> listaPaquetes = null;
    List<Estado> listaEstados = null;
    List<Paquete> listaFiltro = null;

    BDPaquetesEntities MiContexto = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Application["Contexto"] == null)
                Application["Contexto"] = MiContexto = new BDPaquetesEntities();
            else
                MiContexto = Application["Contexto"] as BDPaquetesEntities;

            if (!IsPostBack)
            {
                Session["Estados"] = listaEstados = MiContexto.Estado.ToList();
                ddlEstados.DataSource = listaEstados;
                ddlEstados.DataTextField = "NomEstado";
                ddlEstados.DataBind();
                ddlEstados.Items.Insert(0, "Seleccionar Estado ");

               Session["Paquetes"] = listaPaquetes = (from unP in MiContexto.Paquete.ToList()
                                                      where unP.Vuelo.FyHPar > DateTime.Now
                                                      orderby unP.Vuelo.FyHPar ascending
                                                      select unP).ToList();
                gvPaquetes.DataSource = listaPaquetes;
                gvPaquetes.DataBind();
            }
            else
            {
                listaPaquetes = Session["Paquetes"] as List<Paquete>;
                listaEstados = Session["Estados"] as List<Estado>;
                listaFiltro = Session["Filtro"] as List<Paquete>;
            }
        }
        catch (Exception ex)
        {

            lblError.Text = ex.Message;
        }
    }

    protected void gvPaquetes_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvPaquetes.PageIndex = e.NewPageIndex; 
            gvPaquetes.DataSource = (listaFiltro == null ? listaPaquetes : listaFiltro);
            gvPaquetes.DataBind();
        }
        catch (Exception ex)
        {

            lblError.Text = ex.Message;
        }
    }


    protected void btnFIltrar_Click(object sender, EventArgs e)
    {
        try
        {
            List<Paquete> lista = listaPaquetes;

            if (ddlEstados.SelectedIndex > 0)
            {
                Estado unE = listaEstados[ddlEstados.SelectedIndex - 1];
                lista = (from unaE in lista where unaE.Estado.Codigo == unE.Codigo select unaE).ToList();
            }

            if (txtCantDias.Text != "")
            {
                int cantDias = Convert.ToInt32(txtCantDias.Text);
                lista = (from unP in lista where unP.CantDias == cantDias select unP).ToList();
            }
            if (txtAño.Text != "")
            {
                int año = Convert.ToInt32(txtAño.Text);
                lista = (from unP in lista where unP.Vuelo.FyHPar.Year == año select unP).ToList();
            }
            if (txtMes.Text != "")
            {
                int mes = Convert.ToInt32(txtMes.Text);
                lista = (from unP in lista where unP.Vuelo.FyHPar.Month == mes select unP).ToList();
            }

            if (lista.Count == 0)
            {
                Session["Filtro"] = listaFiltro = null;
                gvPaquetes.DataSource = null;
                gvPaquetes.DataBind();
                lblError.Text = "No hay resultados - intente nuevamente.";
            }
            else
            {
                Session["Filtro"] = listaFiltro = lista;
                gvPaquetes.DataSource = lista;
                gvPaquetes.DataBind();
            }

            


        }
        catch (Exception ex)
        {

            lblError.Text = ex.Message;
        }
    }




    protected void btnReset_Click(object sender, EventArgs e)
    {
        try
        {
            gvPaquetes.DataSource = listaPaquetes;
            gvPaquetes.DataBind();

            ddlEstados.SelectedIndex = 0;
            txtAño.Text = "";
            txtCantDias.Text = "";
            txtMes.Text = "";
            lblError.Text = "";

            Session["Filtro"] = listaFiltro = null;

            Panel1.Visible = false;
        }
        catch (Exception ex)
        {

            lblError.Text = ex.Message;
        }
    }

    protected void gvPaquetes_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            int indice = (gvPaquetes.PageIndex * gvPaquetes.PageSize) + gvPaquetes.SelectedIndex;

            Paquete unP = (listaFiltro == null ? listaPaquetes : listaFiltro)[indice];

            lblCodPa.Text = unP.Codigo.ToString();
            lblTitulo.Text = unP.Titulo;
            lblDescripcion.Text = unP.Descripcion;
            lblCantDias.Text = unP.CantDias.ToString();
            lblPrecio1.Text = unP.Precio1.ToString();
            lblPrecio2.Text = unP.Precio2.ToString();
            lblPrecio3.Text = unP.Precio3.ToString();
            lblEmp.Text = unP.Empleado.NomCompleto;
            lblEstado.Text = unP.Estado.NomEstado;

            // Vuelo ida
            lblVueloIdaCod.Text = unP.Vuelo.Codigo;
            lblVueloIdaSalida.Text = unP.Vuelo.FyHPar.ToString();
            lblVueloIdaLlegada.Text = unP.Vuelo.FyHLleg.ToString();
            lblVueloIdaOrigen.Text = unP.Vuelo.Estado.NomEstado;
            lblVueloIdaDestino.Text = unP.Vuelo.Estado1.NomEstado;
            lblVueloIdaPrecio.Text = unP.Vuelo.PrecioIndi.ToString();

            // Vuelo vuelta
            lblVueloVueltaCod.Text = unP.Vuelo1.Codigo;
            lblVueloVueltaSalida.Text = unP.Vuelo1.FyHPar.ToString();
            lblVueloVueltaLlegada.Text = unP.Vuelo1.FyHLleg.ToString();
            lblVueloVueltaOrigen.Text = unP.Vuelo1.Estado.NomEstado;
            lblVueloVueltaDestino.Text = unP.Vuelo1.Estado1.NomEstado;
            lblVueloVueltaPrecio.Text = unP.Vuelo1.PrecioIndi.ToString();

            // Hospedajes
            gvHospedajes.DataSource = unP.Alojamiento.ToList();
            gvHospedajes.DataBind();

            Panel1.Visible = true;
        }
        catch (Exception ex)
        {

            lblError.Text = ex.Message;
        }
    }
}
