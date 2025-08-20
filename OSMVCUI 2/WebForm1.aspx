<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="OSMVCUI.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="Scripts/jquery-1.10.2.js"></script>
    <link href="Content/bootstrap-datepicker3.css" rel="stylesheet" />
    <script src="Scripts/bootstrap-datepicker.min.js"></script>

</head>
<body>
    <form id="form1" runat="server">
        <div >
            <input class="form-control dt" id="date" name="date" placeholder="MM/DD/YYY" type="text" />
        </div>
    </form>

    <script>
        $(document).ready(function () {
            alert("");
            debugger;
            var date_input = $('input[name="date"]'); //our date input has the name "date"
            var container = $('.dt'); //.length > 0 ? $('.bootstrap-iso form').parent() : "body";
            debugger;
            $('.dt').datepicker({
                format: 'mm/dd/yyyy',
                //container: container,
                todayHighlight: true,
                autoclose: true,
            });
            alert("");
        });
    </script>    
</body>
</html>
