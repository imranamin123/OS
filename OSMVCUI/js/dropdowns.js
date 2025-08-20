    $().ready(function () {
        debugger;

        $("#Country_Id").change(function (event) {
            debugger;
            //if ($("#Country_Id").val() > 0) {
                clearDropdowns("Country_Id");
                fillCities();
            //}
        });

        $("#City_Id").change(function (event) {
            //if ($("#City_Id").val() > 0) {
                clearDropdowns("City_Id");
                fillAreas();

            //}
        });

        $("#Area_Id").change(function (event) {
            //if ($("#Area_Id").val() > 0) {
                clearDropdowns("Area_Id");
                fillLocations();
           // }
        });

        $("#Location_Id").change(function (event) {
           // if ($("#Location_Id").val() > 0) {
                clearDropdowns("Location_Id");
                fillSchoolList();
           // }
        });

    });

    function validateForm() {
        if ($("#Country_Id").val() == "") {
            alert("Please Select Country");
            return false;
        }
        else {
            return true;
        }
    }

    function resetSearch()
    {
        fillCountries();
        $("#City_Id").html("");
        $("#Area_Id").html("");
        $("#Location_Id").html("");
    }

    function clearDropdowns(dropdown)
    {
        switch(dropdown)
        {
            case "Country_Id":
                $("#City_Id").html("");
                $("#Area_Id").html("");
                $("#Location_Id").html("");
                break;
            case "City_Id":
                $("#Area_Id").html("");
                $("#Location_Id").html("");
                break;
            case "Area_Id":
                $("#Location_Id").html("");
                break;
        }
    }

    function fillCountries() {
        debugger
        $.ajax({
            type: "GET",
            url: "/Admin/Country/GetCountrySelectList",// "@Url.Action("GetCountrySelectList", new { controller ="Country", area="Admin"})",
            traditional: true,
            data: {  },
            success: function (data) {
                debugger;
                $("#Country_Id").html(data);
                fillCities();
            },
            error: function () {
                alert("Error");
            }
        });
    }

    function fillCities() {
        debugger
        $.ajax({
            type: "GET",
            url: "/Admin/City/GetCitySelectList",// "@Url.Action("GetCitySelectList", new { controller ="City", area="Admin"})",
            traditional: true,
            data: { id: $("#Country_Id").val() },
            success: function (data) {
                debugger;
                $("#City_Id").html(data);
                //fillAreas();
                //fillSchoolList();
            },

            error: function () {
                alert("Error");
            }
        });
    }

    function fillAreas() {
        debugger;
        $.ajax({
            type: "GET",
            url: "/Admin/Area/GetAreaSelectList",//"@Url.Action("GetAreaSelectList", new {controller="Area", area = "Admin"})",
            traditional: true,
            data: { id: $("#City_Id").val() },
            success: function (data) {
                debugger;
                $("#Area_Id").html(data);
                //$("#lnkCreate").attr("href", "/Admin/Location/Create/" + $('#Area_Id').val());
               // fillLocations();
                //fillSchoolList();
            },

            error: function () {
                alert("Error");

            }
        });
    }

    function fillLocations() {
        debugger;
        $.ajax({
            type: "GET",
            url: "/Admin/Location/GetLocationSelectList",// "@Url.Action("GetLocationSelectList", new { controller = "Location", area = "Admin" })",
            traditional: true,
            data: { id: $("#Area_Id").val() },
            success: function (data) {
                $("#Location_Id").html(data);
                //fillSchoolList();

                //$("#data").html(data);
            },

            error: function () {
                alert("Error");

            }
        });
    }

