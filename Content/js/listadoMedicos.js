/* VARIABLES */

var tabla;
var pagActual = 1;
var tabla;
var cantPags;
var maxPorPag = 10;

var medicosList = undefined;

$(document).ready(function () 
{
//$('.navbar-nav').addClass('d-none')
	tabla = document.querySelector('#tablaMedicos');

	$('#btnBuscarMedico').on('click',function(e){
		e.preventDefault();
		if($('#labo').val()!= null){
			pagActual = 1;
			$('#resultbusq-title').removeClass('d-none');
			$('#divTablaMedicos').removeClass('d-none');

			armarTabla($('#labo').val(),$('#codMed').val(),$('#apellidoMed').val(),$('#nombreMed').val(),$('#email').val(),pagActual,maxPorPag);
		}
		else{
			Swal.fire({
				icon: 'error',
				title: 'Seleccione un laboratorio',
                icon: 'error',
                confirmButtonColor: '#3085d6',
                cancelButtonColor: '#d33',
            })
			
		}
	});

	$(".anterior").on("click", function (e) {
		e.preventDefault();
		anterior($('#labo').val(),maxPorPag);
	});

	$(".siguiente").on("click", function (e) {
		e.preventDefault();
		siguiente($('#labo').val(),maxPorPag);
	});
	
	//resetear medico
	$(document).on('click', '.resetearMedico', function (e) {
		e.preventDefault();
		Swal.fire({
                    title: 'Esta seguro?',
                    icon: 'warning',
                    showCancelButton: true,
                    confirmButtonColor: '#3085d6',
                    cancelButtonColor: '#d33',
                    confirmButtonText: 'Resetear Médico'
                }).then((result) => {
                    if (result.value == true) {
						//console.log("reseteariamos")
                        resetearMedico($('#labo').val(),$(this).attr("id"))
                    }
                })
	});
	
	//open editar medico modal
	$(document).on('click', '.editarMedico', function (e) {
		e.preventDefault();
		let idMedicoSelect = parseInt($(this).attr("id"));


		medicosList.forEach(function(medico) {
			if (medico.idMedico === idMedicoSelect) {
				$('#codLab').val(medico.codLab);
				$('#idMedico').val(medico.idMedico);
				$('#nombre').val(medico.nombre);
				$('#apellido').val(medico.apellido);
				$('#mn').val(medico.numMatriculaN);
				$('#mp').val(medico.numMatriculaP);
				$('#idEspecialidad').val(medico.idEspecialidad);
				$('#editarMedicoMod').modal("show");
			}
		});
	});
	
	//editar medico
	$(document).on('click', '#editarMedico', function (e) {
		e.preventDefault();
		let codLab = $('#codLab').val();
		let idMedico = parseInt($('#idMedico').val());
		let nombre = $('#nombre').val().trim();
		let apellido = $('#apellido').val().trim();
		let mn = $('#mn').val().trim();
		if (mn === '') {
			mn = '-';
		}
		let mp = $('#mp').val().trim();
		if (mp === '') {
			mp = '-';
		}
		let idEspecialidad = $('#idEspecialidad').val();
		editarMedico(codLab,idMedico,nombre,apellido,mn,mp,idEspecialidad);
	});
	
	//traer especialidades labo seleccionado
	$(document).on('change', '#labo', function (e) {
		e.preventDefault();
		getEspecialidades($('#labo').val() );
	});
	
});

function anterior(codLab,maxPorPag){
	pagActual--;
	armarTabla($('#labo').val(),$('#codMed').val(),$('#apellidoMed').val(),$('#nombreMed').val(),$('#email').val(),pagActual,maxPorPag);
}
function siguiente(codLab,maxPorPag){
	pagActual++;
	armarTabla($('#labo').val(),$('#codMed').val(),$('#apellidoMed').val(),$('#nombreMed').val(),$('#email').val(),pagActual,maxPorPag);
}


function resetearMedico(codlab,idMedico) {

	let resultado = PageMethodSync(
	"resetMedicoLabo",
        [
            "codLab", codlab,
            "idMedico", idMedico
        ],
        getDocError,
        null,
        "ListadoMedicos.aspx");

		Swal.fire({
                    title: resultado,
                    icon: 'warning',
                    showCancelButton: true,
                    confirmButtonColor: '#3085d6',
                    cancelButtonColor: '#d33',
                });
        //$('#resultadoReset').text(resultado)
        //$('#myModal').modal('show')
}

function getEspecialidades(codlab) {

	let resultado = PageMethodSync(
	"getEspecialidades",
        [
            "codLab", codlab
        ],
        getDocError,
        null,
        "ListadoMedicos.aspx");
	$('#idEspecialidad').empty();
	$('#idEspecialidad').append('<option value="-1" disabled selected> - Seleccione - </option>');
	resultado.forEach(function(esp) {
		$('#idEspecialidad').append('<option value="'+ esp.idEspecialidad +'">' + esp.nombre + '</option>');
	});
	//console.log(resultado);
}

