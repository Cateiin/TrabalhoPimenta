using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;

namespace NebulaNet
{
    internal class EstrelaDAO
    {
        internal static Estrela BuscarID(int id)
        {
            using (NebulaDBEntities ctx = new NebulaDBEntities())
            {
                return ctx.Estrelas.FirstOrDefault(d => d.IdEstrela == id);
            }
        }

        internal static string Editar(Estrela estrela)
        {
            string mensagem = "";
            try
            { using (NebulaDBEntities ctx = new NebulaDBEntities())
                {
                    Estrela estrelaBD = ctx.Estrelas.FirstOrDefault(d => d.IdEstrela == estrela.IdEstrela);
                    if (estrelaBD != null)
                    {
                        estrelaBD.Nome = estrela.Nome;
                        estrelaBD.Magnitude = estrela.Magnitude;
                        estrelaBD.DistanciaAnosLuz = estrela.DistanciaAnosLuz;
                        estrelaBD.IdConstelacao = estrela.IdConstelacao;

                        ctx.SaveChanges();
                        mensagem = "A estrela " + estrelaBD.Nome + " foi alterada com sucesso!";
                    }
                    else
                    {
                        mensagem = "Não foi possível alterar, estrela não encontrada.";
                    }
                }


                    
            }
            catch (Exception erro)
            {

                mensagem = erro.Message;
            }
            return mensagem;
        }

        internal static string EstrelaClick(Estrela estrela)
        {
            string mensagem = "";

            try
            {
                NebulaDBEntities ctx = new NebulaDBEntities();
                ctx.Estrelas.Add(estrela);
                ctx.SaveChanges();
                mensagem = "Estrela " + estrela.Nome +
                        " cadastrada com sucesso!";

            }
            catch (Exception erro)
            {
                mensagem = erro.Message;

            }

            return mensagem;
        }

        internal static string Excluir(int id)
        {
            string mensagem = "";

            try
            {

                NebulaDBEntities ctx = new NebulaDBEntities();
                Estrela estrela = ctx.Estrelas.FirstOrDefault(c => c.IdEstrela == id);

                if (estrela != null)
                {
                    ctx.Estrelas.Remove(estrela);
                    ctx.SaveChanges();
                    mensagem = "A estrela " +  estrela.Nome + "foi excluída com sucesso";
                }
                else
                {
                    mensagem = "A estrela não existe no sistema!";
                }

            }
            catch (Exception erro)
            {

                mensagem = erro.Message;
            }
            return mensagem;
        }

        internal static List<Estrela> ListarEstrela()
        {
            List<Estrela> list = null;

            try
            {
                NebulaDBEntities ctx = new NebulaDBEntities();
                list = ctx.Estrelas.OrderBy(c => c.Constelacao.Nome).ToList();
            }
            catch (Exception erro)
            {

                
            }
            return list;
        }
    }
}