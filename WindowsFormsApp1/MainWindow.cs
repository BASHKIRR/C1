using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using WindowsFormsApp1.Entity;
using System.Net.Http;
using System.Text.Json;

namespace WindowsFormsApp1
{
    public partial class MainWindow : Form
    {
        IEnumerable<ActionInSaleMainView> _actionsInSale;
        public MainWindow()
        {
            InitializeComponent();
            UpdateActionInSaleMainView();
            UpdateAmount();
            UpdateActionsOwnedView();
        }

        private void импортИзСетиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ImportDialog importDialog = new ImportDialog();
            importDialog.ShowDialog();
        }

        private async Task<decimal> GetUsdRateAsync()
        {
            // HttpClient используется для выполнения HTTP-запросов
            using (HttpClient client = new HttpClient())
            {
                // Загружаем JSON с сайта ЦБ РФ
                string json = await client.GetStringAsync(
                    "https://www.cbr-xml-daily.ru/daily_json.js");

                // Преобразуем JSON-строку в объект CbrResponse
                var data = JsonSerializer.Deserialize<CbrResponse>(json);

                // Возвращаем курс доллара (рублей за 1 USD)
                return data.Valute.USD.Value;
            }
        }


        private async void UpdateActionInSaleMainView()
        {
            // Использование курса доллара при расчёте
            decimal usdRate = await GetUsdRateAsync();

            // Заполнение таблиц Actions и ActionsInSale из бд
            this.actionsTableAdapter.Fill(this.myDataSet.Actions);
            this.actionsInSaleTableAdapter.Fill(this.myDataSet.ActionsInSale);

            // Получение акций из таблицы Actions в виде словаря
            // формирование ассоциативного массива объектов Action,
            // где ключом массива является ID из таблицы Actions
            var actions = (from a in this.myDataSet.Actions.AsEnumerable()
                           select a).ToDictionary(x => x.ID);

            // Объединение данных из таблиц Actions и ActionsInSale
            _actionsInSale = from action_in_sale in this.myDataSet.ActionsInSale.AsEnumerable() 
                             // AsEnumerable() - Возвращает входное значение, типизированное как IEnumerable<T>
                             group action_in_sale by action_in_sale.ActionID into g // g-ассоциативный массив
                                let prices = from gg in g //Результат группировки помещаем в массив prices
                                             orderby gg.Date ascending // по возврастанию
                                             select gg.Price
                                let action_id = g.Key
                                let price_one = prices.First() // Цена позавчера
                                let price_two = prices.Skip(1).First() // Цена вчера
                                let price_three = prices.Skip(2).First() // Цена сегодня

                                //let forecast = 3 * price_three - 3 * price_two + price_one // Прогноз

                                // ЛИНЕЙНАЯ ЭКСТАПОЛЯЦИЯ
                                // у = а0+а1t, t=1 позавчера... t=4 завтра(прогноз)
                                
                                // Мы предполагаем, что цена меняется линейно, то есть по прямой:
                                // Наша задача — спрогнозировать цену на следующий день

                                // 1) считаем изменение цены за два дня
                                // 2) определяем наклон прямой
                                // 3) прогнозируем цену на следующий день
                                let a1 = (price_three - price_one) / 3-1 // наклон прямой
                                let a0 = price_three - a1* 3 // подставляем любое известное значение
                                let forecast = a0 + a1*4 // прогноз на след день

                                // Прогноз стоимости акции рассчитывается методом линейной экстраполяции.
                                // Используются значения цены за три предыдущих дня, на основе которых определяется
                                // скорость изменения цены и прогнозируется значение на следующий день.
                                // Коэффициент a0 учитывается неявно, так как прогноз рассчитывается
                                // относительно последней известной точки.


                             select new ActionInSaleMainView
                                {
                                    ActionID = action_id,
                                    Name = actions[action_id].Name,
                                    Company = actions[action_id].Company,
                                    Currency = actions[action_id].Currency,
                                    PriceOne = price_one, // Цена позавчера
                                    PriceTwo = price_two, // Цена вчера
                                    PriceThree = price_three, // Цена сегодня
                                    Forecast = forecast, // Прогноз

                                    PriceThreeUSD = price_three / usdRate,
                                    ForecastUSD = forecast / usdRate
                                };

            // Вывод результата LINQ-запроса в GridView на форме
            this.actionInSaleMainViewBindingSource.DataSource = _actionsInSale;
        }

