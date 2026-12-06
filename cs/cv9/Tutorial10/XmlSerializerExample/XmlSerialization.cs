using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml.Serialization;
using Tutorial10.Commons;

namespace Tutorial10.XmlSerializerExample
{
    internal class XmlSerialization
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



            XmlSerializer xmlSerializer = new XmlSerializer(typeof(Customer));

            using (StreamWriter sw = new StreamWriter("/home/standa/RiderProjects/skola/cv9/output/outut.xml"))
            {
                xmlSerializer.Serialize(sw,customer);
                sw.Flush();
            }
          
            
            using (StreamReader sr = new StreamReader("/home/standa/RiderProjects/skola/cv9/output/outut.xml"))
            {
                Customer c2 = (Customer)xmlSerializer.Deserialize(sr);
                CustomerHelper.Print(c2);
            }

        }

    }
}
