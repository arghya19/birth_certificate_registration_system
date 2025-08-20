<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="user_home.aspx.cs" Inherits="BirthRegSystem.user_home" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Dashboard | Birth Certificate</title>
    <style>
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background-color: #fff;
            margin: 0;
            padding: 0;
        }

        .navbar {
            background-color: #ccc;
            padding: 15px 30px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            font-size: 20px;
            font-weight: bold;
        }

        .logout-button {
            background-color: #cc0000;
            border: none;
            padding: 8px 16px;
            color: white;
            border-radius: 4px;
            cursor: pointer;
        }

        .container {
            width: 50%;
            margin: 40px auto;
            padding: 20px;
            border: 2px solid #800000;
            border-radius: 10px;
        }

        table {
            width: 100%;
            border-collapse: collapse;
            font-size: 16px;
        }

        td {
            padding: 10px 5px;
            vertical-align: top;
        }

        .label-title {
            font-weight: bold;
            color: #333;
            width: 40%;
        }

        .label-value {
            color: #000;
        }

        .center-text {
            text-align: center;
            margin-top: 20px;
        }

        .print-button {
            background-color: #cc0000;
            border: none;
            padding: 10px 20px;
            color: white;
            border-radius: 5px;
            font-weight: bold;
            cursor: pointer;
        }

        .error-label {
            color: red;
            font-weight: bold;
            text-align: center;
            margin-top: 10px;
        }

    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="navbar">
            <asp:Label ID="Label1" runat="server" Text="User Dashboard"></asp:Label>
            <asp:Button ID="Button1" runat="server" Text="Logout" CssClass="logout-button" OnClick="Button1_Click" />
        </div>

        <div class="container">
            <table>
                <tr>
                    <td class="label-title">Registration ID:</td>
                    <td class="label-value"><asp:Label ID="Label17" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td class="label-title">Child's Name:</td>
                    <td class="label-value"><asp:Label ID="Label3" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td class="label-title">Father's Name:</td>
                    <td class="label-value"><asp:Label ID="Label5" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td class="label-title">Mother's Name:</td>
                    <td class="label-value"><asp:Label ID="Label7" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td class="label-title">Gender:</td>
                    <td class="label-value"><asp:Label ID="Label9" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td class="label-title">Address:</td>
                    <td class="label-value"><asp:Label ID="Label11" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td class="label-title">Date of Birth:</td>
                    <td class="label-value"><asp:Label ID="Label13" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td class="label-title">Time of Birth:</td>
                    <td class="label-value"><asp:Label ID="Label15" runat="server" Text="Label"></asp:Label></td>
                </tr>
            </table>

            <div class="error-label">
                <asp:Label ID="Label16" runat="server" Text=""></asp:Label>
            </div>

            <div class="center-text">
                <asp:Button ID="Button2" runat="server" Text="Print" CssClass="print-button" OnClick="Button2_Click" />

            </div>
        </div>
    </form>
</body>
</html>
