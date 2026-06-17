using DemoVar5.Database;
using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace DemoVar5.Dialogs
{
    /// <summary>
    /// Логика взаимодействия для AddEditOrder.xaml
    /// </summary>
    public partial class AddEditOrder : Window
    {
        private Order editingOrder;
        private bool isEdit;
        public AddEditOrder()
        {
            InitializeComponent();
            isEdit = false;
            DialogTitle.Text = "Add Order";
            LoadComboBox();
        }
        public AddEditOrder(Order order)
        {
            InitializeComponent();
            editingOrder = order;
            isEdit = true;
            DialogTitle.Text = "Edit Order";
            LoadComboBox();
            LoadData();
        }
        private void LoadComboBox()
        {
            var clients = ConnectionDb.db.User.Where(x => x.roleId == 3).ToList();
            ClientCombo.ItemsSource = clients;
            var statuses = ConnectionDb.db.OrderStatus.ToList();
            StatusCombo.ItemsSource = statuses;
            var pickups = ConnectionDb.db.PickUpPoint.ToList();
            pickupPointCombo.ItemsSource = pickups;
        }
        private void LoadData()
        {
            orderNumberText.Text = editingOrder.orderNumber.ToString();
            orderDateText.SelectedDate = editingOrder.orderDate;
            deliveryDateTex.SelectedDate = editingOrder.deliveryDate;
            pickupPointCombo.SelectedItem = editingOrder.PickUpPoint1;
            ClientCombo.SelectedItem = editingOrder.User;
            codeText.Text = editingOrder.code.ToString();
            StatusCombo.SelectedItem = editingOrder.OrderStatus;

        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            

        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(orderNumberText.Text) || string.IsNullOrEmpty(codeText.Text)
                || !orderDateText.SelectedDate.HasValue || !deliveryDateTex.SelectedDate.HasValue
                || ClientCombo.SelectedItem == null || pickupPointCombo.SelectedItem == null ||
                    StatusCombo.SelectedItem == null)
            {
                MessageBox.Show("заполните все поля");
                return;
            }
            var order = isEdit ? editingOrder : new Order();
            var number = int.Parse(orderNumberText.Text);
            var check = ConnectionDb.db.Order.FirstOrDefault(x => x.orderNumber == number && (!isEdit || x.id != order.id));
            if (check != null) { MessageBox.Show("pridumayte drugoy ordernumber"); }
            ;

            order.orderNumber = int.Parse(orderNumberText.Text);
            order.orderDate = orderDateText.SelectedDate;
            order.deliveryDate = deliveryDateTex.SelectedDate;
            order.code = int.Parse(codeText.Text);
            var user = ClientCombo.SelectedItem as User;
            order.userId = user.id;
            var status = StatusCombo.SelectedItem as OrderStatus;
            order.statusId = status.id;
            var pickup = pickupPointCombo.SelectedItem as PickUpPoint;
            order.pickupPoint = pickup.id;
            if (!isEdit)
            {
                ConnectionDb.db.Order.Add(order);
            }
            ConnectionDb.db.SaveChanges();
            MessageBox.Show(isEdit ? "redact success" : "add success");
            DialogResult = true;
            Close();
        }
    }
}