        private void UpdateAmount()
        {
            lb_Amount.Text = this.walletTableAdapter.GetAmount().ToString();
        }

        private void UpdateActionsOwnedView()
        {
            this.actionsOwnedViewTableAdapter.Fill(this.myDataSet.ActionsOwnedView);
        }

        private void MainWindow_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "myDataSet.ActionsOwnedView". При необходимости она может быть перемещена или удалена.
            this.actionsOwnedViewTableAdapter.Fill(this.myDataSet.ActionsOwnedView);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Определить какая акция выбрана в верхней таблице
            var selected_action = (ActionInSaleMainView)this.actionInSaleMainViewBindingSource.Current;
            
            // Сколько акций у нас есть
            var existing_action = from action_owned in this.myDataSet.ActionsOwnedView.AsEnumerable()
                                  where action_owned.ActionID == selected_action.ActionID
                                  select action_owned;

            if (existing_action.Count() > 0 ) 
            {   // Акция уже есть в собственности
                this.actionsOwnedTableAdapter.IncreaseQuantity(Convert.ToInt32(tb_Quantity.Text), selected_action.ActionID);
                // Увеличиваем кол=во. Update запрос
            }
            else {
                // Акции еще нет в собственности
                this.actionsOwnedTableAdapter.FirstBuy(selected_action.ActionID, Convert.ToInt32(tb_Quantity.Text), selected_action.PriceOne); 
                //Добавляем строку. Insert запрос
            }

            this.walletTableAdapter.DecreaseAmount(Convert.ToInt32(tb_Quantity.Text) * selected_action.PriceOne);
            // Update запрос
                
            UpdateActionsOwnedView();
            UpdateAmount();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var selected_action_id = Convert.ToInt32(((DataRowView)this.actionsOwnedViewBindingSource.Current)["ActionID"]);

            var action_in_sale = from a in _actionsInSale
                                 where a.ActionID == selected_action_id
                                 select a;

            var selected_action_price = action_in_sale.First().PriceThree;

            var owned_quantity = Convert.ToInt32(((DataRowView)this.actionsOwnedViewBindingSource.Current)["Quantity"]);
            var sell_quantity = Convert.ToInt32(tb_Quantity.Text);

            if (owned_quantity > sell_quantity)
            {   // Если кол-во в собственности больше кол-во продаваемого
                this.actionsOwnedTableAdapter.DecreaseQuantity(Convert.ToInt32(tb_Quantity.Text), selected_action_id);
                // DecreaseQuantity - уменьшает значение
            }
            else if (owned_quantity == sell_quantity)
            {
                // Если кол-во в собственности равно продаваемому кол-во
                this.actionsOwnedTableAdapter.LastSell(selected_action_id);
                // Удаляем строку. Delete запрос
            }
            else
            {
                MessageBox.Show("Кол-во продаваемых акций больше кол-во имеющихся");
                return;
            }
                

            this.walletTableAdapter.IncreaseAmount(Convert.ToInt32(tb_Quantity.Text) * selected_action_price);

