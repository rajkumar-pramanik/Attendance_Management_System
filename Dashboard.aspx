<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="AttendanceSystem.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row mt-4">
        <div class="col-xl-4 col-md-6 mb-4">
            <div class="card border-left-primary shadow h-100 py-2" style="border-left: 4px solid #4e73df;">
                <div class="card-body">
                    <div class="row no-gutters align-items-center">
                        <div class="col mr-2">
                            <div class="text-xs font-weight-bold text-primary text-uppercase mb-1">Total Students</div>
                            <div class="h2 mb-0 font-weight-bold text-gray-800">
                                <asp:Label ID="lblTotalStudents" runat="server" Text="0"></asp:Label>
                            </div>
                        </div>
                        <div class="col-auto">
                            <i class="fas fa-user-graduate fa-3x text-gray-300"></i>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="col-xl-4 col-md-6 mb-4">
            <div class="card border-left-success shadow h-100 py-2" style="border-left: 4px solid #1cc88a;">
                <div class="card-body">
                    <div class="row no-gutters align-items-center">
                        <div class="col mr-2">
                            <div class="text-xs font-weight-bold text-success text-uppercase mb-1">Present Today</div>
                            <div class="h2 mb-0 font-weight-bold text-gray-800">
                                <asp:Label ID="lblPresentToday" runat="server" Text="0"></asp:Label>
                            </div>
                        </div>
                        <div class="col-auto">
                            <i class="fas fa-calendar-check fa-3x text-gray-300"></i>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="col-xl-4 col-md-6 mb-4">
            <div class="card border-left-danger shadow h-100 py-2" style="border-left: 4px solid #e74a3b;">
                <div class="card-body">
                    <div class="row no-gutters align-items-center">
                        <div class="col mr-2">
                            <div class="text-xs font-weight-bold text-danger text-uppercase mb-1">Absent Today</div>
                            <div class="h2 mb-0 font-weight-bold text-gray-800">
                                <asp:Label ID="lblAbsentToday" runat="server" Text="0"></asp:Label>
                            </div>
                        </div>
                        <div class="col-auto">
                            <i class="fas fa-user-times fa-3x text-gray-300"></i>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="card shadow mb-4">
        <div class="card-header py-3 bg-white">
            <h6 class="m-0 font-weight-bold text-primary">Quick Actions</h6>
        </div>
        <div class="card-body">
            <a href="TakeAttendance.aspx" class="btn btn-primary me-2"><i class="fas fa-plus me-1"></i> Take Attendance</a>
            <a href="AddStudent.aspx" class="btn btn-success me-2"><i class="fas fa-users me-1"></i> Add Student</a>
            <a href="Reports.aspx" class="btn btn-info text-white"><i class="fas fa-file-alt me-1"></i> View Report</a>
        </div>
    </div>

    <div class="card shadow mb-4">
    <div class="card-header py-3 bg-white">
        <h6 class="m-0 font-weight-bold text-primary"><i class="fas fa-search me-2"></i>Filter Students</h6>
    </div>
    <div class="card-body">
        <div class="row">
            <div class="col-md-3 mb-2">
                <asp:TextBox ID="txtSearchRoll" runat="server" CssClass="form-control form-control-sm" placeholder="Search by Roll"></asp:TextBox>
            </div>
            <div class="col-md-3 mb-2">
                <asp:TextBox ID="txtSearchName" runat="server" CssClass="form-control form-control-sm" placeholder="Search by Name"></asp:TextBox>
            </div>
            <div class="col-md-3 mb-2">
                <asp:TextBox ID="txtSearchClass" runat="server" CssClass="form-control form-control-sm" placeholder="Search by Class"></asp:TextBox>
            </div>
            <div class="col-md-3 mb-2">
                <asp:Button ID="btnFilter" runat="server" Text="Filter" CssClass="btn btn-primary btn-sm w-100" OnClick="btnFilter_Click" />
            </div>
        </div>
    </div>
</div>

<div class="card shadow mb-4">
    <div class="card-body">
        <div class="table-responsive">
            <asp:GridView ID="gvDashboardStudents" runat="server" AutoGenerateColumns="False" CssClass="table table-hover table-bordered" GridLines="None">
                <Columns>
                    <asp:BoundField DataField="RollNo" HeaderText="Roll" />
                    <asp:BoundField DataField="FullName" HeaderText="Student Name" />
                    <asp:BoundField DataField="ClassSection" HeaderText="Class" />
                    <asp:BoundField DataField="GuardianPhone" HeaderText="Guardian Phone" />
                </Columns>
                <EmptyDataTemplate>
                    <div class="text-center">No students found.</div>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
</div>


</asp:Content>