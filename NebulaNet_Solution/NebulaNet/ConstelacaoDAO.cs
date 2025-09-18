using System;
using System.Collections.Generic;
using System.Linq;

namespace NebulaNet
{
    internal class ConstelacaoDAO
    {
        internal static Constelacao BuscarID(int id)
        {
            using (NebulaDBEntities ctx = new NebulaDBEntities())
            {
                return ctx.Constelacaos.FirstOrDefault(c => c.IdConstelacao == id);
            }
        }

        internal static string Cadastrar(Constelacao constelacao)
        {
            string mensagem;
            try
            {
                using (NebulaDBEntities ctx = new NebulaDBEntities())
                {
                    ctx.Constelacaos.Add(constelacao);
                    ctx.SaveChanges();
                    mensagem = "Constelação " + constelacao.Nome + " cadastrada com sucesso!";
                }
            }
            catch (Exception erro)
            {
                mensagem = erro.Message;
            }
            return mensagem;
        }

        internal static string Editar(Constelacao constelacao)
        {
            string mensagem;
            try
            {
                using (NebulaDBEntities ctx = new NebulaDBEntities())
                {
                    Constelacao cBD = ctx.Constelacaos.FirstOrDefault(c => c.IdConstelacao == constelacao.IdConstelacao);
                    if (cBD != null)
                    {
                        cBD.Nome = constelacao.Nome;
                        cBD.Descricao = constelacao.Descricao;

                        ctx.SaveChanges();
                        mensagem = "Constelação " + cBD.Nome + " foi alterada com sucesso!";
                    }
                    else
                    {
                        mensagem = "Constelação não encontrada!";
                    }
                }
            }
            catch (Exception erro)
            {
                mensagem = erro.Message;
            }
            return mensagem;
        }

        internal static string Excluir(int id)
        {
            string mensagem;
            try
            {
                using (NebulaDBEntities ctx = new NebulaDBEntities())
                {
                    Constelacao constelacao = ctx.Constelacaos.FirstOrDefault(c => c.IdConstelacao == id);
                    if (constelacao != null)
                    {
                        ctx.Constelacaos.Remove(constelacao);
                        ctx.SaveChanges();
                        mensagem = "Constelação " + constelacao.Nome + " excluída com sucesso!";
                    }
                    else
                    {
                        mensagem = "Constelação não encontrada!";
                    }
                }
            }
            catch (Exception erro)
            {
                mensagem = erro.Message;
            }
            return mensagem;
        }

        internal static List<Constelacao> ListarConstelacao()
        {
            using (NebulaDBEntities ctx = new NebulaDBEntities())
            {
                return ctx.Constelacaos.OrderBy(c => c.Nome).ToList();
            }
        }
    }
}
