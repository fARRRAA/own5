using DemoVar5.Database;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace DemoVar5.Dialogs
{
    /// <summary>
    /// Логика взаимодействия для AddEditProduct.xaml
    /// </summary>
    public partial class AddEditProduct : Window
    {
        private  Product editingProduct;
        private bool isEdit;
        private string selectedImage;
        private string originalImage;
        public AddEditProduct()
        {
            InitializeComponent();
            isEdit  = false;
            DialogTitle.Text = "Создание товара";
            LoadComboBox();
        }
        public AddEditProduct(Product product)
        {
            InitializeComponent();
            editingProduct = product;
            DialogTitle.Text = "Редактирование товара";
            isEdit = true;
            LoadComboBox();
            LoadOrderData();

        }
        private void LoadComboBox()
        {
            try
            {
                var mans = ConnectionDb.db.Manufacturer.ToList();
                ManufacturerCombo.ItemsSource = mans;
                var supps = ConnectionDb.db.Supplier.ToList();
                SupplierCombo.ItemsSource = supps;
                var cats = ConnectionDb.db.ProductCategory.ToList();
                CategoryCombo.ItemsSource = cats;
                var units = ConnectionDb.db.Unit.ToList();
                UnitCombo.ItemsSource = units;
            }
            catch
            {
                MessageBox.Show("ошибка получения данныз попробуйте еще раз", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

            }

        }
        private void LoadOrderData()
        {
            ArticleText.Text = editingProduct.article;
            NameText.Text = editingProduct.name;
            DescText.Text=editingProduct.description;   
            PriceText.Text=editingProduct.price.ToString();
            DiscountText.Text=editingProduct.discount.ToString();
            InStockText.Text=editingProduct.inStock.ToString();
            UnitCombo.SelectedItem = ConnectionDb.db.Unit.FirstOrDefault(x => x.id == editingProduct.unitId);
            SupplierCombo.SelectedItem = editingProduct.Supplier;
            ManufacturerCombo.SelectedItem = editingProduct.Manufacturer;
            CategoryCombo.SelectedItem = ConnectionDb.db.ProductCategory.FirstOrDefault(x => x.id == editingProduct.categoryId);
            ProductImage.Source = new BitmapImage(new Uri(editingProduct.imagePath));
            if (!string.IsNullOrEmpty(editingProduct.photo))
            {
                originalImage = editingProduct.photo;
                var path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", originalImage);
                if (File.Exists(path))
                {
                    ProductImage.Source = new BitmapImage(new Uri(path));
                }
            }
        }
        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(ArticleText.Text) || string.IsNullOrEmpty(NameText.Text)
                || string.IsNullOrEmpty(DescText.Text) || string.IsNullOrEmpty(PriceText.Text)
                || string.IsNullOrEmpty(DiscountText.Text) ||
                string.IsNullOrEmpty(InStockText.Text) || UnitCombo.SelectedItem == null ||
                SupplierCombo.SelectedItem == null || ManufacturerCombo.SelectedItem == null
                ||CategoryCombo.SelectedItem==null)
            {
                MessageBox.Show("заполните все поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if(!decimal.TryParse(PriceText.Text, out decimal price)|| price <= 0){
                MessageBox.Show("Сделайте корректную цену", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!int.TryParse(DiscountText.Text, out int disc)|| disc >100||disc<0){
                MessageBox.Show("Сделайте корректную скидку", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!int.TryParse(InStockText.Text, out int stock)||  stock < 0){
                MessageBox.Show("Сделайте корректную колво", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            try
            {
                var product = isEdit ? editingProduct : new Product();
                product.article = ArticleText.Text;
                product.name = NameText.Text;
                product.description = DescText.Text;
                product.price= decimal.Parse(PriceText.Text);
                product.discount = int.Parse(DiscountText.Text);
                product.inStock = int.Parse(InStockText.Text);
                var selectedCat = CategoryCombo.SelectedItem as ProductCategory;
                product.categoryId = selectedCat.id;
                var selectedUnit = UnitCombo.SelectedItem as Unit;
                product.unitId = selectedUnit.id;
                var selectedMan = ManufacturerCombo.SelectedItem as Manufacturer;
                product.manufacturerId = selectedMan.id;
                var selectedSupp = SupplierCombo.SelectedItem as Supplier;
                product.supplierId=selectedSupp.id;
                if (!string.IsNullOrEmpty(selectedImage))
                {
                    var fileName = SaveImage(selectedImage);
                    if (isEdit && !string.IsNullOrEmpty(originalImage) && originalImage != fileName)
                    {
                        DeleteOldPhoto(originalImage);
                        
                    }
                    product.photo = fileName;
                }
                else if (isEdit && selectedImage == null && !string.IsNullOrEmpty(originalImage))
                {
                    DeleteOldPhoto(originalImage);
                    product.photo = null;
                }
                if (!isEdit)
                {
                    ConnectionDb.db.Product.Add(product);
                }
                ConnectionDb.db.SaveChanges();
                MessageBox.Show(isEdit? "Товар был изменен":"Товар создан", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch
            {
                MessageBox.Show("ошибка создания", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }
        private void DeleteOldPhoto(string image)
        {
            try
            {
                var path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets",image);
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch
            {

            }
        }
        private string SaveImage(string image)
        {
            if (string.IsNullOrEmpty(image)) return "";
            var folder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            var filename = System.IO.Path.GetFileName(image);
            File.Copy(image, System.IO.Path.Combine(folder, filename), true);
            return filename;
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void AddPhoto_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter=("Изображения|*.png;*.jpg;*.jpeg");
            if (dialog.ShowDialog() == true)
            {
                selectedImage=dialog.FileName;
                ProductImage.Source = new BitmapImage(new Uri(selectedImage));
            }
        }

        private void DeletePhoto_Click(object sender, RoutedEventArgs e)
        {
            selectedImage = null;
            ProductImage.Source = null;
        }
    }
}
