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
                var User = new User
                {
                    Name = "Teste",
                    Slug = "Luiz Guilherme",
                    Email = "luizguilhermecurcino@gmail.com",
                    Password = "1234",

                };

                var Produto = new Produto
                {

                };

              
            }

        }



    }

   
}
