<%@ Page Title="" Language="C#" MasterPageFile="~/MasterAvanter.master" AutoEventWireup="true" CodeFile="index.aspx.cs" Inherits="index" %>
<%@ MasterType VirtualPath="~/MasterAvanter.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script src="Scripts/listaPrecios.js" type="text/javascript"></script>
<script type="text/javascript">

    /*$(document).ready(function () {
	$('.navbar-nav.d-flex.flex-row').addClass('d-none') 
        iniciar();
    });*/
      </script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="card">

            <hr />
            <div class="row">
                <div class="col-12">
                    <h3>Informe</h3>
                    <div class="table-responsive">

                    </div>
                </div>
                <br />
            </div>     
            
            </div>
        <div class="card-footer">
             
            
            </div>
    </div>
      <hr />

</asp:Content>

