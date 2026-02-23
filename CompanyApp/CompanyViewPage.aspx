<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CompanyViewPage.aspx.cs" Inherits="CompanyApp.CompanyViewPage" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Company List</title>

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</head>

<body class="container mt-5">
<form id="form1" runat="server">

<div class="d-flex justify-content-between align-items-center mb-4">
    <h2 class="mb-0">Company List</h2>
    <asp:Button ID="btnAddCompany" runat="server" CssClass="btn btn-success"
        Text="Add Company" OnClick="btnAddCompany_Click" />
</div>

<asp:GridView ID="gvCompanies" runat="server" CssClass="table table-bordered table-striped"
    AutoGenerateColumns="false"
    OnRowCommand="gvCompanies_RowCommand"
    OnRowDataBound="gvCompanies_RowDataBound">

    <Columns>
        <asp:BoundField DataField="Name" HeaderText="Company Name" />
        <asp:BoundField DataField="Status" HeaderText="Status" />

        <asp:TemplateField>
            <ItemTemplate>
                <asp:Button ID="btnShow" runat="server"
                    CssClass="btn btn-primary btn-sm"
                    Text="Show"
                    CommandName="ShowFiles"
                    CommandArgument='<%# Eval("Id") %>' />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField>
            <ItemTemplate>
                <asp:Button ID="btnApprove" runat="server"
                    CssClass="btn btn-warning btn-sm"
                    Text="Approve/Disapprove"
                    CommandName="ChangeStatus"
                    CommandArgument='<%# Eval("Id") %>' />
            </ItemTemplate>
        </asp:TemplateField>

    </Columns>
</asp:GridView>

<!-- FILES MODAL -->
<div class="modal fade" id="filesModal" tabindex="-1">
  <div class="modal-dialog">
    <div class="modal-content">
      <div class="modal-header">
        <h5 class="modal-title">Uploaded Files</h5>
        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
      </div>
      <div class="modal-body">
        <asp:Repeater ID="rptFiles" runat="server">
            <ItemTemplate>
                <a href='<%# ResolveUrl("~/Uploads/" + Eval("FileName")) %>' target="_blank">
                    <%# Eval("FileName") %>
                </a>
                <br />
            </ItemTemplate>
        </asp:Repeater>
      </div>
    </div>
  </div>
</div>

<!-- STATUS MODAL -->
<div class="modal fade" id="statusModal" tabindex="-1">
  <div class="modal-dialog">
    <div class="modal-content p-3">
        <asp:HiddenField ID="hfCompanyId" runat="server" />

        <asp:Button ID="btnApproveYes" runat="server"
            CssClass="btn btn-success me-2"
            Text="Approve"
            OnClick="btnApproveYes_Click" />

        <asp:Button ID="btnDisapprove" runat="server"
            CssClass="btn btn-danger"
            Text="Disapprove"
            OnClick="btnDisapprove_Click" />
    </div>
  </div>
</div>

</form>
</body>
</html>