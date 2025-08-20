<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="admin_home.aspx.cs" Inherits="BirthRegSystem.home" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Admin Dashboard</title>
    <style>
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            margin: 0;
            background-color: #f4f7f9;
        }

        .header {
            background-color: #4a90e2;
            color: white;
            padding: 20px 40px;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }

        .header h1 {
            margin: 0;
            font-size: 26px;
        }

        .logout-button {
            background-color: #ffffff;
            color: #4a90e2;
            border: none;
            padding: 10px 20px;
            font-weight: bold;
            border-radius: 5px;
            cursor: pointer;
        }

        .logout-button:hover {
            background-color: #e6f0fb;
        }

        .content {
            padding: 30px 40px;
        }

        .gridview-section {
            text-align: center;
            margin-bottom: 30px;
        }

        .form-section {
            display: flex;
            flex-wrap: wrap;
            gap: 40px;
            justify-content: center;
        }

        .form-card {
            background-color: white;
            border-radius: 12px;
            padding: 25px 30px;
            box-shadow: 0 2px 12px rgba(0, 0, 0, 0.1);
            width: 100%;
            max-width: 480px;
        }

        .form-card h2 {
            margin-top: 0;
            text-align: center;
            color: #333;
        }

        .form-row {
            margin-bottom: 15px;
        }

        .form-row label {
            display: block;
            margin-bottom: 6px;
            font-weight: bold;
        }

        .form-row input[type="text"],
        .form-row input[type="date"],
        .form-row input[type="time"],
        .form-row textarea {
            width: 100%;
            padding: 10px;
            border-radius: 6px;
            border: 1px solid #ccc;
        }

        .form-row textarea {
            resize: vertical;
            height: 70px;
        }

        .form-row .radio-group {
            display: flex;
            gap: 15px;
        }

        .form-buttons {
            text-align: center;
            margin-top: 10px;
        }

        .form-buttons asp\:Button {
            margin: 5px;
        }

        .asp-button {
            padding: 10px 20px;
            margin: 5px;
            border-radius: 6px;
            border: none;
            background-color: #4a90e2;
            color: white;
            font-weight: bold;
            cursor: pointer;
        }

        .asp-button:hover {
            background-color: #357ab8;
        }

        .message-label {
            color: red;
            text-align: center;
            margin-top: 10px;
            font-weight: bold;
        }

        @media (max-width: 768px) {
            .form-section {
                flex-direction: column;
                align-items: center;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <!-- Header -->
        <div class="header">
            <h1>Admin Dashboard</h1>
            <asp:Button ID="Button8" runat="server" CssClass="logout-button" Text="Logout" OnClick="Button8_Click" />
        </div>

        <!-- Grid Section -->
        <div class="content">
            <div class="gridview-section">
                <asp:GridView ID="GridView1" runat="server" />
                <br />
                <asp:Label ID="Label21" runat="server" CssClass="message-label" />
                <br />
                <asp:Button ID="Button7" runat="server" CssClass="asp-button" Text="Refresh!" OnClick="Button7_Click" />
            </div>

            <!-- Forms Section -->
            <div class="form-section">

                <!-- Insert Form -->
                <div class="form-card">
                    <h2>Insert Details</h2>
                    <div class="form-row">
                        <label>Reg No.</label>
                        <asp:TextBox ID="TextBox4" runat="server" />
                    </div>
                    <div class="form-row">
                        <label>Name</label>
                        <asp:TextBox ID="TextBox1" runat="server" />
                    </div>
                    <div class="form-row">
                        <label>Father's Name</label>
                        <asp:TextBox ID="TextBox2" runat="server" />
                    </div>
                    <div class="form-row">
                        <label>Mother's Name</label>
                        <asp:TextBox ID="TextBox3" runat="server" />
                    </div>
                    <div class="form-row">
                        <label>Gender</label>
                        <div class="radio-group">
                            <asp:RadioButton ID="RadioButton1" runat="server" GroupName="gen" Text="Male" />
                            <asp:RadioButton ID="RadioButton2" runat="server" GroupName="gen" Text="Female" />
                        </div>
                    </div>
                    <div class="form-row">
                        <label>Address</label>
                        <asp:TextBox ID="TextBox14" runat="server" TextMode="MultiLine" />
                    </div>
                    <div class="form-row">
                        <label>Date of Birth</label>
                        <asp:TextBox ID="TextBox5" runat="server" TextMode="Date" />
                    </div>
                    <div class="form-row">
                        <label>Time of Birth</label>
                        <asp:TextBox ID="TextBox6" runat="server" TextMode="Time" />
                    </div>
                    <div class="form-row">
                        <label>User ID</label>
                        <asp:TextBox ID="TextBox15" runat="server" />
                    </div>
                    <asp:Label ID="Label10" runat="server" CssClass="message-label" />
                    <div class="form-buttons">
                        <asp:Button ID="Button1" runat="server" CssClass="asp-button" Text="Insert" OnClick="Button1_Click" />
                        <asp:Button ID="Button2" runat="server" CssClass="asp-button" Text="Clear" OnClick="Button2_Click" />
                    </div>
                </div>

                <!-- Update/Delete Form -->
                <div class="form-card">
                    <h2>Update/Delete Details</h2>
                    <div class="form-row">
                        <label>Reg No.</label>
                        <asp:TextBox ID="TextBox7" runat="server" />
                        <asp:Button ID="Button6" runat="server" CssClass="asp-button" Text="Search" OnClick="Button6_Click" />
                    </div>
                    <div class="form-row">
                        <label>Name</label>
                        <asp:TextBox ID="TextBox8" runat="server" />
                    </div>
                    <div class="form-row">
                        <label>Father's Name</label>
                        <asp:TextBox ID="TextBox9" runat="server" />
                    </div>
                    <div class="form-row">
                        <label>Mother's Name</label>
                        <asp:TextBox ID="TextBox10" runat="server" />
                    </div>
                    <div class="form-row">
                        <label>Gender</label>
                        <div class="radio-group">
                            <asp:RadioButton ID="RadioButton3" runat="server" GroupName="gen1" Text="Male" />
                            <asp:RadioButton ID="RadioButton4" runat="server" GroupName="gen1" Text="Female" />
                        </div>
                    </div>
                    <div class="form-row">
                        <label>Address</label>
                        <asp:TextBox ID="TextBox13" runat="server" TextMode="MultiLine" />
                    </div>
                    <div class="form-row">
                        <label>Date of Birth</label>
                        <asp:TextBox ID="TextBox11" runat="server" TextMode="Date" />
                    </div>
                    <div class="form-row">
                        <label>Time of Birth</label>
                        <asp:TextBox ID="TextBox12" runat="server" TextMode="Time" />
                    </div>
                    <div class="form-row">
                        <label>User ID</label>
                        <asp:TextBox ID="TextBox16" runat="server" />
                    </div>
                    <asp:Label ID="Label19" runat="server" CssClass="message-label" />
                    <div class="form-buttons">
                        <asp:Button ID="Button3" runat="server" CssClass="asp-button" Text="Update" OnClick="Button3_Click" />
                        <asp:Button ID="Button4" runat="server" CssClass="asp-button" Text="Delete" OnClick="Button4_Click" />
                        <asp:Button ID="Button5" runat="server" CssClass="asp-button" Text="Clear" OnClick="Button5_Click" />
                    </div>
                </div>

            </div>
        </div>
    </form>
</body>
</html>
