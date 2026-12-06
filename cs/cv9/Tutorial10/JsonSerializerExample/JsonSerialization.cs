using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Tutorial10.Commons;

namespace Tutorial10.JsonSerializerExample
{
    internal class JsonSerialization
    {
        public static void Run()
        {
            Customer customer = new Customer()
            {
                Name = "Jan",
                Age = 30,
                Email = "jan@vsb.cz",
                Weight = 75.4,
                IsAlive = true,
                Orders = new Order[] {
                    new Order() {
                        Price = 400,
                        Name = "Dort"
                    },
                    new Order() {
                        Price = 20.5,
                        Name = "Koláč"
                    }
                }
            };

            JsonSerializerOptions jsonSerializerOptions = new JsonSerializerOptions()
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            
            String JsonSerialiezed = JsonSerializer.Serialize(customer,jsonSerializerOptions);

            Console.WriteLine(JsonSerialiezed);


            using (StreamWriter sw = new StreamWriter("/home/standa/RiderProjects/skola/cv9/output/outut.txt"))
            {
                sw.Write(JsonSerialiezed);
            }
          
            
            using (StreamReader sr = new StreamReader("/home/standa/RiderProjects/skola/cv9/output/outut.txt"))
            {
                String str = sr.ReadLine();

                Customer c2 = JsonSerializer.Deserialize<Customer>(str,jsonSerializerOptions);
                CustomerHelper.Print(c2);
            }
            

        }
    }

}
