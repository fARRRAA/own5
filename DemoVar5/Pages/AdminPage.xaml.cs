using DemoVar5.Database;
using DemoVar5.Dialogs;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DemoVar5.Pages
{
    /// <summary>
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        private List<Product> allProducts;
        private List<Product> filteredProducts;

        public AdminPage()
        {
            InitializeComponent();
            LoadProducts();
            LoadOrder();
        }

        private void LoadProducts()
        {
            try
            {
                var products = ConnectionDb.db.Product.Include(x => x.ProductCategory).Include(x => x.Manufacturer)
                    .Include(x => x.Supplier).Include(x => x.Unit).ToList();
                ProductsLIst.ItemsSource = products;
                allProducts = products;
                filteredProducts = products;

            }
            catch
            {
                MessageBox.Show("ошибка получения данныз попробуйте еще раз", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void LoadOrder()
        {
            var orders = ConnectionDb.db.Order.Include(x => x.OrderStatus).Include(x => x.PickUpPoint1).Include(x => x.PickUpPoint1.Street)
                .Include(x => x.PickUpPoint1.Street.City).ToList();
            var test = orders[0].PickUpPoint1;
            var ad = test.Street.name + test.Street.City.name;

            OrdersList.ItemsSource= orders;
        }
        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if(sender is Border border && border.Tag is Product product)
            {
                var editDialog = new AddEditProduct(product);
                if (editDialog.ShowDialog() == true)
                {
                    LoadProducts();
                }
            }
        }
        private void ApplyFilters()
        {
            var filtered = new List<Product>(allProducts);
            var search = SearchText.Text.Trim().ToLower();
            filtered = ConnectionDb.db.Product.Where(
                
                x=>x.name.ToLower().Contains(search)
                || x.article.ToLower().Contains(search)
                ||x.description.ToLower().ToLower().Contains(search)
                ||x.ProductCategory.name.ToLower().Contains(search)   
                ||x.Manufacturer.name.ToLower().Contains(search)
                ||x.Supplier.name.ToLower().Contains(search)
                ).ToList();
            var disc = DiscountCombo.SelectedIndex;
            switch (disc)
            {
                case 1:filtered = filtered.Where(x => x.discount >= 0 && x.discount < 11).ToList();
                    break;
                case 2:
                    filtered = filtered.Where(x => x.discount >= 11 && x.discount < 15).ToList();
                    break;
                case 3:
                    filtered = filtered.Where(x => x.discount >= 15).ToList();
                    break;
                  
            }
            var sort = SortCombo.SelectedIndex;
            switch (sort)
            {
                case 1: filtered = filtered.OrderBy(x => x.price).ToList();
                    break;
                case 2:
                    filtered = filtered.OrderByDescending(x => x.price).ToList();
                    break;
                case 3:
                    filtered = filtered.OrderBy(x => x.inStock).ToList();
                    break;
                case 4:
                    filtered = filtered.OrderByDescending(x => x.inStock).ToList();
                    break;
            }
            ProductsLIst.ItemsSource = filtered;
               
        }
        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Product product)
            {
                var orders = ConnectionDb.db.ProductOrder.Where(x => x.productId == product.id);
                if (orders.Any())
                {
                    MessageBox.Show("нельзя удалить есть в заказе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                var res = MessageBox.Show("удалить това?","Вопрос",MessageBoxButton.YesNo,MessageBoxImage.Question);
                if(res==MessageBoxResult.Yes)
                {
                    var prod = ConnectionDb.db.Product.Find(product.id);
                    if (prod != null)
                    {
                        try
                        {
                            ConnectionDb.db.Product.Remove(prod);
                            ConnectionDb.db.SaveChanges();
                            LoadProducts();
                        }
                        catch
                        {
                            MessageBox.Show("ошибка получения данныз попробуйте еще раз", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                        }
                    }
                }
            }
        }

        private void AddProductBtn_Click(object sender, RoutedEventArgs e)
        {
            var editDialog = new AddEditProduct();
            if (editDialog.ShowDialog() == true)
            {
                LoadProducts();
            }
        }

        private void SearchText_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (allProducts != null)
            {
                ApplyFilters();
            }
        }

        private void DiscountCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (allProducts != null)
            {
                ApplyFilters();
            }
        }

        private void SortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (allProducts != null)
            {
                ApplyFilters();
            }
        }

        private void Border_MouseLeftButtonDown_1(object sender, MouseButtonEventArgs e)
        {
            if(sender is Border border && border.Tag is Order order)
            {
                var editWindow = new AddEditOrder(order);
                if (editWindow.ShowDialog() == true)
                {
                    LoadOrder();
                }
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new AddEditOrder();
            if (editWindow.ShowDialog() == true)
            {
                LoadOrder();
            }
        }
        private void DeleteOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            if(sender is Button button && button.Tag is Order order)
            {
                var res = MessageBox.Show("del?", "ask", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (res == MessageBoxResult.Yes)
                {
                    try
                    {
                        var order1 = ConnectionDb.db.Order.Find(order.id);
                        if (order != null)
                        {
                            ConnectionDb.db.Order.Remove(order1);
                            ConnectionDb.db.SaveChanges();
                            LoadOrder();
                            MessageBox.Show("deleted", "del", MessageBoxButton.OK, MessageBoxImage.Information);

                        }
                    }
                    catch
                    {

                    }
                }
            }
        }

       
    }
}
