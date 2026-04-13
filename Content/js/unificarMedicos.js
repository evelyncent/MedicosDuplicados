/* VARIABLES */

var tabla;
var pagActual = 1;
var tabla;
var cantPags;
var maxPorPag = 10;

let paginaActual = 1;
const registrosPorPagina = 10;

var medicosList = undefined;

$(document).ready(function () {
  $(".navbar-nav").removeClass("d-none");
  tabla = document.querySelector("#tablaMedicos");
    const maxChecks = 2;
    const tableBody = document.getElementById("tablaMedicos");

//getProvincias();

  $("#btnBuscarMedico").on("click", function (e) {
    e.preventDefault();
	paginaActual = 1;
    if ($("#labo").val() != null) {
		Swal.showLoading();
      obtenerMedicos()
        .then((medicosList) => {
			console.log(medicosList);
          armarTabla(medicosList); // Llamada a armarTabla con medicosList
        })
        .catch((error) => {
          console.error("Error al obtener médicos:", error);
        });
    } else {
      Swal.fire({
        icon: "error",
        title: "Seleccione un laboratorio",
        icon: "error",
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
      });
    }
  });

    tableBody.addEventListener("click", function(e) {
        const target = e.target;
        const tr = target.closest("tr");
        if (tr) {
            const checkbox = tr.querySelector(".form-check-input");

            if (checkbox) {
                if (checkbox.checked) {
                    checkbox.checked = false;
                } else {
                    const checkedCheckboxes = tableBody.querySelectorAll(".form-check-input:checked");

                    if (checkedCheckboxes.length < maxChecks) {
                        
                        checkbox.checked = true;
                    } else {
                       
                        Swal.fire({text:`No puedes seleccionar más de ${maxChecks} filas.`});;
                    }
                }
            }
        }
    });

	$(document).on('click', '#btnUnificarModal',function(e){
		e.preventDefault();
		const checkedCheckboxes = document.querySelectorAll("#tablaMedicos .form-check-input:checked");
		if (checkedCheckboxes.length !== 2) {
			Swal.fire({text:"Debes seleccionar exactamente dos médicos."});;
			return;
		}
		
		const selectedIds = Array.from(checkedCheckboxes).map(checkbox => parseInt(checkbox.value));

		// Buscamos los médicos en medicosList
		const selectedMedicos = medicosList.filter(medico => selectedIds.includes(medico.idMedico));

		if (selectedMedicos.length !== 2) {
			alert("Error al encontrar los médicos seleccionados.");
			return;
		}

		// Llenamos el modal con los datos de los médicos seleccionados
		fillModalWithMedicos(selectedMedicos); 
	})

  $(document).on("change", "#labo", function (e) {
    e.preventDefault();
    getEspecialidades($("#labo").val());
  });

  document.querySelectorAll(".anterior").forEach((boton) => {
    boton.addEventListener("click", () => {
      if (paginaActual > 1) {
        paginaActual--;
        armarTabla(medicosList);
      }
    });
  });

  document.querySelectorAll(".siguiente").forEach((boton) => {
    boton.addEventListener("click", () => {
      if (paginaActual * registrosPorPagina < medicosList.length) {
        paginaActual++;
        armarTabla(medicosList);
      }
    });
  });
  
  //limpiar modal
      $('#medicosModal').on('hidden.bs.modal', function () {
        clearModalInputs();
    });
});

function getProvincias() {
  let resultado = PageMethodSync(
    "getProvincias",
    null,
    getDocError,
    null,
    "UnificarMedicos.aspx"
  );

  if (resultado && resultado.Success) {
    $("#provincia1, #provincia2").empty();
    $("#provincia1, #provincia2").append(
      '<option value="-1" disabled selected> - Seleccione - </option>'
    );

    resultado.Data.forEach(function (pro) {
      $("#provincia1, #provincia2").append(
        '<option value="' + pro.idEspecialidad + '">' + pro.nombre + "</option>"
      );
    });
  } else {
    alert("Error al obtener las especialidades: " + resultado.ErrorMessage);
  }
}

function getEspecialidades(codlab) {
  let resultado = PageMethodSync(
    "getEspecialidades",
    ["codLab", codlab],
    getDocError,
    null,
    "UnificarMedicos.aspx"
  );

  // Verificar si el resultado contiene una respuesta exitosa
  if (resultado && resultado.Success) {
    $("#especialidad1, #especialidad2").empty();
    $("#especialidad1, #especialidad2").append(
      '<option value="-1" disabled selected> - Seleccione - </option>'
    );

    // Poblar el dropdown con las especialidades obtenidas
    resultado.Data.forEach(function (esp) {
      $("#especialidad1, #especialidad2").append(
        '<option value="' + esp.idEspecialidad + '">' + esp.nombre + "</option>"
      );
    });
  } else {
    alert("Error al obtener las especialidades: " + resultado.ErrorMessage);
  }
}

