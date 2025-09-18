<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Nebula.aspx.cs" Inherits="NebulaNet.Nebula" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-sRIl4kxILFvY47J16cr9ZwB07vP4J8+LH7qKQnuqkuIAvNWLzeN8tE5YBujZqJLB" crossorigin="anonymous">
    <link href="Nebula.css" rel="stylesheet" />

    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>NebulaNet</title>


    <link rel="stylesheet" href="style.css" />

</head>
<body>
    <form id="form1" runat="server">
   

            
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

          
  

        <div id="carouselExampleFade" class="carousel slide carousel-fade">
  <div class="carousel-inner">
    <div class="carousel-item active imgc">
      <img src="img/orion-convertido-de-png.svg" class="d-block w-100" alt="...">
    </div>
    <div class="carousel-item imgc">
      <img src="img/constelacao-hercules-convertido-de-webp.svg" class="d-block w-100" alt="...">
    </div>
    <div class="carousel-item imgc">
      <img src="img/constelacao-pegasus-convertido-de-webp (1).svg" class="d-block w-100" alt="...">
    </div>
  </div>
  <button class="carousel-control-prev" type="button" data-bs-target="#carouselExampleFade" data-bs-slide="prev">
    <span class="carousel-control-prev-icon" aria-hidden="true"></span>
    <span class="visually-hidden">Previous</span>
  </button>
  <button class="carousel-control-next" type="button" data-bs-target="#carouselExampleFade" data-bs-slide="next">
    <span class="carousel-control-next-icon" aria-hidden="true"></span>
    <span class="visually-hidden">Next</span>
  </button>
</div>



        <h1>
            NebulaNET
        </h1>

      

    </form>




      <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/js/bootstrap.bundle.min.js" integrity="sha384-FKyoEForCGlyvwx9Hj09JcYn3nv7wiPVlz7YYwJrWVcXK/BmnVDxM+D2scQbITxI" crossorigin="anonymous"></script>

</body>
</html>
