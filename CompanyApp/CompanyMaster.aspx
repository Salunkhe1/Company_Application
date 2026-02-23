<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CompanyMaster.aspx.cs" Inherits="CompanyApp.CompanyMaster" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Company Master</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</head>
<body>
<form id="form1" runat="server">
    <div class="container mt-5">
        <h2 class="mb-4">Add Company</h2>

        <div class="mb-3">
            <label for="txtName" class="form-label">Company Name:</label>
            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" />
        </div>

        <div class="mb-3">
            <label for="fuFiles" class="form-label">Upload Files:</label>
            <asp:FileUpload ID="fuFiles" runat="server" AllowMultiple="true" CssClass="form-control" />
        </div>

        <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />


        <asp:Button ID="Button1" runat="server" Text="CompanyView" CssClass="btn btn-success" OnClick="Button1_Click" />


    </div>
</form>
</body>
</html>