using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Data.SqlClient;


namespace WindowsFormsApp1
{
    public partial class ImportDialog : Form
    {
        public ImportDialog()
        {
            InitializeComponent();
        }

        public async void getData()
        {
            //Подготовка к скачиванию акций - инициализация сетевых объектов
            HttpClient client = new HttpClient();

            client.DefaultRequestHeaders.Add("User-Agent", "manual2");

            HttpResponseMessage response = await client.GetAsync(@"https://quote.rbc.ru/v5/ajax/catalog/get-tickers?type=share&sort=blue_chips&limit=200&offset=0");
            response.EnsureSuccessStatusCode();
			
			//Получение списка акций в формате JSON с веб-сайта 
            string data = await response.Content.ReadAsStringAsync();

			//Преобразование данных из формата JSON в массив объектов языка C#
            var parsedData = JsonSerializer.Deserialize<List<Action>>(data);

            // Обновить (перезагрузить) данные в таблице DataSet
            this.actionsTableAdapter.Fill(this.myDataSet.Actions);

            //Отображение полученного списка акций в виде таблицы на форме
            //(элемент управления DataGridView)
            foreach (var item in parsedData)
            {
                //вывод каждой акции в виде строки DataGridView
                this.dataGridView1.Rows.Add(item.company.title, item.title, item.price,item.currency);

                // Сохранение акции в базе данных
                AddActionInSale(item.company.title, item.title, item.currency, item.price);
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            this.getData();
        }

        // Импорт данных в таблицу ActionsInSale
        private void AddActionInSale(string name, string company, string currency, decimal? price)
        {
            int? action_id = AddAction(name, company, currency);

            this.actionsInSaleTableAdapter.Insert(action_id, price, DateTime.Now.Date);
        }


        // Импорт данных в таблицу Actions
        private int? AddAction(string name, string company, string currency)
        {
            // Запрос на проверку существования такой акции в базе данных
            var existing_action = from action in this.myDataSet.Actions.AsEnumerable()
                                  where action.Name == name &&
                                        action.Company == company && 
                                        action.Currency == currency
                                select action;
            int? action_id;

            if (existing_action.Count() > 0) 
            {
                // Если акция существует
                action_id = existing_action.First().ID;
            }
            else
            {
                // Если акция отсутствует

                // Добавить новую акцию
                this.actionsTableAdapter.InsertQuery(name, company, currency);

                // Получить id новой акции
                action_id = this.actionsTableAdapter.GetLastInsertId();

                // Обновить (перезагрузить) данные в таблице DataSet
                this.actionsTableAdapter.Fill(this.myDataSet.Actions);
            }

            return action_id;
        }

    }

	//Классы для представления на языке C# данных, скачанных с веб-сайта
    public class Company
    {
        public string title { get; set; } // Название компании
    }
    public class Action
    {
        public Company company { get; set; }
        public string title { get; set; } // название акции
        public decimal? price { get; set; } 
        public string currency { get; set; }        
    }
}
