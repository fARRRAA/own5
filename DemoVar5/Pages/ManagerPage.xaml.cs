using DemoVar5.Database;
using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для ManagerPage.xaml
    /// </summary>
    public partial class ManagerPage : Page
    {
        private List<Product> allProducts;
        private List<Product> filteredProducts;
        public ManagerPage()
        {
            InitializeComponent();
            LoadProducts();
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
        private void ApplyFilters()
        {
            var filtered = new List<Product>(allProducts);
            var search = SearchText.Text.Trim().ToLower();
            filtered = ConnectionDb.db.Product.Where(

                x => x.name.ToLower().Contains(search)
                || x.article.ToLower().Contains(search)
                || x.description.ToLower().ToLower().Contains(search)
                || x.ProductCategory.name.ToLower().Contains(search)
                || x.Manufacturer.name.ToLower().Contains(search)
                || x.Supplier.name.ToLower().Contains(search)
                ).ToList();
            var disc = DiscountCombo.SelectedIndex;
            switch (disc)
            {
                case 1:
                    filtered = filtered.Where(x => x.discount >= 0 && x.discount < 11).ToList();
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
                case 1:
                    filtered = filtered.OrderBy(x => x.price).ToList();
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
    }
}
