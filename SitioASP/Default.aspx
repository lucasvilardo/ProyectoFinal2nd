<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 193px;
        }
        .auto-style2 {
            width: 45%;
        }
        .auto-style3 {
            width: 438px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            PAQUETES DE VIAJE<br />
            <br />
            <asp:Label ID="lblError" runat="server"></asp:Label>
            <br />
        </div>
        <asp:GridView ID="gvPaquetes" runat="server" AllowPaging="True" AutoGenerateColumns="False" OnPageIndexChanging="gvPaquetes_PageIndexChanging" PageSize="15" Width="851px" OnSelectedIndexChanged="gvPaquetes_SelectedIndexChanged">
            <Columns>
                <asp:BoundField DataField="Titulo" HeaderText="TItulo" />
                <asp:BoundField DataField="Vuelo.FyHPar" HeaderText="Fecha Salida" />
                <asp:BoundField DataField="Estado.NomEstado" HeaderText="Estado" />
                <asp:BoundField DataField="Precio1" HeaderText="Precio 1p" />
                <asp:BoundField DataField="Precio2" HeaderText="Precio 2p" />
                <asp:BoundField DataField="Precio3" HeaderText="Precio 3p" />
                <asp:BoundField DataField="CantDias" HeaderText="Cantidad Dias" />
                <asp:CommandField ShowSelectButton="True" />
            </Columns>
        </asp:GridView>
        <br />
        <table class="auto-style2">
            <tr>
                <td class="auto-style1">Filtro por tipo Estado: </td>
                <td class="auto-style3">
                    <asp:DropDownList ID="ddlEstados" runat="server" Height="16px"  Width="266px">
                        <asp:ListItem></asp:ListItem>
                    </asp:DropDownList>
&nbsp;&nbsp;&nbsp;&nbsp; </td>
                <td>&nbsp;&nbsp;&nbsp; &nbsp;<asp:Button ID="btnFIltrar" runat="server" Text="FILTRAR" Width="202px" OnClick="btnFIltrar_Click" />
                </td>
            </tr>
            <tr>
                <td class="auto-style1">Filtro por cantidad de días:</td>
                <td class="auto-style3">
                    <asp:TextBox ID="txtCantDias" runat="server" Width="41px"></asp:TextBox>
                </td>
                <td>&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnReset" runat="server" Text="REINICIAR" Width="202px" OnClick="btnReset_Click" />
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style1">Filtro por: </td>
                <td class="auto-style3">
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Mes:&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="txtMes" runat="server" Width="41px"></asp:TextBox>
&nbsp;&nbsp;&nbsp;&nbsp; Año:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="txtAño" runat="server" Width="72px"></asp:TextBox>
                </td>
                <td>&nbsp;</td>
            </tr>
        </table>


        <p>
            &nbsp;</p>
        <p>
            &nbsp;</p>
       <asp:Panel ID="Panel1" runat="server" Visible="false">
    <table style="width:100%">
        <tr>
            <!-- COLUMNA IZQUIERDA: datos del paquete -->
            <td style="vertical-align:top; width:33%">
                <b>Detalle del Paquete:</b><br />
                Codigo: <asp:Label ID="lblCodPa" runat="server"/><br />
                Titulo: <asp:Label ID="lblTitulo" runat="server"/><br />
                Descripción: <asp:Label ID="lblDescripcion" runat="server"/><br />
                Cantidad de Dias: <asp:Label ID="lblCantDias" runat="server"/><br />
                Precio 1 persona: <asp:Label ID="lblPrecio1" runat="server"/><br />
                Precio 2 personas: <asp:Label ID="lblPrecio2" runat="server"/><br />
                Precio 3 personas: <asp:Label ID="lblPrecio3" runat="server"/><br />
                Empleado: <asp:Label ID="lblEmp" runat="server"/><br />
                Estado Destino: <asp:Label ID="lblEstado" runat="server"/><br />
            </td>

            <!-- COLUMNA CENTRAL: vuelos -->
            <td style="vertical-align:top; width:33%">
                <b>Vuelo de Ida:</b><br />
                Código: <asp:Label ID="lblVueloIdaCod" runat="server"/><br />
                Fecha Salida: <asp:Label ID="lblVueloIdaSalida" runat="server"/><br />
                Fecha Llegada: <asp:Label ID="lblVueloIdaLlegada" runat="server"/><br />
                Origen: <asp:Label ID="lblVueloIdaOrigen" runat="server"/><br />
                Destino: <asp:Label ID="lblVueloIdaDestino" runat="server"/><br />
                Precio: <asp:Label ID="lblVueloIdaPrecio" runat="server"/><br />
                <br />
                <b>Vuelo de Vuelta:</b><br />
                Código: <asp:Label ID="lblVueloVueltaCod" runat="server"/><br />
                Fecha Salida: <asp:Label ID="lblVueloVueltaSalida" runat="server"/><br />
                Fecha Llegada: <asp:Label ID="lblVueloVueltaLlegada" runat="server"/><br />
                Origen: <asp:Label ID="lblVueloVueltaOrigen" runat="server"/><br />
                Destino: <asp:Label ID="lblVueloVueltaDestino" runat="server"/><br />
                Precio: <asp:Label ID="lblVueloVueltaPrecio" runat="server"/><br />
            </td>

            <!-- COLUMNA DERECHA: hospedajes -->
            <td style="vertical-align:top; width:33%">
                <b>Hospedajes:</b><br />
                <asp:GridView ID="gvHospedajes" runat="server" AutoGenerateColumns="false">
                    <Columns>
                        <asp:BoundField DataField="Hospedaje.Nombre" HeaderText="Nombre"/>
                        <asp:BoundField DataField="Hospedaje.Tipo" HeaderText="Tipo"/>
                        <asp:BoundField DataField="Hospedaje.Localidad" HeaderText="Localidad"/>
                        <asp:BoundField DataField="Hospedaje.Precio" HeaderText="Precio/Noche"/>
                        <asp:BoundField DataField="NroNoches" HeaderText="Noches"/>
                    </Columns>
                </asp:GridView>
            </td>
        </tr>
    </table>
</asp:Panel>
&nbsp;&nbsp;&nbsp;


    </form>
</body>
</html>
