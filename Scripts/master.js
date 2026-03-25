function inicioMaster() {
    var menu = PageMethodSync(
             "armaMenu",
             null,
             getDocError,
             null,
             "Default.aspx");

    $("#menuprincipal").html('');
    $("#menuprincipal").append(menu.contenido);
    $("#usrlog").html(menu.cabecera);
    $("#usrlog").data("laboratorio",menu.id);

    $("#btnCerrar").on("click", function () {
       
        var menu = PageMethodSync(
           "salir",
           null,
           getDocError,
           null,
           "Default.aspx");
        window.open("login.aspx","_self");
    });
    //$("#menuprincipal").append("<nav class='navbar navbar-expand-lg navbar-dark bg-barra'><a class='navbar-brand' href = '#' > AVANTER</a ><button class='navbar-toggler' type='button' data-toggle='collapse' data-target='#navbarSupportedContent' aria-controls='navbarSupportedContent' aria-expanded='false' aria-label='Toggle navigation'><span class='navbar-toggler-icon'></span></button><div class='collapse navbar-collapse' id='navbarSupportedContent'><ul class='navbar-nav mr-auto'><li class='nav-item'><a class='nav-link' href='#'>Link</a></li><li class='nav-item dropdown'><a class='nav-link dropdown-toggle' href='#' id='A1' role='button' data-toggle='dropdown' aria-haspopup='true' aria-expanded='false'>Dermocosmética</a><div class='dropdown-menu' aria-labelledby='navbarDropdown'><a class='dropdown-item' href='DermoGestionNC.aspx'>Gestion NC</a><a class='dropdown-item' href='listasPrecios.aspx'>Listas de precios</a><div class='dropdown-divider'></div><a class='dropdown-item' href='#'>Something else here</a></div></li></ul></div></nav><form class='form-inline my-2 my-lg-0'><label>BIENVENIDO</label><label id='usrlog'></label></form></div></nav>");
}