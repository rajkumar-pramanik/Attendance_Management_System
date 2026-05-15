<%@ Page Title="Add Student" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AddStudent.aspx.cs" Inherits="AttendanceSystem.AddStudent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid py-4">
        <div class="card shadow border-0" style="border-radius: 15px;">
            <div class="card-header bg-primary text-white py-3">
                <h5 class="m-0 font-weight-bold"><i class="fas fa-user-plus me-2"></i>নতুন স্টুডেন্ট ভর্তি ফরম</h5>
            </div>
            <div class="card-body p-4">
                <asp:Label ID="lblMsg" runat="server" CssClass="d-block mb-4 text-center"></asp:Label>

                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label class="form-label font-weight-bold">স্টুডেন্টের পূর্ণ নাম</label>
                        <asp:TextBox ID="txtStudentName" runat="server" CssClass="form-control" placeholder="যেমন: মাধুরী রানী"></asp:TextBox>
                    </div>
                    <div class="col-md-6 mb-3">
                        <label class="form-label font-weight-bold">রোল নম্বর</label>
                        <asp:TextBox ID="txtRoll" runat="server" CssClass="form-control" placeholder="যেমন: ১০১"></asp:TextBox>
                    </div>

                    <div class="col-md-6 mb-3">
                        <label class="form-label font-weight-bold">পিতার নাম</label>
                        <asp:TextBox ID="txtFatherName" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-6 mb-3">
                        <label class="form-label font-weight-bold">মাতার নাম</label>
                        <asp:TextBox ID="txtMotherName" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>

                    <div class="col-md-4 mb-3">
                        <label class="form-label font-weight-bold">অভিভাবকের ফোন নম্বর</label>
                        <asp:TextBox ID="txtGuardianPhone" runat="server" CssClass="form-control" placeholder="017XXXXXXXX"></asp:TextBox>
                    </div>
                    <div class="col-md-4 mb-3">
                        <label class="form-label font-weight-bold">ক্লাস/সেকশন</label>
                        <asp:TextBox ID="txtClass" runat="server" CssClass="form-control" placeholder="যেমন: ১০ম - এ"></asp:TextBox>
                    </div>
                    <div class="col-md-4 mb-3">
                        <label class="form-label font-weight-bold">লিঙ্গ (Gender)</label>
                        <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select">
                            <asp:ListItem Text="সিলেক্ট করুন" Value=""></asp:ListItem>
                            <asp:ListItem Text="ছাত্র" Value="Male"></asp:ListItem>
                            <asp:ListItem Text="ছাত্রী" Value="Female"></asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="col-md-12 mb-3">
                        <label class="form-label font-weight-bold">ঠিকানা (Thikana)</label>
                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2"></asp:TextBox>
                    </div>
                </div>

                <div class="mt-4 text-end">
                    <a href="Dashboard.aspx" class="btn btn-secondary px-4 me-2">পিছনে যান</a>
                    <asp:Button ID="btnAddStudent" runat="server" Text="স্টুডেন্ট সেভ করুন" CssClass="btn btn-success px-4" OnClick="btnAddStudent_Click" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>