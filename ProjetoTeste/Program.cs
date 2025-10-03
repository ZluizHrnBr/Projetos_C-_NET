using Microsoft.EntityFrameworkCore;
using ProjetoTeste.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjetoTeste
{
    public class Program
    {   
        static void Main(string[] args)
        {
            using (var context = new DataContext())
            {
                //var User = new User
                //{
                //    Name = "Teste",
                //    Slug = "Luiz Guilherme",
                //    Email = "luizguilhermecurcino@gmail.com",
                //    Password = "1234",
                //    Bio = "Aluno do Balta"
                //};

                //var Produto = new Produto
                //{
                //    User = User,
                //    NomeProduto = "Batata",
                //    TipoProduto = "Legumes",
                //    CreateDate = DateTime.Now,
                //    UpdateDate = DateTime.Now
                //};

                var Produtos = context.Produtos
                    .AsNoTracking()
                    .Include(x => x.User)
                    .OrderByDescending(x => x.UpdateDate)
                    .ToList();

                foreach(var produto in Produtos)
                {
                    Console.WriteLine(produto.NomeProduto + " " + produto.User?.Name + " " + produto.TipoProduto);
                }
                
            }

        }



    }

   
}
