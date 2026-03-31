using Laba3_oop;

namespace LABA_4_OOP
{
    public partial class Form1 : Form
    {
        /// <summary>
        /// Текущий активный объект интернет-магазина
        /// </summary>
        private InternetShop CurrentShop;

        /// <summary>
        /// Коллекция для хранения всех созданных объектов интернет-магазинов
        /// </summary>
        private List<InternetShop> ShopsList;


        public Form1()
        {
            InitializeComponent();
            InitializeComponent();
            ShopsList = new List<InternetShop>();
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
        /// Обработчик события выбора объекта в списке
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие</param>
        /// <param name="e">Аргументы события</param>
        private void cmbObjectsList_SelectionChangeCommitted(object sender, EventArgs e)
        {
            CurrentShop = ShopsList[cmbObjectsList.SelectedIndex];
            UpdateObjectsList();
            DisplayCurrentShopInfo();
            showFieldsData(CurrentShop);
            BoxMessage.ShowNativeMessageBox("Успех", $"Переключено на объект: {CurrentShop.Name}", BoxMessage.SuccessCode);
        }

        /// <summary>
        /// Обновляет список объектов в комбобоксе
        /// </summary>
        private void UpdateObjectsList()
        {
            cmbObjectsList.Items.Clear();
            for (int i = 0; i < ShopsList.Count; i++)
            {
                string displayName = $"Объект {i + 1}: {ShopsList[i].Name}";
                if (ShopsList[i] == CurrentShop)
                {
                    displayName += " (текущий)";
                }
                cmbObjectsList.Items.Add(displayName);
            }
            if (CurrentShop != null)
            {
                int currentIndex = ShopsList.IndexOf(CurrentShop);
                if (currentIndex >= 0)
                {
                    cmbObjectsList.SelectedIndex = currentIndex;
                }
                lblCurrentObject.Text = $"Текущий объект: {CurrentShop.Name}";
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
            if (CurrentShop == null)
            {
                BoxMessage.ShowNativeMessageBox("Ошибка", "Сначала создайте объект!", BoxMessage.ErrorCode);
                return;
            }
            txtDisplayInfo.Clear();
            txtDisplayInfo.AppendText(CurrentShop.ToString());
        }

        /// <summary>
        /// Заполняет поля формы данными из указанного объекта интернет-магазина
        /// </summary>
        /// <param name="shop">Объект интернет-магазина</param>
        private void showFieldsData(InternetShop shop)
        {
            textBox1.Text = shop.Name;
            textBox2.Text = shop.Address;
            numericUpDown1.Value = shop.PurchaseCount;
            numericUpDown2.Value = shop.ProductCount;
            numericUpDown3.Value = (decimal)shop.AverageCheck;
            numericUpDown4.Value = (decimal)shop.Rating;
            comboBox1.SelectedIndex = shop.IsActive == true ? 0 : 1;
        }

        /// <summary>
        /// Обработчик кнопки создания объекта интернет-магазина
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие</param>
        /// <param name="e">Аргументы события</param>
        private void button1_Click(object sender, EventArgs e)
        {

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
        /// Удаление выбранного объекта
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие</param>
        /// <param name="e">Аргументы события</param>
        private void btnDeleteObject_Click(object sender, EventArgs e)
        {
            if (cmbObjectsList.SelectedIndex >= 0 && cmbObjectsList.SelectedIndex < ShopsList.Count)
            {
                int indexToDelete = cmbObjectsList.SelectedIndex;
                string deletedName = ShopsList[indexToDelete].Name;
                bool wasCurrent = (CurrentShop != null && ShopsList[indexToDelete] == CurrentShop);
                int result = BoxMessage.ShowNativeMessageBox("Подтверждение", $"Удалить объект '{deletedName}'?", BoxMessage.ConfirmCode);
                if (result == 6)
                {
                    ShopsList.RemoveAt(indexToDelete);
                    if (ShopsList.Count == 0)
                    {
                        CurrentShop = null;
                        txtDisplayInfo.Clear();
                        resetFields();
                        UpdateObjectsCount();
                        UpdateObjectsList();
                        BoxMessage.ShowNativeMessageBox("Успех", "Объект удален", BoxMessage.SuccessCode);
                        return;
                    }
                    if (wasCurrent)
                    {
                        CurrentShop = ShopsList[0];
                        DisplayCurrentShopInfo();
                        showFieldsData(CurrentShop);
                    }
                    else if (CurrentShop != null && indexToDelete < ShopsList.IndexOf(CurrentShop))
                    {
                        DisplayCurrentShopInfo();
                    }
                    UpdateObjectsCount();
                    UpdateObjectsList();
                    txtDisplayInfo.Text = "";
                    BoxMessage.ShowNativeMessageBox("Успех", "Объект удален", BoxMessage.SuccessCode);
                }
            }
            else
            {
                BoxMessage.ShowNativeMessageBox("Ошибка", "Выберите объект для удаления!", BoxMessage.ErrorCode);
            }
        }

        /// <summary>
        /// Обновляет отображение количества созданных объектов в интерфейсе
        /// </summary>
        private void UpdateObjectsCount()
        {
            lblObjectCount.Text = $"Создано объектов: {ShopsList.Count}";
        }
    }
}
