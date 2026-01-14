using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CSF.Carrefour.FacLote.Configuration
{
    class Program
    {
        static void Main(string[] args)
        {
            var creatXml = new GeradorXML();
            creatXml.GerarConfigs();
        }
    }
}
