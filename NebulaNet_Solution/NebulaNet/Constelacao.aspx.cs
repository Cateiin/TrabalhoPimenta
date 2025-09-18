using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NebulaNet
{
    public partial class Constelacao1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                AtualizarlvConstelacao(ConstelacaoDAO.ListarConstelacao());
        }

        private void AtualizarlvConstelacao(List<Constelacao> constelacoes)
        {
            lvConst.DataSource = constelacoes;
            lvConst.DataBind();
        }

        protected void btnCadastrar_Click(object sender, EventArgs e)
        {

            Constelacao constelacao = new Constelacao();
            string mensagem = "";
            string Nome = txtNomeConstelacao.Value;
            string Descricao = txtDescricao.Value;

            if (!string.IsNullOrEmpty(Nome) && !string.IsNullOrEmpty(Descricao))
            {

            constelacao.Descricao = Descricao;
            constelacao.Nome = Nome;
            mensagem = ConstelacaoDAO.Cadastrar(constelacao);
            lblMensagem.InnerText = mensagem;

            txtNomeConstelacao.Value = "";
            txtDescricao.Value = "";
            
            AtualizarlvConstelacao(ConstelacaoDAO.ListarConstelacao());
            }

            else
            {
                lblMensagem.InnerText = "Cadastre todos os campos";
            }
        }

        protected void lvConst_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                string mensagem = ConstelacaoDAO.Excluir(id);
                AtualizarlvConstelacao(ConstelacaoDAO.ListarConstelacao());
                lblMensagem.InnerText = mensagem;
            }
            else if (e.CommandName == "Editar")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                Constelacao constelacao = ConstelacaoDAO.BuscarID(id);

                if (constelacao != null)
                {
                    txtNomeConstelacao.Value = constelacao.Nome;
                    txtDescricao.Value = constelacao.Descricao;

                    hfIdConstelacao.Value = constelacao.IdConstelacao.ToString();
                    btnAlterar.Visible = true;
                    btnCadastrar.Visible = false;
                }
            }

            else if (e.CommandName == "MostrarDados")
            {
                //serve para procurar os valores corretos
                int id = Convert.ToInt32(e.CommandArgument);
                Constelacao constelacao = ConstelacaoDAO.BuscarID(id);

                if (constelacao != null)
                {

                    //bota os valores
                    txtNomeConstelacao.Value = constelacao.Nome;
                    txtDescricao.Value = constelacao.Descricao;

                    hfIdConstelacao.Value = constelacao.IdConstelacao.ToString();
                   
                }
            }
            
        }

        protected void lvConst_ItemDeleting(object sender, ListViewDeleteEventArgs e) { 
        
        }

        protected void btnAlterar_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(hfIdConstelacao.Value);
            Constelacao constelacao = ConstelacaoDAO.BuscarID(id);

            if (constelacao != null)
            {
                constelacao.Nome = txtNomeConstelacao.Value;
                constelacao.Descricao = txtDescricao.Value;

                string mensagem = ConstelacaoDAO.Editar(constelacao);
                lblMensagem.InnerText = mensagem;

                txtNomeConstelacao.Value = "";
                txtDescricao.Value = "";
                hfIdConstelacao.Value = "";

                btnAlterar.Visible = false;
                btnCadastrar.Visible = true;

                AtualizarlvConstelacao(ConstelacaoDAO.ListarConstelacao());
            }
        }
    }
}
