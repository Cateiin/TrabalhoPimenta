<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Constelacao.aspx.cs" Inherits="NebulaNet.Constelacao1" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Gerenciamento de Constelações</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet" />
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
                <h1>Gerenciamento de Constelações</h1>
               
                <div>

                    <p>
                        <label>Nome da Constelação:</label>
                        <input type="text" id="txtNomeConstelacao" runat="server" />
                    </p>

                    <p>
                        <label>Descrição:</label>
                        <input type="text" id="txtDescricao" runat="server" />
                    </p>

                    <!-- hidden field para guardar o id -->
                    <asp:HiddenField ID="hfIdConstelacao" runat="server" />

                    <p>
                        <label id="lblMensagem" runat="server"></label>
                    </p>

                    <p>
                        <asp:Button Text="Cadastrar" runat="server" ID="btnCadastrar" OnClick="btnCadastrar_Click" Visible="true"/> 
                        <asp:Button Text="Alterar" runat="server" ID="btnAlterar" OnClick="btnAlterar_Click" Visible="false"/> 
                        <input type="reset" value="Limpar" />
                    </p>

                </div>

                <h3>Constelações Cadastradas</h3>
                <table class="table">
                    <tr>
                        <th>Código</th>
                        <th>Nome</th>
                        <th>Descrição</th>
                        <th>Ações</th>
                    </tr>

                    <asp:ListView runat="server" ID="lvConst" OnItemCommand="lvConst_ItemCommand" OnItemDeleting="lvConst_ItemDeleting">
                        <ItemTemplate>
                            <tr>
                                <td><%# Eval("IdConstelacao") %></td>
                                <td><%# Eval("Nome") %></td>
                                <td><%# Eval("Descricao") %></td>
                                <td>
                                <asp:ImageButton ImageUrl="img/search.svg" runat="server" ID="ImageButton1"
                                CommandName="MostrarDados" CommandArgument='<%# Eval("IdConstelacao") %>' />
                                    <asp:ImageButton ImageUrl="img/edit.svg" runat="server" ID="imbEdit"
                                        CommandName="Editar" CommandArgument='<%# Eval("IdConstelacao") %>' />
                                    <asp:ImageButton ImageUrl="img/delete.svg" runat="server" ID="imbDelete"
                                        CommandName="Delete" CommandArgument='<%# Eval("IdConstelacao") %>'
                                        OnClientClick="return confirm('Tem certeza que deseja excluir esta constelação?');"/>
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