function getProvincias() {
  let resultado = PageMethodSync(
    "getEspecialidades",
    ["codLab", codlab],
    getDocError,
    null,
    "UnificarMedicos.aspx"
  );

  // Verificar si el resultado contiene una respuesta exitosa
  if (resultado && resultado.Success) {
    $("#especialidad1, #especialidad2").empty();
    $("#especialidad1, #especialidad2").append(
      '<option value="-1" disabled selected> - Seleccione - </option>'
    );

    // Poblar el dropdown con las especialidades obtenidas
    resultado.Data.forEach(function (esp) {
      $("#especialidad1, #especialidad2").append(
        '<option value="' + esp.idEspecialidad + '">' + esp.nombre + "</option>"
      );
    });
  } else {
    alert("Error al obtener las especialidades: " + resultado.ErrorMessage);
  }
}




function obtenerMedicos() {
  return new Promise((resolve, reject) => {
    $.ajax({
      type: "POST",
      url: "UnificarMedicos.aspx/getMedicos",
      data: JSON.stringify({
        codLab: $("#labo").val(),
        codMed: $("#codMed").val(),
        apellidoMed: $("#apellidoMed").val(),
        nombreMed: $("#nombreMed").val(),
        idMedico: 0,
      }),
      contentType: "application/json; charset=utf-8",
      dataType: "json",
      success: function (response) {
        if (response.d.Success) {
            medicosList = response.d.Data;
			Swal.close()
			resolve(medicosList);

        } else {

            Swal.fire({
                icon: 'error',
                title: 'Error',
                text: 'Error al obtener médicos: ' + response.d.ErrorMessage
            });
        }
        
      },
      error: function (xhr, status, error) {
        console.error("Error al obtener médicos: " + error);
        reject(error);
      },
    });
  });
}
function armarTabla(medicosList) {
  $("#divTablaMedicos").removeClass("d-none");
  $(".botonesListado").removeClass("d-none");

  const tabla = document.getElementById("tablaMedicos");
  tabla.innerHTML = "";

  if (!Array.isArray(medicosList) || medicosList.length === 0) {
    tabla.innerHTML =
      "<tr><td colspan='9'>No se encontraron resultados.</td></tr>";
    return;
  }

  const inicio = (paginaActual - 1) * registrosPorPagina;
  const fin = inicio + registrosPorPagina;
  const medicosPaginados = medicosList.slice(inicio, fin);



let fragment = document.createDocumentFragment();
for (let i = 0; i < medicosPaginados.length; i++) {
	
    let tempTr = document.createElement('tr');
    tempTr.innerHTML = tMedico(medicosPaginados[i]).trim();
    
    fragment.appendChild(tempTr);
}

tabla.appendChild(fragment);

  // Habilitar/deshabilitar botones según la página actual
  /*document.getElementById('anterior').disabled = paginaActual === 1;
    document.getElementById('siguiente').disabled = fin >= medicosList.length;*/
}



function tMedico(medico) {
    return `
        <tr>
			<td><input class="form-check-input" type="checkbox" value="${medico.idMedico}" id="idMedico${medico.idMedico}"></td>
            <th scope="row">${medico.codigoEnLab}</th>
            <td>${medico.apellido}</td>
            <td>${medico.nombre}</td>
            <td>${medico.numMatriculaN}</td>
            <td>${medico.numMatriculaP}</td>
            <td>${medico.email}</td>
            <td>${medico.codigo}</td>
            <td>${medico.APM}</td>
        </tr>`;
}

