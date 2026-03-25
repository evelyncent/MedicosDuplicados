$(document).ready(function () {
	
	let estadoFecha = false;
	
	const btnNav = document.querySelectorAll(".nav-btn");
	const formSections = document.querySelectorAll(".form-section");
	
	//const btnFinalizar = document.getElementById("generarExcel");
	//btnFinalizar.addEventListener("click", validarFecha);

	btnNav.forEach(function(btn) {
		btn.addEventListener("click", function(e) {
			e.preventDefault();
			
			const formId = btn.getAttribute("data-id-form");
			
			//Ocultamos todas las secciones del formulario
			formSections.forEach(function(section) {
				limpiarCampos(section);
            });
			
			//Obtenemos la seccion clickeada y la mostramos
			const targetSection = document.getElementById(formId);
			if (targetSection) {
				targetSection.classList.remove("d-none");
            }
			
			//Buscamos el boton activo, si existe, le removemos el estado activo
			const btnActivo = document.querySelector(".nav-btn.active");
			if (btnActivo) {
				btnActivo.classList.remove("active");
			}
			//Añadimos el estado activo al boton clickeado
			btn.classList.add("active");
		});
	});
	
	$(document).on('click', '#excelHoja1', function (e) {
		e.preventDefault();
		let codLab = $('#laboratorioSelect').val();
		if($('#laboratorioSelect').val() != null){
			//let ruta ='Z:\\APPS\\PROD\\webroot\\Avanterlatam\\medicos\\rpt\\medicos_'+ codLab + '.xlsx';
			primerHoja(codLab);
		}
		
	});
	
});

/*function downloadFile(ruta) {
    $.ajax({
        type: "POST",
        url: "Reportes.aspx/DownloadFile",
        data: JSON.stringify({ filePath: ruta }), 
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            const byteArray = Uint8Array.from(atob(response.d), c => c.charCodeAt(0));
            const blob = new Blob([byteArray], { type: "application/octet-stream" });
            const link = document.createElement('a');
            link.href = window.URL.createObjectURL(blob);
            link.download = ruta.split('\\').pop();
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
        },
        error: function (xhr, status, error) {
            alert("Error al descargar el archivo: " + xhr.responseText);
        }
    });
}*/
function primerHoja(codLab){
	$.ajax({
		type: "POST",
		url: "Reportes.aspx/PrimerHoja", // Reemplaza con el nombre de tu página ASPX
		data: JSON.stringify({ codLab: codLab }),
		contentType: "application/json; charset=utf-8",
		dataType: "json",
		success: function (response) {
			if (response.d) {
				var filePath = response.d;
				downloadFile(filePath);
			} else {
				Swal.fire('Error', 'No se pudo generar el archivo.', 'error');
			}
		},
		error: function (xhr, status, error) {
			Swal.fire('Error', 'Se produjo un error: ' + error, 'error');
		}
	});
}

function downloadFile(ruta) {
    const filePath = encodeURIComponent(ruta);
    const url = 'FileDownloadHandler.ashx?filePath=' + filePath;
    window.location.href = url;
}


function validarFecha () {
	const desde = new Date(document.getElementById('desde').value);
    const hasta = new Date(document.getElementById('hasta').value);
	
	let errorMsg = document.getElementById('error-fecha');
	
	if (isNaN(desde.getTime()) || isNaN(hasta.getTime())) {
		alert("Revisar que las fechas sean correctas");
		estadoFecha = false;
        return;
    }

    if (desde.getMonth() !== hasta.getMonth() || desde.getFullYear() !== hasta.getFullYear()) {
        alert("Las fechas deben estar dentro del mismo mes");
		estadoFecha = false;
		return;
    }
	
	if (desde > hasta) {
		alert("Desde debe ser menor a Hasta");
		estadoFecha = false;
		return;
	}
	
	estadoFecha = true;
	return;
	
}

function limpiarCampos(section) {
	section.classList.add("d-none");

    // Limpiar los campos de la sección
    const inputs = section.querySelectorAll("input");
    inputs.forEach(function(input) {
        input.value = "";
    });

   // Limpiar los selectores de la sección
    const selects = section.querySelectorAll("select");
    selects.forEach(function(select) {
		select.selectedIndex = 0;
    });
}

function obtenerFechasSemana(e) {
    const semanaInput = document.getElementById('semana').value;
    if (!semanaInput) {
        alert('Por favor seleccione una semana.');
        return;
    }

    const [anio, semana] = semanaInput.split('-W');
    const primerDiaAnio = new Date(anio, 0, 1);
    const diasAniadidos = (semana - 1) * 7;
    const lunes = new Date(primerDiaAnio.setDate(primerDiaAnio.getDate() - primerDiaAnio.getDay() + 1 + diasAniadidos));
    const viernes = new Date(lunes);
    viernes.setDate(lunes.getDate() + 4);

	console.log(`Lunes: ${lunes.toISOString().slice(0, 10)}, Viernes: ${viernes.toISOString().slice(0, 10)}`);
}

function obtenerFechasMes() {
	const mesPicker = document.getElementById('mes').value;
	if (mesPicker) {
		const [anio, mes] = mesPicker.split('-');
        const primerDia = new Date(anio, mes - 1, 1);
        const ultimoDia = new Date(anio, mes, 0);

        console.log(`Primer día: ${primerDia.toISOString().split('T')[0]}, Último día: ${ultimoDia.toISOString().split('T')[0]}`);
	} else {
			alert('Por favor seleccione un mes.');
        return;
	}            
}