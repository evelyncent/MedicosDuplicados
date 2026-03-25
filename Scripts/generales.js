function fechaActual(sumames) {
    var mydate = new Date();
    var month = mydate.getMonth() + 1 + sumames;
    var day = mydate.getDate();

    var year = mydate.getYear()
    if (year < 1000)
        year += 1900
    if (day < 10)
        day = '0' + day;

    if (month < 10)
        month = '0' + month;

    return day + '/' + month + '/' + year;
}
function getDocError(response) {
    var msg = jqEvalAJAXError(response, "Ocurrio un Error ", response.responseJSON.Message);
    //    $(document).ready(function () {
    mensajesalSitio("Error", msg, "rojo");
}
function msjeErrorModal(error) {
    $("#myModal .modal-body p").html("");
    $("#myModal .modal-body").append("<p>" + error + "</p>");
    $("#myModal").modal("show");
}
function msjeModal(error) {
    $("#mensajes .modal-body p").html("");
    $("#mensajes .modal-body").append("<p>" + error + "</p>");
    $("#mensajes").modal("show");
}
function menu() {
    var cambio = false;
    $('.nav li a').each(function (index) {
        if (this.href.trim() == window.location) {
            $(this).parent().addClass("active");
            cambio = true;
        }
    });
    if (!cambio) {
        $('.nav li:first').addClass("active");
    }
  
}

var holamundo="inicio";
function llenarCombo(selector, datos, campo1, campo2, campo3, id, descripcion) {
    $('#' + selector).html("");
    $('#' + selector).append($("<option></option>").attr("value", "0").text("Seleccione"));
    $.each(datos, function () {
        $('#' + selector).append($("<option></option>").attr("value", this[id]).text(this[descripcion]));
        if (campo3 != "")
            $('#' + selector).data(this[descripcion], new crearObj(this[campo1], this[campo2], this[campo3]));
        else
            if (campo2 != "")
                $('#' + selector).data(this[descripcion], new crearObj(this[campo1], this[campo2]));
            else
                if (campo1 != "")
                    $('#' + selector).data(this[descripcion], this[campo1]);
    });
}
function crearObj(campo1, campo2, campo3) {
    this.campo1 = campo1;
    this.campo2 = campo2;
    this.campo3 = campo3;
    return this;
}

function validaCuit(sCUIT) {
    var aMult = '5432765432';
    var aMult = aMult.split('');

    if (sCUIT && sCUIT.length == 11) {
        aCUIT = sCUIT.split('');
        var iResult = 0;
        for (i = 0; i <= 9; i++) {
            iResult += aCUIT[i] * aMult[i];
        }
        iResult = (iResult % 11);
        iResult = 11 - iResult;

        if (iResult == 11) iResult = 0;
        if (iResult == 10) iResult = 9;

        if (iResult == aCUIT[10]) {
            return true;
        }
    }
    return false;
}

function fechaJsonaFecha(fjson) {
    var dateString = fjson.substr(6);
    var currentTime = new Date(parseInt(dateString));
    var month = currentTime.getMonth() + 1;
    var day = currentTime.getDate();
    if (day < 10)
        day = '0' + day;

    if (month < 10)
        month = '0' + month;
    var year = currentTime.getFullYear();
    var date = day + "/" + month + "/" + year;
    return date;
}
function mensajesalSitio(titulo, mensaje,colortit) {
    $("#mensajes .modal-body p").html("");
    $("#mensajes .modal-header h4").html(titulo);
    $("#mensajes .modal-header h4").removeClass("rojo blue negro");
    $("#mensajes .modal-header h4").addClass(colortit);
    $("#mensajes .modal-body").html("");
    $("#mensajes .modal-body").append("<p>" + mensaje + "</p>");
    $("#mensajes").modal("show");
}
function mensajesalSitioOcultar() {
    $("#mensajes").modal("hide");
}
/********************COMPARA FECHA 1 Y FECHA2 FECHA1<FECHA2: 1, FECHA2<FECHA1 -1, IGUALES 0 ****************************/
function comparaFechas(Fecha,Fecha2) {
    Hoy = new Date(); //Fecha actual del sistema
    var Fecha1 = new Date(Fecha.substring(6), Fecha.substring(3, 5)-1, Fecha.substring(0, 2));

    var mes = Fecha1.getMonth() + 1 ;
    var dia = Fecha1.getDate();

    var anio = Fecha1.getYear()
    if (anio < 1000)
        anio += 1900

    var AnyoFecha1 = anio;
    var MesFecha1 =mes ;
    var DiaFecha1 = dia;

    var mydate = new Date(Fecha2.substring(6), Fecha2.substring(3, 5) - 1, Fecha2.substring(0, 2));

    var month = mydate.getMonth() + 1 ;
    var day = mydate.getDate();

    var year = mydate.getYear()
    if (year < 1000)
        year += 1900

    var AnyoHoy = year;
    var MesHoy = month;
    var DiaHoy = day;

    if (AnyoFecha1 < AnyoHoy) {
        return 1;
       // alert("La fecha introducida es anterior a Hoy");
    }
    else {
        if (AnyoFecha1 == AnyoHoy && MesFecha1 < MesHoy) {
            //            alert("La fecha introducida es anterior a Hoy");
            return 1;
        }
        else {
            if (AnyoFecha1 == AnyoHoy && MesFecha1 == MesHoy && DiaFecha1 < DiaHoy) {
                return 1;
//                alert("La fecha introducida es anterior a Hoy");
            }
            else {
                if (AnyoFecha1 == AnyoHoy && MesFecha1 == MesHoy && DiaFecha1 == DiaHoy) {
                    //                    alert("Has introducido la fecha de Hoy");
                    return 0;
                }
                else {
                    return -1;
//                    alert("La fecha introducida es posterior a Hoy");
                }
            }
        }
    }
}