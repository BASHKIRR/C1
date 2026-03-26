using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.Entity
{
    class ActionInSaleMainView
    {
        public int ActionID { get; set; }
        public string Name { get; set; }
        public string Company { get; set; }
        public string Currency { get; set; }
        public decimal PriceOne { get; set; }
        public decimal PriceTwo { get; set; }
        public decimal PriceThree { get; set;}
        public decimal PriceThreeUSD { get; set;}
        public decimal Forecast { get; set; }
        public decimal ForecastUSD { get; set; }
    }
}
