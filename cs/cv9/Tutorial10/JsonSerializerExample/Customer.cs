using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;
using System.Xml.Serialization;
using Tutorial10.Commons;

namespace Tutorial10.JsonSerializerExample
{
    public class Customer : ICustomer<Order>
    {
        public string Name { get; set; }
        public int Age { get; set; }
        [JsonPropertyName("ContactEmail"),XmlAttribute(AttributeName = "ContactEmail")]
        public string Email { get; set; }
        
        [JsonIgnore,XmlIgnore]
        public double? Weight { get; set; }
        [XmlAttribute]
        public bool IsAlive { get; set; }
        public Order[] Orders { get; set; }
    }
}
