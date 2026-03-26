using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.Entity
{
    public class CbrResponse
    {
        // В JSON есть объект Valute, содержащий валюты
        public Valute Valute { get; set; }
    }

    // Контейнер валют
    public class Valute
    {
        public Currency USD { get; set; }
    }

    // Описание валюты
    public class Currency
    {
        // Value — стоимость 1 доллара в рублях
        public decimal Value { get; set; }
    }
}
