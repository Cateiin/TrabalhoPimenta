<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Estrela.aspx.cs" Inherits="NebulaNet.Estrela1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Gerenciamento de Estrelas</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-sRIl4kxILFvY47J16cr9ZwB07vP4J8+LH7qKQnuqkuIAvNWLzeN8tE5YBujZqJLB" crossorigin="anonymous">
    <link href="Nebula.css" rel="stylesheet" />

</head>
<body>
    <form id="form1" runat="server">
        <div>

              <nav class="navbar navbar-expand-lg nav">
  <div class="container-fluid">
    <a class="navbar-brand nav-a " href="Nebula.aspx">Nebula</a>
    <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarNav" aria-controls="navbarNav" aria-expanded="false" aria-label="Toggle navigation">
      <span class="navbar-toggler-icon"></span>
    </button>
    <div class="collapse navbar-collapse" id="navbarNav">
      <ul class="navbar-nav">
        <li class="nav-item">
          <a class="nav-link nav-a" href="Constelacao.aspx">Constelação</a>
        </li>
        <li class="nav-item">
          <a class="nav-link nav-a" href="Estrela.aspx">Estrelas</a>
        </li>

      </ul>
    </div>
  </div>
</nav>


            <main>
                <h1>Gerenciamento de Estrelas</h1>
               
                <div>
                    <p>
                        <label>Nome da Estrela: <span class="required">*</span></label>
                        <input type="text" id="txtNomeEstrela" runat="server" />
                    </p>

                    <p>
                        <label>Magnitude (Decimal): <span class="required">*</span></label>
                        <input type="text" id="txtMagnitude" runat="server" />
                    </p>

                    <p>
                        <label>Distância anos-luz (Decimal): <span class="required">*</span></label>
                        <input type="text" id="txtDistancia" runat="server" />
                    </p>

                    <p>
                        <label>Constelação: <span class="required">*</span></label>
                        <asp:DropDownList ID="ddlConstelacao" runat="server" CssClass="form-select">
                        </asp:DropDownList>
                    </p>

                    <%--serve para pegar  o id--%>
                    <asp:HiddenField ID="hfIdEstrela" runat="server" />

                    <p>
                        <label id="lblMensagem" runat="server"></label>
                    </p>

                    <p>
                        <asp:Button Text="Cadastrar" runat="server" ID="CadastrarEstrela" OnClick="Estrela_Click" Visible="true"/> 
                        <input type="reset" value="Limpar" />
                    </p>

                    <p>
                        <asp:Button Text="Alterar" runat="server" id="AlterarEstrela" OnClick="AlterarEstrela_Click" Visible="false"/>
                    </p>

                </div>

                <h3>Estrelas Cadastradas</h3>

                <table class="table">
                    <tr>
                        <th>Código</th>
                        <th>Nome</th>
                        <th>Magnitude</th>
                        <th>Distância (anos-luz)</th>
                        <th>Constelação</th>
                        <th>Ações</th>
                    </tr>

                    <asp:ListView runat="server" ID="lvEstrelas" OnItemCommand="lvEstrelas_ItemCommand" OnItemDeleting="lvEstrelas_ItemDeleting">
                        <ItemTemplate>
                            <tr>
                                <td><%# Eval("IdEstrela") %></td>
                                <td><%# Eval("Nome") %></td>
                                <td><%# Eval("Magnitude") %></td>
                                <td><%# Eval("DistanciaAnosLuz") %></td>
                                <td><%# Eval("Constelacao.Nome") %></td>

                                <td>
                                    <asp:ImageButton ImageUrl="img/search.svg" runat="server" ID="ImageButton1"
                                     CommandName="MostrarDados" CommandArgument='<%# Eval("IdEstrela") %>' />

                                    <asp:ImageButton ImageUrl="img/edit.svg" runat="server" ID="imbEdit"
                                        CommandName="Editar" CommandArgument='<%# Eval("IdEstrela") %>' />
                                    <asp:ImageButton ImageUrl="img/delete.svg" 
                                        runat="server" ID="imbDelete"
                                        CommandName="Delete"
                                        CommandArgument='<%# Eval("IdEstrela") %>'
                                        OnClientClick="return confirm('Tem certeza que deseja excluir esta estrela?');"/>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:ListView>
                </table>
            </main>
        </div>
    </form>
</body>
</html>
