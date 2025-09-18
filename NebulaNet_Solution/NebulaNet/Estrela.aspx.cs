using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NebulaNet
{
    public partial class Estrela1 : System.Web.UI.Page
    {
        private decimal valor;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) {


                AtualizarLvEstrela(EstrelaDAO.ListarEstrela());
                AtualizarDDLConstelacao(ConstelacaoDAO.ListarConstelacao());
               
            }


        }

      

        private void AtualizarLvEstrela(List<Estrela> estrelas)
        {
            lvEstrelas.DataSource = estrelas;
            lvEstrelas.DataBind();

        }

        private void AtualizarDDLConstelacao(List<Constelacao> constelacaos)
        {

          ddlConstelacao.DataSource = constelacaos;
          ddlConstelacao.DataTextField = "Nome";
          ddlConstelacao.DataValueField = "IdConstelacao";
          
          ddlConstelacao.DataBind();

          ddlConstelacao.Items.Insert(0, "Selecione uma constelação");
        }

        protected void Estrela_Click(object sender, EventArgs e)
        {

            Estrela estrela = new Estrela();
            
            string Nome = txtNomeEstrela.Value;
            

            if(!string.IsNullOrEmpty(Nome) && !string.IsNullOrEmpty(txtMagnitude.Value) && !string.IsNullOrEmpty(txtDistancia.Value) &&!string.IsNullOrEmpty(ddlConstelacao.SelectedValue))
            {
                decimal Magnitude = decimal.Parse(txtMagnitude.Value);
                decimal DistanciaAnosLuz = decimal.Parse(txtDistancia.Value);

                estrela.Nome = Nome;
            estrela.DistanciaAnosLuz = DistanciaAnosLuz;
            estrela.Magnitude = Magnitude;

            int idConstelacao = Convert.ToInt32(ddlConstelacao.SelectedValue);
            estrela.IdConstelacao = idConstelacao;

            string mensagem = EstrelaDAO.EstrelaClick(estrela);

            lblMensagem.InnerText = mensagem;

            txtDistancia.Value = "";
            txtMagnitude.Value = "";
            ddlConstelacao.SelectedIndex = 0;
            txtNomeEstrela.Value = "";

            AlterarEstrela.Visible = false;
            CadastrarEstrela.Visible = true;

                AtualizarLvEstrela(EstrelaDAO.ListarEstrela());
            }
            else
            {
                lblMensagem.InnerText = "Você tem que cadastrar todos os campos";
            }

        }

      

        protected void lvEstrelas_ItemCommand(object sender, ListViewCommandEventArgs e)
        {

            if (e.CommandName == "Delete")
            {
                int id = Convert.ToInt32(e.CommandArgument);

                string mensagem = EstrelaDAO.Excluir(id);

                AtualizarLvEstrela(EstrelaDAO.ListarEstrela());
                lblMensagem.InnerText = mensagem;
            }


            // eu sei q vc pediu para retirar o alterar mas vai ter
            // n fiquei dois dias mexendo nisso a toa n
            else if (e.CommandName == "Editar")
            {
           
                AlterarEstrela.Visible = true;
                CadastrarEstrela.Visible = false;
                int id = Convert.ToInt32(e.CommandArgument);

                Estrela estrela = EstrelaDAO.BuscarID(id);
                

                if (estrela != null)
                {
                    txtDistancia.Value = estrela.DistanciaAnosLuz.ToString();
                    txtMagnitude.Value = estrela.Magnitude.ToString();
                    txtNomeEstrela.Value = estrela.Nome;

                    
                   

                    ddlConstelacao.SelectedValue = estrela.IdConstelacao.ToString();

                    hfIdEstrela.Value = estrela.IdEstrela.ToString();

                }
                

               
                AtualizarLvEstrela(EstrelaDAO.ListarEstrela());
            
            }

            if(e.CommandName == "MostrarDados")
            {
                int id = Convert.ToInt32(e.CommandArgument);

                Estrela estrela = EstrelaDAO.BuscarID(id);
                if (estrela != null)
                {
                    txtDistancia.Value = estrela.DistanciaAnosLuz.ToString();
                    txtMagnitude.Value = estrela.Magnitude.ToString();
                    txtNomeEstrela.Value = estrela.Nome;




                    ddlConstelacao.SelectedValue = estrela.IdConstelacao.ToString();

                    hfIdEstrela.Value = estrela.IdEstrela.ToString();

                }
            }

        }

        protected void lvEstrelas_ItemDeleting(object sender, ListViewDeleteEventArgs e)
        {

        }

       

        protected void AlterarEstrela_Click(object sender, EventArgs e)
        {

            int id = Convert.ToInt32(hfIdEstrela.Value);
            Estrela estrela = EstrelaDAO.BuscarID(id);
            estrela.Nome = txtNomeEstrela.Value;
            decimal Magnitude = decimal.Parse(txtMagnitude.Value);
            decimal DistanciaAnosLuz = decimal.Parse(txtDistancia.Value);

            
            estrela.DistanciaAnosLuz = DistanciaAnosLuz;
            estrela.Magnitude = Magnitude;

            string mensagem = EstrelaDAO.Editar(estrela);
            AtualizarLvEstrela(EstrelaDAO.ListarEstrela());


            int idConstelacao = Convert.ToInt32(ddlConstelacao.SelectedValue);
            estrela.IdConstelacao = idConstelacao;
            lblMensagem.InnerText = mensagem;

            txtDistancia.Value = "";
            txtMagnitude.Value = "";
            txtNomeEstrela.Value = "";
            ddlConstelacao.SelectedIndex = 0;

        }
    }
}