<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Moviedetails.aspx.cs" Inherits="project3.Moviedetails" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:Label ID="Label2" runat="server"></asp:Label>
        <div>
        </div>
        <asp:Label ID="Label1" runat="server" Text="Ratings"></asp:Label>
        <asp:TextBox ID="TextBox1" runat="server" OnTextChanged="TextBox1_TextChanged"></asp:TextBox>
        <p>
            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Submit" />
        </p>
        <asp:Label ID="Label3" runat="server"></asp:Label>
    </form>
</body>
</html>
