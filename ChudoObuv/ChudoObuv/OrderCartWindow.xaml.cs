using System;
using System.Linq;
using System.Windows;
using ChudoObuv.Models;

namespace ChudoObuv
{
    public partial class OrderCartWindow : Window
    {
        public OrderCartWindow()
        {
            InitializeComponent();
            RefreshCart();
        }

        private void RefreshCart()
        {
            CartDataGrid.ItemsSource = null;
            CartDataGrid.ItemsSource = AppSession.CurrentCart;

            decimal total = AppSession.CurrentCart.Sum(i => i.TotalItemPrice);
            TotalSumTextBlock.Text = $"Итого по заказу: {total:N2} ₽";
        }

        private void RemoveItemButton_Click(object sender, RoutedEventArgs e)
        {
            if (CartDataGrid.SelectedItem is not OrderItem selectedItem)
            {
                MessageBox.Show("Выберите товарную позицию в таблице для удаления.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            AppSession.CurrentCart.Remove(selectedItem);
            RefreshCart();
        }

        private void CancelOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (AppSession.CurrentCart.Count == 0)
            {
                Close();
                return;
            }

            var result = MessageBox.Show(
                "Вы уверены, что хотите отказаться от заказа? Все выбранные позиции будут очищены.",
                "Подтверждение отмены",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                AppSession.CurrentCart.Clear();
                RefreshCart();
                Close();
            }
        }

        private void ConfirmOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (AppSession.CurrentCart.Count == 0)
            {
                MessageBox.Show("В заказе нет ни одной товарной позиции. Добавьте товары из каталога перед подтверждением.",
                    "Ошибка оформления", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            foreach (var cartItem in AppSession.CurrentCart)
            {
                var shoe = MockCatalog.Shoes.FirstOrDefault(s => s.ShoeId == cartItem.ShoeId);
                var sizeItem = shoe?.Sizes.FirstOrDefault(sz => sz.ProductItemId == cartItem.ProductItemId);

                if (sizeItem != null)
                {
                    sizeItem.AvailableQuantity = Math.Max(0, sizeItem.AvailableQuantity - cartItem.Quantity);
                }
            }

            int nextOrderId = AppSession.Orders.Count > 0 ? AppSession.Orders.Max(o => o.OrderId) + 1 : 11;
            Order newOrder = new Order
            {
                OrderId = nextOrderId,
                OrderDate = DateTime.Now,
                UserId = AppSession.CurrentUser!.UserId,
                ClientFullName = AppSession.CurrentUser.FullName,
                Items = AppSession.CurrentCart.ToList()
            };

            AppSession.Orders.Add(newOrder);
            AppSession.CurrentCart.Clear();

            MessageBox.Show(
                $"Заказ №{newOrder.OrderId} от {newOrder.OrderDate:dd.MM.yyyy} успешно оформлен!\nКоличество доступных товаров в каталоге обновлено.",
                "Заказ оформлен",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            Close();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
