<%@ Page Title="" Language="C#" MasterPageFile="~/MasterAvanter.master" AutoEventWireup="true" CodeFile="ListadoMedicos.aspx.cs" Inherits="ListadoMedicos" %>
<%@ MasterType VirtualPath="~/MasterAvanter.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <br />


<div class="mb-5" style="padding:15px;border:1px solid lightgray;background:#edfafa;">
<div class="container text-left">
  <div class="row align-items-start">
    <div class="col-8">
          <label for="labo" class="form-label">Laboratorio</label>
          <select class="form-select" id="labo">
            <option value="9999" disabled selected>-Seleccione-</option>
            <option value="5010">LOREAL</option>
            <option value="5020">EUCERIN</option>
            <option value="5040">PIERRE FABRE</option>
            <option value="5050">ANDRÓMACO</option>
            <option value="5060">ISDIN</option>
            <option value="5080">PANALAB</option>
            <option value="5090">GALDERMA</option>
            <option value="5100">BERNABÓ</option>
            <option value="5110">EUROLAB</option>

          </select>
    </div>
    <div class="col-4">
          <label for="codMed" class="form-label">CodMed</label>
         <input type="text" class="form-control" id="codMed" >
    </div>
    <div class="col">

    </div>
  </div>
  <div class="row align-items-start">
    <div class="col">
          <label for="nombreMed" class="form-label">Nombre</label>
         <input type="text" class="form-control" id="nombreMed" >
    </div>
    <div class="col">
          <label for="apellidoMed" class="form-label">Apellido</label>
         <input type="text" class="form-control" id="apellidoMed">
    </div>
    <div class="col">
          <label for="email" class="form-label">Email</label>
         <input type="email" class="form-control" id="email">
    </div>
  </div>

</div>
<div class="container-fluid mt-3">
  <button id="btnBuscarMedico" class="btn btn-primary">BUSCAR</button>
</div>
</div>

<div class="btn-group d-none botonesListado" role="group" aria-label="Basic example">
  <button type="button" class="btn btn-secondary anterior">Anterior</button>
  <button type="button" class="btn btn-secondary siguiente">Siguiente</button>
</div>
<p class="lead d-none">
  RESULTADO DE BUSQUEDA:
</p>
<div id="divTablaMedicos" class="container-fluid d-none">
  <table  class="table table-striped "style="font-size: 14px;">
  <thead>
    <tr>
      <th scope="col">codigoEnLab</th>
      <th scope="col">Apellido</th>
      <th scope="col">Nombre</th>
      <th scope="col">MN</th>
      <th scope="col">MP</th>
      <th scope="col">Email</th>
      <th scope="col">codigoInv</th>
      <th scope="col">APM</th>
      <th scope="col">Reset</th>
      <th scope="col">Edit</th>
    </tr>
  </thead>
  <tbody id="tablaMedicos">

  </tbody>
</table>
</div>
<div class="btn-group d-none botonesListado" role="group" aria-label="Basic example">
  <button type="button" class="btn btn-secondary anterior">Anterior</button>
  <button type="button" class="btn btn-secondary siguiente">Siguiente</button>
</div>
      <hr />


<div class="modal fade" id="editarMedicoMod" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
  <div class="modal-dialog modal-lg">
    <div class="modal-content">
      <div class="modal-header">
        <h1 class="modal-title fs-5" id="exampleModalLabel">Editar Médico</h1>
        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
      </div>
      <div class="modal-body">
     <div class="alert alert-info" role="alert">
          Tenga en cuenta que la modificación solo se realiza del lado de BONOSDERMO o EUROLAB <b><u>debe modificar también al médico en el CRM</b></u>.
        </div>
		<form>

			<input hidden id="codLab" />
			<input hidden id="idMedico" />
			<div class="container">
				<div class="row align-items-start">
					<div class="col">
					  <div class="mb-3">
						<label for="nombre" class="form-label">Nombre</label>
						<input type="text" class="form-control" id="nombre">
					  </div>

					  <div class="mb-3">
						<label for="mn" class="form-label">Mátricula Nacional</label>
						<input type="text" class="form-control" id="mn">
					  </div>
					</div>
					<div class="col">
						<div class="mb-3">
							<label for="apellido" class="form-label">Apellido</label>
							<input type="text" class="form-control" id="apellido">
						</div>
						<div class="mb-3">
							<label for="mp" class="form-label">Mátricula Provincial</label>
							<input type="text" class="form-control" id="mp">
						</div>
						<div class="mb-3">
						  <label for="idEspecialidad" class="form-label">Especialidad</label>
						  <select id="idEspecialidad" class="form-select">
							<option disabled selected> - Seleccione - </option>
						  </select>
						</div>

					</div>
				</div>
			</div>
		</form>


		

      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
        <button id="editarMedico" type="button" class="btn btn-primary">Save changes</button>
      </div>
    </div>
  </div>
</div>





</asp:Content>

<asp:Content ID="Content5" ContentPlaceHolderID="scripts" runat="Server">

     <script src="Content/js/listadoMedicos.js?lastmod=10-05-2024"></script>
<script>
 $('.navbar-nav.d-flex.flex-row').addClass('d-none')
</script>

</asp:Content>


