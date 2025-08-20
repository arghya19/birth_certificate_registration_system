<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="BirthRegSystem.login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login | Birth Certificate Registration</title>
    <style>
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background-color: #f4f7f9;
            margin: 0;
            padding: 0;
        }

        .heading {
            text-align: center;
            font-size: 26px;
            font-weight: bold;
            color: #333;
            padding: 40px 20px 20px 20px;
        }

        .login-container {
            max-width: 420px;
            background-color: white;
            margin: 0 auto;
            padding: 30px 40px;
            box-shadow: 0 2px 12px rgba(0, 0, 0, 0.1);
            border-radius: 12px;
        }

        .login-container h2 {
            text-align: center;
            color: #4a90e2;
            margin-bottom: 30px;
        }

        .form-row {
            margin-bottom: 20px;
        }

        .form-row label {
            display: block;
            font-weight: bold;
            margin-bottom: 6px;
        }

        .form-row input[type="text"],
        .form-row input[type="password"] {
            width: 100%;
            padding: 10px;
            border-radius: 6px;
            border: 1px solid #ccc;
        }

        .radio-group {
            display: flex;
            justify-content: center;
            gap: 25px;
            margin-bottom: 20px;
        }

        .form-buttons {
            display: flex;
            justify-content: center;
            gap: 20px;
            margin-top: 10px;
        }

        .asp-button {
            padding: 10px 25px;
            background-color: #4a90e2;
            color: white;
            border: none;
            border-radius: 6px;
            font-weight: bold;
            cursor: pointer;
        }

        .asp-button:hover {
            background-color: #357ab8;
        }

        .message-label {
            text-align: center;
            color: red;
            font-weight: bold;
            margin-top: 10px;
        }

        @media (max-width: 500px) {
            .login-container {
                padding: 20px;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="heading">
            <asp:Label ID="Label4" runat="server" Text="Birth Certificate Registration System" />
        </div>

        <div class="login-container">
            <h2>Login</h2>

            <div class="form-row">
                <label for="TextBox1">Username:</label>
                <asp:TextBox ID="TextBox1" runat="server" />
            </div>

            <div class="form-row">
                <label for="TextBox2">Password:</label>
                <asp:TextBox ID="TextBox2" runat="server" TextMode="Password" />
            </div>

            <div class="radio-group">
                <asp:RadioButton ID="RadioButton1" runat="server" GroupName="usr" Text="Admin" />
                <asp:RadioButton ID="RadioButton2" runat="server" GroupName="usr" Text="User" />
            </div>

            <asp:Label ID="Label3" runat="server" CssClass="message-label" Text="" />

            <div class="form-buttons">
                <asp:Button ID="Button1" runat="server" CssClass="asp-button" Text="Login" OnClick="Button1_Click" />
                <asp:Button ID="Button2" runat="server" CssClass="asp-button" Text="Clear" OnClick="Button2_Click" />
            </div>
        </div>
    </form>
</body>
</html>
