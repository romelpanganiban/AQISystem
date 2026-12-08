<%@ Page Title="User Management" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserManagement.aspx.vb" Inherits="AQISystem.UserManagement" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>

    .user-management-card {
        background: #fff;
        padding: 25px;
        border-radius: 12px;
        box-shadow: 0 5px 15px rgba(0,0,0,.1);
        margin-top: 20px;
    }

    .page-header-custom {
        background: linear-gradient(135deg,#0d6efd,#0056b3);
        color: white;
        padding: 20px;
        border-radius: 5px;
        margin-bottom: 20px;
        margin-top: 20px;
    }

    .page-header-custom h2 {
        margin: 0;
        font-weight: 600;
    }

    .table {
        width: 100% !important;
    }

    .table thead th {
        background: #0d6efd;
        color: white;
        text-align: center;
    }

    .table tbody td {
        vertical-align: middle !important;
    }

    .btn-primary {
        border-radius: 6px;
        padding: 5px 15px;
    }

    .dataTables_filter input {
        border-radius: 6px;
        border: 1px solid #ccc;
        padding: 6px;
    }

    .dataTables_length select {
        border-radius: 6px;
    }

    /* Top bar */
.dataTables_wrapper .dataTables_length {
    float: left;
    margin-bottom: 15px;
}

.dataTables_wrapper .dataTables_filter {
    float: right;
    margin-bottom: 15px;
    text-align: right;
}

.dataTables_wrapper .dataTables_filter input {
    margin-left: 5px;
    border: 1px solid #ced4da;
    border-radius: 5px;
    padding: 6px 10px;
}

/* Clear floats */
.dataTables_wrapper .dataTables_length,
.dataTables_wrapper .dataTables_filter {
    display: inline-block;
}

/* Bottom area */
.dataTables_wrapper .dataTables_info {
    float: left;
    margin-top: -12px;
    margin-bottom: 10px;
}

.dataTables_wrapper .dataTables_paginate {
    float: right;
    margin-top: -12px;
    margin-bottom: 10px;
}

/* Pagination buttons */
.dataTables_wrapper .dataTables_paginate .paginate_button {
    display: inline-block;
    padding: 6px 12px;
    margin-left: 4px;
    border: 1px solid #dee2e6;
    border-radius: 4px;
    background: #fff;
    color: #0d6efd !important;
    text-decoration: none;
    cursor: pointer;
}

.dataTables_wrapper .dataTables_paginate .paginate_button.current {
    background: #0d6efd !important;
    color: #fff !important;
    border-color: #0d6efd;
}

.dataTables_wrapper .dataTables_paginate .paginate_button:hover {
    background: #0b5ed7 !important;
    color: #fff !important;
}

/* Header styling */
table.dataTable thead th {
    background: #0d6efd;
    color: #fff;
    text-align: center;
}

/* Row hover */
table.dataTable tbody tr:hover {
    background-color: #f8f9fa;
}
</style>

    <div class="page-header-custom">
        <h2>User Management</h2>
        <p>Manage system users and permissions.</p>
    </div>

    <div class="user-management-card">

    <asp:GridView ID="gvUsers"
        runat="server"
        AutoGenerateColumns="False"
        DataKeyNames="ID"
        OnRowCommand="gvUsers_RowCommand"
        OnPreRender="gvUsers_PreRender"
        CssClass="table table-striped table-hover table-bordered">

        <Columns>

            <asp:BoundField DataField="ID" HeaderText="ID" />
            <asp:BoundField DataField="AddedBy" HeaderText="Added By" />
            <asp:BoundField DataField="DateAdded" HeaderText="Date Added" />
            <asp:BoundField DataField="UpdatedBy" HeaderText="Updated By" />
            <asp:BoundField DataField="DateUpdated" HeaderText="Date Updated" />
            <asp:BoundField DataField="EmployeeNumber" HeaderText="Employee #" />
            <asp:BoundField DataField="FirstName" HeaderText="First Name" />
            <asp:BoundField DataField="LastName" HeaderText="Last Name" />
            <asp:BoundField DataField="Username" HeaderText="Username" />
            <asp:BoundField DataField="ERole" HeaderText="Role" />
            <asp:BoundField DataField="ProcType" HeaderText="Process" />

            <asp:TemplateField HeaderText="Action">
                <ItemTemplate>
                    <asp:LinkButton ID="btnEdit"
                        runat="server"
                        CssClass="btn btn-primary btn-sm"
                        Text="Edit"
                        CommandName="EditUser"
                        CommandArgument='<%# Eval("ID") %>' />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>

    </asp:GridView>

</div>

   <script src="<%= ResolveUrl("~/Scripts/jquery-3.4.1.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/Scripts/datatables/jquery.dataTables.min.js") %>"></script>
   <script>
       $(document).ready(function () {
           $('#<%= gvUsers.ClientID %>').DataTable({
            pageLength: 10,
            ordering: true
            });
        });
   </script>

</asp:Content>