using Laba3_oop;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace LABA_4_OOP
{
    public partial class Form1 : Form
    {
        /// <summary>
        /// Фасад
        /// </summary>
        private ShopFacade Facade;

        /// <summary>
        /// Конструктор формы
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            Facade = new ShopFacade();
            comboBox2.SelectedIndex = 3;
            BoxMessage.ShowNativeMessageBox("Приветствие", "Лабораторная работа № 3. Структурные паттерны \n\rFacade(Фасад)\n\rГруппа: " +
                "24ВП2\r\nБригада 11: Кузнецов Н.Д. Липатов М.В.", BoxMessage.InfoCode);
        }

        /// <summary>
        /// Обработчик кнопки закрытия
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие</param>
        /// <param name="e">Аргументы события</param>
        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Обработчик кнопки создания объекта интернет-магазина
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие</param>
        /// <param name="e">Аргументы события</param>
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string name = textBox1.Text.Trim();
                string address = textBox2.Text.Trim();  
                if (!InputChecker.IsValidShopName(name))
                {
                    BoxMessage.ShowNativeMessageBox("Ошибка", "Имя магазина некорректно", BoxMessage.ErrorCode);
                    return;
                }
                if (!InputChecker.IsValidAddress(address))
                {
                    BoxMessage.ShowNativeMessageBox("Ошибка", "Адрес магазина некорректен", BoxMessage.ErrorCode);
                    return;
                }
                if (Facade.CreateShop())
                {
                    string BuilderName = (string)comboBox2.SelectedItem;
                    BoxMessage.ShowNativeMessageBox("Успех", "Объект создан с помощью билдера " + BuilderName, BoxMessage.SuccessCode);
                    UpdateObjectsCount();
                    UpdateObjectsList();
                    DisplayCurrentShopInfo();
                    showFieldsData();
                }
            }
            catch (ArgumentException ex)
            {
                BoxMessage.ShowNativeMessageBox("Ошибка", $"Ошибка создания: {ex.Message}", BoxMessage.ErrorCode);
            }
        }

        /// <summary>
        /// Обновляет отображение количества созданных объектов в интерфейсе
        /// </summary>
        private void UpdateObjectsCount()
        {
            lblObjectCount.Text = $"Создано объектов: {Facade.GetShopsCount()}";
        }

        /// <summary>
        /// Обновляет список объектов в комбобоксе
        /// </summary>
        private void UpdateObjectsList()
        {
            cmbObjectsList.Items.Clear();
            var items = Facade.GetShopListDisplay();
            cmbObjectsList.Items.AddRange(items.ToArray());

            if (Facade.GetShopsCount() > 0)
            {
                int idx = -1;
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i].Contains("(текущий)"))
                    {
                        idx = i;
                        break;
                    }
                }
                if (idx >= 0)
                {
                    cmbObjectsList.SelectedIndex = idx;
                }
                var shop = Facade.GetCurrentShop();
                lblCurrentObject.Text = shop != null ? $"Текущий объект: {shop.Name}" : "Текущий объект: не выбран";
            }
            else
            {
                lblCurrentObject.Text = "Текущий объект: не выбран";
            }
        }

        /// <summary>
        /// Отображает информацию о текущем объекте в текстовом поле
        /// </summary>
        private void DisplayCurrentShopInfo()
        {
            var shop = Facade.GetCurrentShop();
            if (shop == null)
            {
                BoxMessage.ShowNativeMessageBox("Ошибка", "Сначала создайте объект!", BoxMessage.ErrorCode);
                return;
            }
            txtDisplayInfo.Clear();
            txtDisplayInfo.AppendText(shop.ToString());
        }

        /// <summary>
        /// Удаление выбранного объекта
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие</param>
        /// <param name="e">Аргументы события</param>
        private void btnDeleteObject_Click(object sender, EventArgs e)
        {
            if (cmbObjectsList.SelectedIndex < 0)
            {
                BoxMessage.ShowNativeMessageBox("Ошибка", "Выберите объект для удаления!", BoxMessage.ErrorCode);
                return;
            }
            int indexToDelete = cmbObjectsList.SelectedIndex;
            var items = Facade.GetShopListDisplay();
            if (indexToDelete >= items.Count)
            {
                return;
            }
            string deletedName = items[indexToDelete];
            int result = BoxMessage.ShowNativeMessageBox("Подтверждение", $"Удалить объект '{deletedName}'?", BoxMessage.ConfirmCode);
            if (result == 6 && Facade.DeleteShop(indexToDelete))
            {
                UpdateObjectsCount();
                UpdateObjectsList();
                DisplayCurrentShopInfo();
                showFieldsData();
                BoxMessage.ShowNativeMessageBox("Успех", "Объект удален", BoxMessage.SuccessCode);
            }
        }

        /// <summary>
        /// Сброс значений полей
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void resetButton_Click(object sender, EventArgs e)
        {
            resetFields();
        }

        /// <summary>
        /// Очищает все поля формы
        /// </summary>
        private void resetFields()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            numericUpDown1.Value = 0;
            numericUpDown2.Value = 0;
            numericUpDown3.Value = 0.00m;
            numericUpDown4.Value = 0.0m;
            comboBox1.SelectedIndex = -1;
        }

        /// <summary>
        /// Обработчик события выбора объекта в списке
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие</param>
        /// <param name="e">Аргументы события</param>
        private void cmbObjectsList_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int index = cmbObjectsList.SelectedIndex;
            Facade.SelectShop(index);
            UpdateObjectsList();
            DisplayCurrentShopInfo();
            showFieldsData();
            var shop = Facade.GetCurrentShop();
            BoxMessage.ShowNativeMessageBox("Успех", $"Переключено на объект: {shop?.Name}", BoxMessage.SuccessCode);
        }

        /// <summary>
        /// Заполняет поля формы данными из указанного объекта интернет-магазина
        /// </summary>
        /// <param name="shop">Объект интернет-магазина</param>
        private void showFieldsData()
        {
            var shop = Facade.GetCurrentShop();
            if (shop != null)
            {
                textBox1.Text = shop.Name;
                textBox2.Text = shop.Address;
                numericUpDown1.Value = shop.PurchaseCount;
                numericUpDown2.Value = shop.ProductCount;
                numericUpDown3.Value = (decimal)shop.AverageCheck;
                numericUpDown4.Value = (decimal)shop.Rating;
                comboBox1.SelectedIndex = shop.IsActive ? 0 : 1;
            }
            else
            {
                resetFields();
            }
        }

        /// <summary>
        /// Обработчик кнопки очистки текстового поля
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие</param>
        /// <param name="e">Аргументы события</param>
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplayInfo.Clear();
        }

        /// <summary>
        /// Обработчик кнопки отображения полной информации о текущем объекте
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие</param>
        /// <param name="e">Аргументы события</param>
        private void btnShowInfo_Click_1(object sender, EventArgs e)
        {
            DisplayCurrentShopInfo();
        }

        /// <summary>
        /// Обработчик изменения текста в поле ввода названия магазина
        /// Передаёт введённое имя текущему строителю
        /// </summary>
        /// <param name="sender">Поле ввода textBox1</param>
        /// <param name="e">Аргументы события</param>
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Facade.InstallName(textBox1.Text.Trim());
        }

        /// <summary>
        /// Обработчик изменения текста в поле ввода адреса магазина
        /// Передаёт введённый адрес текущему строителю
        /// </summary>
        /// <param name="sender">Поле ввода textBox2</param>
        /// <param name="e">Аргументы события</param>
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            Facade.InstallAddress(textBox2.Text.Trim());
        }

        /// <summary>
        /// Обработчик изменения количества покупок
        /// Передаёт новое значение строителю
        /// </summary>
        /// <param name="sender">Элемент numericUpDown1</param>
        /// <param name="e">Аргументы события</param>
        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            Facade.InstallPurchaseCount((int)numericUpDown1.Value);
        }

        /// <summary>
        /// Обработчик изменения количества товаров
        /// Передаёт новое значение строителю
        /// </summary>
        /// <param name="sender">Элемент numericUpDown2</param>
        /// <param name="e">Аргументы события</param>
        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            Facade.InstallProductCount((int)numericUpDown2.Value);
        }

        /// <summary>
        /// Обработчик изменения среднего чека
        /// Передаёт новое значение строителю
        /// </summary>
        /// <param name="sender">Элемент numericUpDown3</param>
        /// <param name="e">Аргументы события</param>
        private void numericUpDown3_ValueChanged(object sender, EventArgs e)
        {
            Facade.InstallAverageCheck((double)numericUpDown3.Value);
        }

        /// <summary>
        /// Обработчик изменения рейтинга магазина
        /// Передаёт новое значение строителю
        /// </summary>
        /// <param name="sender">Элемент numericUpDown4</param>
        /// <param name="e">Аргументы события</param>
        private void numericUpDown4_ValueChanged(object sender, EventArgs e)
        {
            Facade.InstallRating((double)numericUpDown4.Value);
        }

        /// <summary>
        /// Обработчик изменения выбора статуса активности магазина
        /// Устанавливает флаг активности в строителе
        /// </summary>
        /// <param name="sender">Элемент comboBox1</param>
        /// <param name="e">Аргументы события</param>
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isActive = comboBox1.SelectedIndex == 0;
            Facade.InstallIsActive(isActive);
        }

        /// <summary>
        /// Обработчик выбора типа магазина
        /// Заполняет поля формы значениями-примерами и переключает текущий строитель
        /// </summary>
        /// <param name="sender">Элемент comboBox2</param>
        /// <param name="e">Аргументы события</param>
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = comboBox2.SelectedIndex;
            string selected = comboBox2.SelectedItem.ToString();
            Facade.SetBuilderType(selected);
            switch (index)
            {
                case 0:
                    textBox1.Text = "Крупный интернет-магазин";
                    textBox2.Text = "Не указан";
                    numericUpDown1.Value = 1500;
                    numericUpDown2.Value = 5000;
                    numericUpDown3.Value = 5000.0m;
                    numericUpDown4.Value = 4.5m;
                    comboBox1.SelectedIndex = 0;
                    break;
                case 1:
                    textBox1.Text = "Маленький интернет-магазин";
                    textBox2.Text = "Не указан";
                    numericUpDown1.Value = 40;
                    numericUpDown2.Value = 150;
                    numericUpDown3.Value = 400.0m;
                    numericUpDown4.Value = 3.4m;
                    comboBox1.SelectedIndex = 0;
                    break;
                case 2:
                    textBox1.Text = "Премиум интернет-магазин";
                    textBox2.Text = "Не указан";
                    numericUpDown1.Value = 2500;
                    numericUpDown2.Value = 5000;
                    numericUpDown3.Value = 5000.0m;
                    numericUpDown4.Value = 4.9m;
                    comboBox1.SelectedIndex = 0;
                    break;
                default:
                    textBox1.Text = "Noname";
                    textBox2.Text = "Noaddress";
                    numericUpDown1.Value = 0;
                    numericUpDown2.Value = 0;
                    numericUpDown3.Value = 0.0m;
                    numericUpDown4.Value = 0.0m;
                    comboBox1.SelectedIndex = 1;
                    break;
            }
            Facade.InstallName(textBox1.Text.Trim());
            Facade.InstallAddress(textBox2.Text.Trim());
            Facade.InstallPurchaseCount((int)numericUpDown1.Value);
            Facade.InstallProductCount((int)numericUpDown2.Value);
            Facade.InstallAverageCheck((double)numericUpDown3.Value);
            Facade.InstallRating((double)numericUpDown4.Value);
            Facade.InstallIsActive(comboBox1.SelectedIndex == 0);
        }
    }
}
