var ClsSettings = {
    GetAll: function () {
        Helper.AjaxCallGet("https://localhost:7293/api/Setting", {}, "json",
            function (data) {
                $('#lnkFacebook').attr("href", data.facebookLink);
                $("#lnkYoutube").attr("href", data.youtubeLink);
                $("#lnkTwitter").attr("href", data.twitterLink);
                $("#lnkInstigram").attr("href", data.instigramLink);
            }, function () {  });
    }
}

ClsSettings.GetAll();