            UpdateActionsOwnedView();
            UpdateAmount();
        }

        private void btn_auto_buy_Click(object sender, EventArgs e)
        {
            var actions_to_buy = (from action_in_sale in _actionsInSale
                    orderby action_in_sale.Forecast descending // по убыванию столбца прогноза
                    select action_in_sale).Take(10);

            int q = 10;
            string action_to_buy_list = "Купить следующие акции? \n";
            decimal sum = 0;
            foreach (var action_to_buy in actions_to_buy)
            {
                action_to_buy_list += $"{action_to_buy.Name} - {action_to_buy.PriceThree} - {q} шт.\n";
                sum += action_to_buy.PriceThree * q;
                q--;
            }

            if (sum > Convert.ToDecimal(lb_Amount.Text)) 
            {
                MessageBox.Show("Недостаточно средств для покупки");
                return;
            }

            if (MessageBox.Show(action_to_buy_list, "Автоматическая покупка", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            q = 10;
            foreach(var action_to_buy in actions_to_buy)
            {
                // Сколько акций у нас есть
                var existing_action = from action_owned in this.myDataSet.ActionsOwnedView.AsEnumerable()
                                      where action_owned.ActionID == actions_to_buy.First().ActionID
                                      select action_owned;

                if (existing_action.Count() > 0)
                {   // Акция уже есть в собственности
                    this.actionsOwnedTableAdapter.IncreaseQuantity(q, action_to_buy.ActionID);
                }
                else
                {
                    // Акции еще нет в собственности
                    this.actionsOwnedTableAdapter.FirstBuy(action_to_buy.ActionID, q, action_to_buy.PriceThree);
                }

                this.walletTableAdapter.DecreaseAmount(q * action_to_buy.PriceThree);

                q--;
            }

            UpdateActionsOwnedView();
            UpdateAmount();
        }

        private void btn_auto_sale_Click(object sender, EventArgs e)
        {
            // Акции в собственности
            var owned_actions = this.myDataSet.ActionsOwnedView.AsEnumerable();

            // Формируем список "дешевеющих" акций
            // - объединяем акции в собственности с акциями в продаже
            // - получаем прогноз и текущую цену
            // - отбираем только те, где прогноз ниже текущей цены
            var falling_actions =
                (from owned in owned_actions // акции в собственности
                 join sale in _actionsInSale // акции в продаже
                     on owned.ActionID equals sale.ActionID // объединяем по ID акции
                 where sale.Forecast < sale.PriceThree // условие "дешевеет"
                 orderby sale.Forecast ascending // сортировка по возрастанию
                 select new
                 {
                     ActionID = owned.ActionID,
                     Name = sale.Name,
                     Quantity = owned.Quantity,
                     Price = sale.PriceThree,
                     Forecast = sale.Forecast
                 }).ToList(); // преобразуем в список

            // Нету лоу акций? - автопродажы нету
            if (falling_actions.Count == 0)
            {
                MessageBox.Show("Дешевеющих акций нет");
                return;
            }

            // Определяем, сколько акций продаём
            int count_to_sell = falling_actions.Count / 2;

            string sale_list = "Будут проданы следующие акции:\n\n";
            decimal total_sum = 0;

            for (int i = 0; i < count_to_sell; i++)
            {
                var action = falling_actions[i];

                int sell_quantity = action.Quantity / 2;
                // Если кол-во 0 — продаём хотя бы 1
                if (sell_quantity == 0)
                    sell_quantity = 1;

                // Добавляем строку в сообщение для пользователя
                sale_list +=
                    $"{action.Name} | Цена: {action.Price} | " +
                    $"Прогноз: {action.Forecast} | " +
                    $"Кол-во: {sell_quantity} шт.\n";

                total_sum += sell_quantity * action.Price;
            }

            sale_list += $"\nИтого к получению: {total_sum}";

            // Подтверждение
            if (MessageBox.Show(sale_list, "Автоматическая продажа", MessageBoxButtons.
                OKCancel) == DialogResult.Cancel)
                return;

            // Продажа
            for (int i = 0; i < count_to_sell;i++)
            {
                var action = falling_actions[i];

                int sell_quantity = action.Quantity / 2;
                if (sell_quantity == 0)
                    sell_quantity = 1;

                // Если после продажи остаются акции — уменьшаем количество
                if (action.Quantity > sell_quantity)
                {
                    this.actionsOwnedTableAdapter.DecreaseQuantity(
                        sell_quantity, action.ActionID);
                    // запрос update
                }
                else
                {
                    // Если продаём всё — удаляем запись из собственности
                    this.actionsOwnedTableAdapter.LastSell(action.ActionID);
                }

                this.walletTableAdapter.IncreaseAmount(sell_quantity * action.Price);
            }
            UpdateActionsOwnedView();
            UpdateAmount();

            MessageBox.Show("Автоматическая продажа выполнена");

        }
    }
}
