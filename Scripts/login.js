function inicio() {
  
    //$(".alert").alert('close');

    $("#ingresar").on("click", function () {
        var usuario = $("#usuario").val();
        var pass = $("#pass").val();
        
        if (usuario.length > 3 && pass.length > 5)
        {
           
            var us = PageMethodSync(
                "autenticar",
                ["usuario", usuario, "pass", pass],
                getDocError,
                null,
                "login.aspx");

            if (us.id == 0) {
                window.open("default.aspx", "_self");
            }
            else {
                alert(us.contenido);
            }
        }
    });

}