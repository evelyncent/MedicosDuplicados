var gErrorDetails = 1;
var ajaxTimeout = 50000;

function PageMethod(fn, paramArray, successFn, errorFn, context, pagePath) {
    if (pagePath == null || pagePath == undefined)
        pagePath = window.location.pathname;

    if (errorFn == null || errorFn == undefined)
        errorFn = fnAJAXError;
 
    var paramList = "";
    funcion = fn + " " + paramArray
    if (paramArray != null && paramArray != undefined) {
        if (paramArray.length > 0) {
            for (var i = 0; i < paramArray.length; i += 2) {
                if (paramList.length > 0) paramList += ',';
                paramList += '"' + paramArray[i] + '":"' + paramArray[i + 1] + '"';
            }
        }
    }
    paramList = '{' + paramList + '}';

    $.ajax({
        type: "POST",
        timeout: ajaxTimeout,
        url: pagePath + "/" + fn,
        contentType: "application/json; charset=utf-8",
        data: paramList,
        dataType: "json",
        success: successFn,
        error: errorFn,
        context: context
    });
}

function PageMethodSync(fn, paramArray, errorFn, context, pagePath) {
    if (pagePath == null || pagePath == undefined)
        pagePath = window.location.pathname;

    if (errorFn == null || errorFn == undefined)
        errorFn = fnAJAXError;

    var paramList = "";
    if (paramArray != null && paramArray != undefined) {
        if (paramArray.length > 0) {
            for (var i = 0; i < paramArray.length; i += 2) {
                if (paramList.length > 0) paramList += ',';
                paramList += '"' + paramArray[i] + '":"' + paramArray[i + 1] + '"';
            }
        }
    }
    paramList = '{' + paramList + '}';

    var ret;

    $.ajax({
        type: "POST",
        timeout: ajaxTimeout,
        url: pagePath + "/" + fn,
        contentType: "application/json; charset=utf-8",
        data: paramList,
        dataType: "json",
        async: false,
        success: function(retorno) {
            ret = retorno.d;
        },
        error: errorFn,
        context: context
    });

    return ret;
}

function fnAJAXError(response) {
    var msg = jqEvalAJAXError(response, "Ocurrio un error.", "(unknown):" + this.url + "(" + this.data + ")");
    if (response.status >= 400 && response.status < 600) {
        alert(msg);
    }
}

/*
* Retorna un mensaje de Error mas detallado 
* en base a la respuesta de una consulta AJAX
* La variable 'response' es el resultado de la invocación al método mediante AJAX.
*/
function jqEvalAJAXError(response, message, procedure, showDetails) {
    if (message == null || message == undefined)
        message = "Ocurrio un error.";

    if (procedure == null || procedure == undefined)
        procedure = "(unknown)";

    if (showDetails == null || showDetails == undefined)
        showDetails = (gErrorDetails == 1) ? true : false;

    var m = message + "\n";


    if (response.status >= 400 && response.status < 600) {
        // se produjo un 'Internal Server Error'
        // puede deberse a una excepcion
        // trato de recuperar el mensaje de la Exception

        var e;
        e = eval("(" + response.responseText + ")");
        m += e.Message + "\n";
    }


    if (showDetails == true) {
        m += "Detalles del Error: \n"
            + "status: " + response.status + "\n"
            + "statusText: " + response.statusText + "\n"
            + "responseText: " + response.responseText + "\n"
            + "@" + procedure + "\n";
    }

    return (m);
}