function fillModalWithMedicos(medicos) {
    console.log(medicos);
    const medico1 = medicos[0];
    $("#codigoInterno1").val(medico1.codigoEnLab || "");
    $("#dni1").val(medico1.DNI || "");
    $("#nombre1").val(medico1.nombre || "");
    $("#apellido1").val(medico1.apellido || "");
    $("#email1").val(medico1.email || "");
    $("#cantRecetas1").val(medico1.recetasUtilizadas || 0);
    $("#fechaUltimaReceta1").val(medico1.fechaUltRta ? convertToDateString(medico1.fechaUltRta) : "");
    $("#matNac1").val(medico1.numMatriculaN || "");
    $("#matProv1").val(medico1.numMatriculaP || "");
    $("#provincia1").val(medico1.idProvincia || "");
    $("#localidad1").val(medico1.localidad || "");
    $("#celular1").val(medico1.celular || "");
	$("#especialidad1").val(medico1.idEspecialidad || -1);

    // Llenamos el modal con los datos del segundo médico
    const medico2 = medicos[1];
    $("#codigoInterno2").val(medico2.codigoEnLab || "");
    $("#dni2").val(medico2.DNI || "");
    $("#nombre2").val(medico2.nombre || "");
    $("#apellido2").val(medico2.apellido || "");
    $("#email2").val(medico2.email || "");
    $("#cantRecetas2").val(medico2.recetasUtilizadas || 0);
    $("#fechaUltimaReceta2").val(medico2.fechaUltRta ? convertToDateString(medico2.fechaUltRta) : "");
    $("#matNac2").val(medico2.numMatriculaN || "");
    $("#matProv2").val(medico2.numMatriculaP || "");
    $("#provincia2").val(medico2.idProvincia || "");
    $("#localidad2").val(medico2.localidad || "");
    $("#celular2").val(medico2.celular || "");
	$("#especialidad2").val(medico2.idEspecialidad || -1);
}

function convertToDateString(dateString) {
    const timestamp = parseInt(dateString.match(/\/Date\((\d+)\)\//)[1]);

    const date = new Date(timestamp);

    const day = String(date.getDate()).padStart(2, '0');
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const year = date.getFullYear();

    return `${day}/${month}/${year}`;
}


function clearModalInputs() {
    $('#medicosModal input[type="text"], #medicosModal input[type="date"], #medicosModal input[type="number"], #medicosModal select').val('');

    $('#medicosModal input[type="checkbox"], #medicosModal input[type="radio"]').prop('checked', false);
	$('#medico2').removeClass('selected').removeClass('deselected')
	$('#medico1').removeClass('selected').removeClass('deselected')
}

$(document).on("click", "#btnConfirmarUnificacion", function (e) {
    e.preventDefault();

    // Verificamos cuál de los dos médicos fue seleccionado como principal en el modal
    const radioSeleccionado = document.querySelector('input[name="medicoSelect"]:checked');

    if (!radioSeleccionado) {
        Swal.fire("Atención", "Debes seleccionar cuál de los dos médicos será el Principal.", "info");
        return;
    }

    // Obtenemos los IDs reales de los checkboxes seleccionados en la tabla
    const checkedCheckboxes = document.querySelectorAll("#tablaMedicos .form-check-input:checked");
    const idMedico1 = checkedCheckboxes[0].value;
    const idMedico2 = checkedCheckboxes[1].value;

    // Si el radio seleccionado es el del Médico 1, ese es el principal. Si no, es el 2.
    let idPrincipal, idDuplicado;
    if (radioSeleccionado.id === "medico1Radio") {
        idPrincipal = idMedico1;
        idDuplicado = idMedico2;
    } else {
        idPrincipal = idMedico2;
        idDuplicado = idMedico1;
    }

    const codLab = $("#labo").val();

    Swal.fire({
        title: '¿Confirmar unificación?',
        text: "Se moverán todas las recetas y mensajes al médico principal. Esta acción no se puede deshacer.",
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#3085d6',
        cancelButtonColor: '#d33',
        confirmButtonText: 'Sí, unificar',
        cancelButtonText: 'Cancelar'
    }).then((result) => {
        if (result.isConfirmed) {
            Swal.showLoading();

            $.ajax({
                type: "POST",
                url: "UnificarMedicos.aspx/ProcesarUnificacion",
                data: JSON.stringify({
                    idPrincipal: parseInt(idPrincipal),
                    idDuplicado: parseInt(idDuplicado),
                    codLab: codLab
                }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    if (response.d.Success) {
                        Swal.fire('¡Logrado!', 'Los médicos han sido unificados correctamente.', 'success');
                        $('#medicosModal').modal('hide');
                        // Refrescamos la búsqueda para ver los cambios
                        $("#btnBuscarMedico").click();
                    } else {
                        Swal.fire('Error de Validación', response.d.ErrorMessage, 'error');
                    }
                },
                error: function (xhr, status, error) {
                    Swal.fire('Error', 'No se pudo procesar la unificación.', 'error');
                }
            });
        }
    });
});