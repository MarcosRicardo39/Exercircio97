using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using Exercircio97.Model;

namespace Exercircio97.Service
{
    public class ServiceProdutocs
    {

        
       
            

        public void CalcularProduto(List<Produto> Listaproduto)
        {
            foreach (Produto produto in Listaproduto) 
            { 
            
            produto.Preco = produto.Preco * 2;
            
            
            }

        }    

        public void MostrarResultadoProduto(List<Produto> Listaproduto)
        {          

            foreach (Produto produto in Listaproduto)
            {

                Console.WriteLine($"O dobro do produto é. {produto.Preco}");


            }

        }


    }
}
