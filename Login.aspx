<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="AttendanceSystem.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />

    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css" />

    <style>
    .password-wrapper {
        position: relative;
    }
    .toggle-password {
        position: absolute;
        right: 10px;
        top: 50%;
        transform: translateY(-50%);
        cursor: pointer;
        color: #999;
        z-index: 10;
    }
</style>

</head>
<body class="bg-light d-flex align-items-center justify-content-center" style="height: 100vh;">
    <form id="form1" runat="server" class="bg-white p-4 rounded shadow" style="width: 350px;">
        
        <h3 class="text-center mb-4 text-secondary">Sign In</h3>
        
        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="d-block mb-3 text-center"></asp:Label>

        <div class="mb-3">
            <label class="form-label text-muted">Username</label>
            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Enter Username"></asp:TextBox>
        </div>

        <div class="mb-3">
            <label class="form-label text-muted">Password</label>
            <div class="password-wrapper">
                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Enter Password"></asp:TextBox>
                <i class="fa-solid fa-eye toggle-password" id="eyeIcon" onclick="togglePasswordVisibility()"></i>
            </div>
        </div>

        <div class="d-grid mt-4">
            <asp:Button ID="btnLogin" runat="server" Text="Log In" CssClass="btn btn-primary" OnClick="btnLogin_Click" />
        </div>

    </form>








<!-- ২. পাসওয়ার্ড ফিল্ডের ডিজাইনটি এভাবে পরিবর্তন করুন -->


<script>
    function togglePasswordVisibility() {
        var passwordField = document.getElementById('<%= txtPassword.ClientID %>');
        var eyeIcon = document.getElementById('eyeIcon');
        
        if (passwordField.type === "password") {
            passwordField.type = "text";
            // আইকন পরিবর্তন করে 'চোখ বন্ধ' (eye-slash) করে দেওয়া
            eyeIcon.classList.remove("fa-eye");
            eyeIcon.classList.add("fa-eye-slash");
        } else {
            passwordField.type = "password";
            // আইকন আবার আগের মতো করে দেওয়া
            eyeIcon.classList.remove("fa-eye-slash");
            eyeIcon.classList.add("fa-eye");
        }
    }
</script>

</body>
</html>