using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asesorias___Sin_DateTime
{
    class classDateTime
    {
        string Dia, Mes, Ano;
        public classDateTime(string Dia, string Mes, string Ano)
        {
            this.Dia = Dia;
            this.Mes = Mes;
            this.Ano = Ano;
        }

        public string calcularFecha()
        {
            string nombreFecha = "";
            switch (Mes)
            {
                case "1":
                    nombreFecha = "enero";
                    break;
                case "2":
                    nombreFecha = "febrero";
                    break;
                case "3":
                    nombreFecha = "marzo";
                    break;
                case "4":
                    nombreFecha = "abril";
                    break;
                case "5":
                    nombreFecha = "mayo";
                    break;
                case "6":
                    nombreFecha = "junio";
                    break;
                case "7":
                    nombreFecha = "julio";
                    break;
                case "8":
                    nombreFecha = "agosto";
                    break;
                case "9":
                    nombreFecha = "septiembre";
                    break;
                case "10":
                    nombreFecha = "octubre";
                    break;
                case "11":
                    nombreFecha = "noviembre";
                    break;
                case "12":
                    nombreFecha = "diciembre";
                    break;
                default:
                    break;
            }
            return string.Format("{0} de {1} de {2}", Dia, nombreFecha, Ano);
        }
    }
}
