<%@ Page Title="EDSLogin" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EDSLogin.aspx.vb" Inherits="AQISystem.EDSLogin" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .login-container {
            display: flex;
            justify-content: center;
            align-items: center;
            min-height: 70vh;
        }

        .login-card {
            width: 400px;
            padding: 30px;
            background: #fff;
            border-radius: 12px;
            box-shadow: 0 5px 20px rgba(0,0,0,0.15);
            border-top: 4px solid #3838f1;
        }

        .login-header {
            text-align: center;
            margin-bottom: 25px;
        }

        .login-header h2 {
            margin: 0;
            color: #333;
        }

        .login-header p {
            margin-top: 8px;
            color: #777;
            font-size: 14px;
        }

        .form-group {
            margin-bottom: 18px;
        }

        .form-group label {
            display: block;
            margin-bottom: 6px;
            font-weight: bold;
            color: #444;
        }

        .textbox {
            width: 100%;
            padding: 12px;
            border: 1px solid #d5d5d5;
            border-radius: 6px;
            box-sizing: border-box;
            font-size: 14px;
        }

        .textbox:focus {
            outline: none;
            border-color: #0078d7;
            box-shadow: 0 0 5px rgba(0,120,215,0.3);
        }

        .password-wrapper {
            position: relative;
        }

        .toggle-password {
            position: absolute;
            right: 12px;
            top: 12px;
            cursor: pointer;
            user-select: none;
        }

        .login-button {
            width: 100%;
            padding: 12px;
            border: none;
            border-radius: 6px;
            background: #0078d7;
            color: white;
            font-size: 15px;
            font-weight: bold;
            cursor: pointer;
            transition: 0.2s;
        }

        .login-button:hover {
            background: #005fa3;
        }

        .login-message {
            margin-top: 15px;
            text-align: center;
            color: red;
        }
        input{
            max-width: 100% !important;
        }
    </style>

     <div class="login-container">
        <div class="login-card">

            <div class="login-header">
                <h2>EDS Login</h2>
                <p>Please sign in to continue</p>
            </div>

            <div class="form-group">
                <label for="username">Employee No.</label>
                <input type="text" id="empno" class="textbox" placeholder="Enter Employee number" runat="server" />
            </div>

            <div class="form-group">
                <label for="password">Password</label>                
                <input type="password" id="password" class="textbox" placeholder="Enter password"  runat="server"/>                                  
            </div>

            <asp:Button ID="btnLogin" CssClass="login-button" runat="server" Text="Login" OnClick="btnLogin_Click" />
            <asp:Label ID="lblMessage" runat="server" ForeColor="Red" />

            <div id="loginMessage" class="login-message"></div>
            <div class="errormessage" style="text-align: center;">
                <p>Don't have an account or forgot password?</p>
                <p>Please call local no. <strong>2648</strong></p>
            </div>
                       
        </div>
    </div>



    <script>
        document.addEventListener("keypress", function (e) {
            if (e.key === "Enter") {
                document.getElementById("edsloginbutton").click();
            }
        });
    </script>

</asp:Content>

