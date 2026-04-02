using Laba3_oop;
using System;
using System.Collections.Generic;
using System.Text;

namespace LABA_4_OOP
{
    internal class ShopFacade
    {
        /// <summary>
        /// Текущий активный объект интернет-магазина
        /// </summary>
        private InternetShop? CurrentShop;

        /// <summary>
        /// Коллекция для хранения всех созданных объектов интернет-магазинов
        /// </summary>
        private List<InternetShop> ShopsList;

        /// <summary>
        /// Объект билдера
        /// </summary>
        ShopBuilder CurrentShopBuilder = new DefaultShopBuilder();

        /// <summary>
        /// Конструктор фасада
        /// </summary>
        public ShopFacade()
        {
            ShopsList = new List<InternetShop>();
            CurrentShopBuilder = new DefaultShopBuilder();
            CurrentShop = null;
        }

        /// <summary>
        /// Устанавливает название магазина через текущий билдер
        /// </summary>
        /// <param name="name">Название интернет-магазина</param>
        public void InstallName(string name)
        {
            CurrentShopBuilder.InstallName(name);
        }

        /// <summary>
        /// Устанавливает адрес склада магазина через текущий билдер
        /// </summary>
        /// <param name="address">Адрес склада</param>
        public void InstallAddress(string address)
        {
            CurrentShopBuilder.InstallAddress(address);
        }

        /// <summary>
        /// Устанавливает количество покупок в сутки через текущий билдер
        /// </summary>
        /// <param name="count">Число покупок</param>
        public void InstallPurchaseCount(int count)
        {
            CurrentShopBuilder.InstallPurchaseCount(count);
        }

        /// <summary>
        /// Устанавливает количество товаров в ассортименте через текущий билдер
        /// </summary>
        /// <param name="count">Количество товаров</param>
        public void InstallProductCount(int count)
        {
            CurrentShopBuilder.InstallProductCount(count);
        }

        /// <summary>
        /// Устанавливает средний чек магазина через текущий билдер
        /// </summary>
        /// <param name="check">Средний чек (в рублях)</param>
        public void InstallAverageCheck(double check)
        {
            CurrentShopBuilder.InstallAverageCheck(check);
        }

        /// <summary>
        /// Устанавливает рейтинг магазина через текущий билдер
        /// </summary>
        /// <param name="rating">Рейтинг (от 1 до 5)</param>
        public void InstallRating(double rating)
        {
            CurrentShopBuilder.InstallRating(rating);
        }

        /// <summary>
        /// Устанавливает статус активности магазина через текущий билдер
        /// </summary>
        /// <param name="isActive">true — активен, false — неактивен</param>
        public void InstallIsActive(bool isActive)
        {
            CurrentShopBuilder.InstallIsActive(isActive);
        }

        /// <summary>
        /// Создаёт новый объект интернет-магазина с помощью текущего билдера
        /// </summary>
        /// <returns>Всегда возвращает true при успешном создании</returns>
        public bool CreateShop()
        {
            var newShop = CurrentShopBuilder.Build();
            ShopsList.Add(newShop);
            CurrentShop = newShop;
            return true;
        }

        /// <summary>
        /// Удаляет интернет-магазин по указанному индексу из списка
        /// </summary>
        /// <param name="index">Индекс удаляемого магазина в списке</param>
        /// <returns>true, если удаление выполнено успешно; false, если индекс недопустим</returns>
        public bool DeleteShop(int index)
        {
            if (index < 0 || index >= ShopsList.Count)
            {
                return false;
            }
            bool wasCurrent = (CurrentShop != null && ShopsList[index] == CurrentShop);
            ShopsList.RemoveAt(index);
            if (ShopsList.Count == 0)
            {
                CurrentShop = null;
            }
            else if (wasCurrent)
            {
                CurrentShop = ShopsList[0];
            }
            return true;
        }

        /// <summary>
        /// Выбирает текущий магазин по индексу
        /// </summary>
        /// <param name="index">Индекс магазина в списке</param>
        public void SelectShop(int index)
        {
            if (index >= 0 && index < ShopsList.Count)
            {
                CurrentShop = ShopsList[index];
            }
        }

        /// <summary>
        /// Возвращает количество созданных интернет-магазинов
        /// </summary>
        /// <returns>Число магазинов в коллекции</returns>
        public int GetShopsCount()
        {
            return ShopsList.Count;
        }

        /// <summary>
        /// Формирует список строк для отображения в комбобоксе
        /// </summary>
        /// <returns>Список строк для отображения</returns>
        public List<string> GetShopListDisplay()
        {
            var list = new List<string>();
            for (int i = 0; i < ShopsList.Count; i++)
            {
                string item = $"Объект {i + 1}: {ShopsList[i].Name}";
                if (ShopsList[i] == CurrentShop)
                {
                    item += " (текущий)";
                }
                list.Add(item);
            }
            return list;
        }

        /// <summary>
        /// Возвращает текущий активный объект интернет-магазина
        /// </summary>
        /// <returns>Текущий магазин</returns>
        public InternetShop GetCurrentShop()
        {
            return CurrentShop;
        }

        /// <summary>
        /// Устанавливает тип билдера по строковому идентификатору
        /// </summary>
        /// <param name="builderType">Название типа</param>
        public void SetBuilderType(string builderType)
        {
            switch (builderType)
            {
                case "Крупный":
                    CurrentShopBuilder = new LargeShopBuilder();
                    break;
                case "Маленький":
                    CurrentShopBuilder = new SmallShopBuilder();
                    break;
                case "Премиум":
                    CurrentShopBuilder = new PremiumShopBuilder();
                    break;
                default:
                    CurrentShopBuilder = new DefaultShopBuilder();
                    break;
            }
        }
    }
}