function editarMedico(codlab,idMedico,nombre,apellido,mn,mp,idEspecialidad) {

	let resultado = PageMethodSync(
	"editMedicoLabo",
        [
            "codLab", codlab,
            "idMedico", idMedico,
			"nombre", nombre,
			"apellido", apellido,
			"mn", mn,
			"mp", mp,
			"idEspecialidad", idEspecialidad,
        ],
        getDocError,
        null,
        "ListadoMedicos.aspx");
		$('#editarMedicoMod').modal("hide");
	if(resultado == 0){
		
		Swal.fire({
            title: "Médico Modificado",
            icon: 'warning'
        });
	}
	else{
		Swal.fire({
            title: "Ocurrio un error",
            icon: 'error'
        });
		
	}

}


function armarTabla(codlab,codMed,apellido,nombre,email,pagActual,max) {

	medicosList = PageMethodSync(
	"getMedicos",
        [
            "codLab", codlab,
            "codMed", codMed,
            "apellidoMed", apellido,
            "nombreMed", nombre,
            "email",email,
            "pagActual",pagActual,
            "max",max
        ],
        getDocError,
        null,
        "ListadoMedicos.aspx");

    if (medicosList.length == 0 || medicosList == undefined) {
		$('.botonesListado').addClass('d-none');
		$('#divTablaMedicos').addClass('d-none');
		//$('#resultbusq-title').text('NO HAY RESULTADOS DE SU BÚSQUEDA');
        tabla.innerHTML = "";
    }
	else{
		$('.botonesListado').removeClass('d-none');
		$('#divTablaMedicos').removeClass('d-none');
		//$('#resultbusq-title').text('RESULTADOS DE BÚSQUEDA');
		
		if ( (medicosList[0].cantReg % maxPorPag) != 0) {
			cantPags = Math.floor(medicosList[0].cantReg / maxPorPag) + 1;
		}
		else {
			cantPags = medicosList[0].cantReg / maxPorPag;
		}

		tabla.innerHTML = "";
		for (let i = 0; i < medicosList.length; i++) {
			if(medicosList[i].email.length>0)
			tabla.innerHTML += '<tr><th scope="row">'+ medicosList[i].codigoEnLab + '</th><td>'
				+ medicosList[i].apellido + '</td><td>'
				+ medicosList[i].nombre + '</td><td>'
				+ medicosList[i].numMatriculaN + '</td><td>'
				+ medicosList[i].numMatriculaP + '</td><td>'
				+ medicosList[i].email + '</td><td>'
				+ medicosList[i].codigo + '</td><td>'
				+ medicosList[i].APM + '</td><td><button id="'+ medicosList[i].idMedico + '" class="btn resetearMedico" style="border: 1px solid gray;background: #beb6b657;padding: 5px 10px;">'
				+  ' <img src="Content/refresh-circle.svg" width="20" alt="reset"></button></td>' 
				+'</td><td><button id="'+ medicosList[i].idMedico + '" class="btn editarMedico" style="border: 1px solid gray;background: #beb6b657;padding: 5px 10px;">'
				+  ' <img src="Content/pencil-fill.svg" width="20" alt="editar"></button></td>'
		
				
				+'</tr>';
			else
			tabla.innerHTML += '<tr><th scope="row">'+ medicosList[i].codigoEnLab + '</th><td>'
				+ medicosList[i].apellido + '</td><td>'
				+ medicosList[i].nombre + '</td><td>'
				+ medicosList[i].numMatriculaN + '</td><td>'
				+ medicosList[i].numMatriculaP + '</td><td>'
				+ medicosList[i].email + '</td><td>'
				+ medicosList[i].codigo + '</td><td>'
				+ medicosList[i].APM + '</td><td></td>'
				+'</td><td><button id="'+ medicosList[i].idMedico + '" class="btn editarMedico" style="border: 1px solid gray;background: #beb6b657;padding: 5px 10px;">'
				+  ' <img src="Content/pencil-fill.svg" width="20" alt="editar"></button></td>'
	
				+'</tr>';
		}
		
		if ( cantPags == 1) {
			$("#siguiente").addClass('d-none');
			$("#anterior").addClass('d-none');
		}
	
		if(pagActual == 1){
			$(".anterior").addClass('d-none');
		}
		else{
			$(".anterior").removeClass('d-none');
		}
	
		if(pagActual == cantPags){
			$(".siguiente").addClass('d-none');
		}
		else{
			$(".siguiente").removeClass('d-none');
		}
				
	}

}