global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
using Exercircio97.Model;
using Exercircio97.Service;

namespace Exercircio97;

public class Program
{

    public static void Main()
    {
        List<Produto> Listaproduto = new List<Produto>()
        { new (1,"Guitarra",50.00m),
          new (2,"Violão",60.00m),
          new (3,"Baixo",70.00m),
          new (4,"Teclado",80.00m)

        };
        

        ServiceProdutocs serviceProduto = new ServiceProdutocs();
        
        serviceProduto.CalcularProduto(Listaproduto);

        serviceProduto.MostrarResultadoProduto(Listaproduto);



    }






}


