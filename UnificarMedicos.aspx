<%@ Page Title="" Language="C#" MasterPageFile="~/MasterAvanter.master" AutoEventWireup="true" CodeBehind="UnificarMedicos.aspx.cs" Inherits="UnificarMedicos" %>
<%@ MasterType VirtualPath="~/MasterAvanter.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style>
        .modal-lg {
            max-width: 100%;
            margin: 0;
        }

        .modal-content {
            height: 100vh;
        }
        
        .divider {
            border-left: 2px solid #ddd;
            height: 100%;
        }

        .selected {
            background-color: #d4edda;
        }

        .deselected {
            background-color: #f8d7da;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <br />

    <div class="mb-5" style="padding:15px;border:1px solid lightgray;background:#edfafa;">
        <div class="container text-left">
            <div class="row align-items-start">
                <div class="col-4">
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
                        <option value="5130">CASSARA</option>
                    </select>
                </div>
                <div class="col-4">
                    <label for="codMed" class="form-label">CodMed</label>
                    <input type="text" class="form-control" id="codMed">
                </div>
            </div>
            <div class="row align-items-start mt-2">
                <div class="col">
                    <label for="nombreMed" class="form-label">Nombre</label>
                    <input type="text" class="form-control" id="nombreMed">
                </div>
                <div class="col">
                    <label for="apellidoMed" class="form-label">Apellido</label>
                    <input type="text" class="form-control" id="apellidoMed">
                </div>
                <div class="col">
                    <label for="idMed" class="form-label">IdMedico</label>
                    <input type="text" class="form-control" id="idMed">
                </div>
            </div>
        </div>
        <div class="container-fluid mt-3">
            <button id="btnBuscarMedico" class="btn btn-primary" type="button">BUSCAR</button>
        </div>
    </div>

    <div class="container" style="justify-content: right;display: flex;">
        <button type="button" class="btn btn-primary" data-bs-toggle="modal" id="btnUnificarModal" data-bs-target="#medicosModal">
            Unificar Medicos Seleccionados
        </button>

        <div class="modal fade" id="medicosModal" tabindex="-1" aria-labelledby="medicosModalLabel" aria-hidden="true">
            <div class="modal-dialog modal-lg">
                <div class="modal-content" style="overflow: auto;">
                    <div class="modal-header">
                        <h5 class="modal-title" id="medicosModalLabel">Seleccionar Médico Final</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body d-flex">
                        <div class="col-6 p-4" id="medico1">
                            <div class="form-check mb-3">
                                <input class="form-check-input" type="radio" name="medicoSelect" id="medico1Radio" onclick="selectMedico(1)">
                                <label class="form-check-label" for="medico1Radio">Seleccionar Médico 1 (Permanecerá)</label>
                            </div>
                            <div class="input-group input-group-sm mb-3">
                                <span class="input-group-text">Código interno</span>
                                <input type="text" class="form-control" id="codigoInterno1">
                            </div>
                            <div class="row mb-3">
                                <div class="col input-group input-group-sm">
                                    <span class="input-group-text">DNI</span>
                                    <input type="text" class="form-control" id="dni1">
                                </div>
                                <div class="col input-group input-group-sm">
                                    <span class="input-group-text">Últ. Receta</span>
                                    <input disabled type="text" class="form-control" id="fechaUltimaReceta1">
                                </div>
                            </div>
                            <div class="input-group input-group-sm mb-3">
                                <span class="input-group-text">Nombre y Apellido</span>
                                <input id="nombre1" type="text" class="form-control">
                                <input id="apellido1" type="text" class="form-control">
                            </div>
                            <div class="row mb-3">
                                <div class="col input-group input-group-sm">
                                    <span class="input-group-text">Email</span>
                                    <input type="text" class="form-control" id="email1">
                                </div>
                                <div class="col input-group input-group-sm" style="max-width: 150px;">
                                    <span class="input-group-text">Recetas</span>
                                    <input disabled type="text" class="form-control" id="cantRecetas1">
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col input-group input-group-sm">
                                    <span class="input-group-text">MN</span>
                                    <input type="text" class="form-control" id="matNac1">
                                </div>
                                <div class="col input-group input-group-sm">
                                    <span class="input-group-text">MP</span>
                                    <input type="text" class="form-control" id="matProv1">
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col input-group input-group-sm">
                                    <span class="input-group-text">Provincia</span>
                                    <select class="form-control" id="provincia1"></select>
                                </div>
                                <div class="col input-group input-group-sm">
                                    <span class="input-group-text">Localidad</span>
                                    <input type="text" class="form-control" id="localidad1">
                                </div>
                            </div>
                            <div class="input-group input-group-sm mb-3">
                                <span class="input-group-text">Celular</span>
                                <input type="text" class="form-control" id="celular1">
                            </div>
                            <div class="input-group input-group-sm mb-3">
                                <span class="input-group-text">Especialidad</span>
                                <select class="form-control" id="especialidad1"></select>
                            </div>
                        </div>

                        <div class="divider"></div>

                        <div class="col-6 p-4" id="medico2">
                            <div class="form-check mb-3">
                                <input class="form-check-input" type="radio" name="medicoSelect" id="medico2Radio" onclick="selectMedico(2)">
                                <label class="form-check-label" for="medico2Radio">Seleccionar Médico 2 (Permanecerá)</label>
                            </div>
                            <div class="input-group input-group-sm mb-3">
                                <span class="input-group-text">Código interno</span>
                                <input type="text" class="form-control" id="codigoInterno2">
                            </div>
                            <div class="row mb-3">
                                <div class="col input-group input-group-sm">
                                    <span class="input-group-text">DNI</span>
                                    <input type="text" class="form-control" id="dni2">
                                </div>
                                <div class="col input-group input-group-sm">
                                    <span class="input-group-text">Últ. Receta</span>
                                    <input disabled type="text" class="form-control" id="fechaUltimaReceta2">
                                </div>
                            </div>
                            <div class="input-group input-group-sm mb-3">
                                <span class="input-group-text">Nombre y Apellido</span>
                                <input id="nombre2" type="text" class="form-control">
                                <input id="apellido2" type="text" class="form-control">
                            </div>
                            <div class="row mb-3">
                                <div class="col input-group input-group-sm">
                                    <span class="input-group-text">Email</span>
                                    <input type="text" class="form-control" id="email2">
                                </div>
                                <div class="col input-group input-group-sm" style="max-width: 150px;">
                                    <span class="input-group-text">Recetas</span>
                                    <input disabled type="text" class="form-control" id="cantRecetas2">
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col input-group input-group-sm">
                                    <span class="input-group-text">MN</span>
                                    <input type="text" class="form-control" id="matNac2">
                                </div>
                                <div class="col input-group input-group-sm">
                                    <span class="input-group-text">MP</span>
                                    <input type="text" class="form-control" id="matProv2">
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col input-group input-group-sm">
                                    <span class="input-group-text">Provincia</span>
                                    <select class="form-control" id="provincia2"></select>
                                </div>
                                <div class="col input-group input-group-sm">
                                    <span class="input-group-text">Localidad</span>
                                    <input type="text" class="form-control" id="localidad2">
                                </div>
                            </div>
                            <div class="input-group input-group-sm mb-3">
                                <span class="input-group-text">Celular</span>
                                <input type="text" class="form-control" id="celular2">
                            </div>
                            <div class="input-group input-group-sm mb-3">
                                <span class="input-group-text">Especialidad</span>
                                <select class="form-control" id="especialidad2"></select>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary