<%@ Page Title="" Language="C#" MasterPageFile="~/MasterAvanter.master" AutoEventWireup="true" CodeFile="Reportes.aspx.cs" Inherits="Reportes" %>
<%@ MasterType VirtualPath="~/MasterAvanter.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
	<meta http-equiv="Content-Security-Policy" content="default-src 'self' 'unsafe-inline' 'unsafe-eval'; script-src 'self' 'unsafe-inline' 'unsafe-eval'">
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

  <!--<div class="mb-5" style="padding:15px;border:1px solid lightgray;background:#edfafa;">
    <h5>Formulario de Reporte</h5>

        <div class="form-group ">
            <label for="laboratorioSelect">Laboratorio</label>
            <select class="form-control" id="laboratorioSelect">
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
        <div class="form-group mb-3">
            <label>Rango de Fechas:</label>
            <div class="input-daterange input-group" id="datepicker">
                <input type="date" class="input-sm form-control" name="start" />
                <span class="input-group-addon" style="padding-left: 20px;padding-right: 20px;">a</span>
                <input type="date" class="input-sm form-control" name="end" />
            </div>
        </div>
        <button type="button" class="btn btn-primary" id="excelHoja1" >EXCEL Médicos</button>
    </div>-->


<div class="card text-center">
  <div class="card-header">
    <ul class="nav nav-pills card-header-pills">
      <li class="nav-item">
        <a class="nav-link active nav-btn" href="#" data-id-form="medicos">Médicos</a>
      </li>
      <li class="nav-item">
        <a class="nav-link nav-btn" href="#" data-id-form="recetas">Recetas</a>
      </li>
      <li class="nav-item">
        <a class="nav-link nav-btn" href="#" data-id-form="reportes">Reporte Mensual</a>
      </li>
    </ul>
  </div>
  <div class="card-body">
	<form>
		<div id="medicos" class="grid text-center form-section">
			<div class="row mb-5">
				<div class="col-6">
					<div class="form-group mb-3">
						<label for="laboratorioSelect" class="form-label" style="display: block; font-weight: 600; text-align: left;">Laboratorio</label>
						<select class="form-control" id="laboratorioSelect">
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
				</div>
				
				<div class="col-6">
					<div class="form-group mb-3">
						<label for="apm" class="form-label" style="display: block; font-weight: 600; text-align: left;">APM</label>
						<select class="form-control" id="apm">
						   <option value="9999" disabled selected>-Seleccione-</option>
						   <option value="1">Juanma</option>
						   <option value="2">Mica</option>
						   <option value="4">Roxana</option>
						   <option value="5">Alberto</option>
						</select>
					</div>
				</div>
			</div>
			<div style="text-align: end;">
				<button type="button" class="btn btn-primary" id="excelHoja1">Generar Excel</button>
				<button type="button" class="btn btn-success" id="generarCsv1">Generar .csv</button>
			</div>
		</div>
		
		<div id="recetas" class="form-section d-none">
			<div class="row mb-5">
				<div class="col-12 col-md-4">
					<div class="form-group mb-3">
						<label for="laboratorioSelectRec" class="form-label" style="display: block; font-weight: 600; text-align: left;">Laboratorio</label>
						<select class="form-control" id="laboratorioSelectRec">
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
				</div>
			
				<div class="col-12 col-md-4">
					<div class="form-group mb-3">
						<label for="desde" class="form-label" style="display: block; font-weight: 600; text-align: left;">Desde</label>
						<div class="input-daterange input-group" id="datepicker">
							<input type="date" class="input-sm form-control" name="start" id="desde" />
						</div>
					</div>
				</div>
				
				<div class="ccol-12 col-md-4">
					<div class="form-group mb-3">
						<label for="hasta" class="form-label" style="display: block; font-weight: 600; text-align: left;">Hasta</label>
						<div class="input-daterange input-group" id="datepicker">
							<input type="date" class="input-sm form-control" name="end" id="hasta" />
						</div>
					</div>
				</div>
				
			</div>
			
			<div style="text-align: end;">
				<button type="button" class="btn btn-primary" id="excelHoja2">Generar Excel</button>
				<button type="button" class="btn btn-success" id="generarCsv2">Generar .csv</button>
			</div>
		</div>
		
		<div id="reportes" class="form-section d-none">
			<div class="row mb-5">
				<div class="col-12 col-md-4">
					<div class="form-group mb-3">
						<label for="laboratorioSelectRep" class="form-label" style="display: block; font-weight: 600; text-align: left;">Laboratorio</label>
						<select class="form-control" id="laboratorioSelectRep">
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
				</div>
			
				<div class="col-12 col-md-4">
					<div class="form-group mb-3">
						<label for="mes" class="form-label" style="display: block; font-weight: 600; text-align: left;">Seleccione un mes</label>
						<div class="input-group">
							<input type="month" min="2018-03" class="input-sm form-control" name="mes" id="mes" />
						</div>
					</div>
				</div>
				
				<div class="col-12 col-md-4">
					<div class="form-group mb-3">
						<label for="mes" class="form-label" style="display: block; font-weight: 600; text-align: left;">Seleccione una semana</label>
						<div class="input-group">
							<input type="week" min="2018-W18" class="input-sm form-control" name="semana" id="semana" />
						</div>
					</div>
				</div>
				
			</div>
			
			<div style="text-align: end;">
				<button type="button" class="btn btn-primary" id="excelHoja3">Generar Excel</button>
				<button type="button" class="btn btn-success" id="generarCsv3">Generar .csv</button>
			</div>
		</div>
	</form>
  </div>
</div>







</asp:Content>

<asp:Content ID="Content5" ContentPlaceHolderID="scripts" runat="Server">
     <script src="Content/js/jquery-3.6.0.min.js"></script>
     <script src="Content/js/reportes.js?lastmod=08-03-2024"></script>


</asp:Content>


