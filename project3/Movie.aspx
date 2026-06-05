<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Movie.aspx.cs" Inherits="project3.Movie" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        </div>
        <asp:Label ID="Label1" runat="server" Text="Language"></asp:Label>
        <asp:DropDownList ID="DropDownList1" runat="server">
            <asp:ListItem>Select</asp:ListItem>
            <asp:ListItem>Tamil</asp:ListItem>
            <asp:ListItem>Telugu</asp:ListItem>
            <asp:ListItem>Hindi</asp:ListItem>
            <asp:ListItem>English</asp:ListItem>
        </asp:DropDownList>
        <p>
            <asp:Label ID="Label2" runat="server" Text="Genre"></asp:Label>
            <asp:DropDownList ID="DropDownList2" runat="server">
                <asp:ListItem>Select</asp:ListItem>
                <asp:ListItem>Horror</asp:ListItem>
                <asp:ListItem>Comedy</asp:ListItem>
                <asp:ListItem>Action</asp:ListItem>
                <asp:ListItem>Thriller</asp:ListItem>
                <asp:ListItem></asp:ListItem>
            </asp:DropDownList>
        </p>
        <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Search" />
        <p>
            <asp:Label ID="Label3" runat="server"></asp:Label>
           <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False">
    <Columns>
         <asp:BoundField DataField="MovieID" HeaderText="Movie ID" ReadOnly="True" />
        <asp:HyperLinkField 
            DataTextField="Moviename" 
            DataNavigateUrlFields="MovieId" 
            DataNavigateUrlFormatString="MovieDetails.aspx?MovieId={0}" 
            HeaderText="Movie Name" />
    </Columns>
</asp:GridView>
        </p>
        <p>
            &nbsp;</p>
        <asp:Label ID="Label4" runat="server"></asp:Label>
        <br />
    </form>
</body>
</html>
