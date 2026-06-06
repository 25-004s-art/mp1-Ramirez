using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using System.Xml.Linq;
using static shopping.MainWindow;

namespace shopping
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<shoppingSystem> shopping { get; }

        public List<shoppingSystem> shopping2 { get; }


        public class shoppingSystem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public double Price { get; set; }


        }

        public MainWindow()
        {
            InitializeComponent();
            //initialize data
            shopping = new List<shoppingSystem>
            {
            };
            shopping2 = new List<shoppingSystem>
            { };

            this.DataContext = this;
        }



        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtID.Text != "" && txtName.Text != "" && txtDescription.Text != "" && txtPrice.Text != "")
                {
                    shopping.Add(new shoppingSystem
                    {
                        Id = int.Parse(txtID.Text),
                        Name = txtName.Text,
                        Description= txtDescription.Text,
                        Price = double.Parse(txtPrice.Text),
                    });


                    myDataGrid.Items.Refresh();

                    //empty textboxes after adding
                    txtID.Text = "";
                    txtName.Text = "";
                    txtDescription.Text = "";
                    txtPrice.Text = "";

                }
                else
                {
                    MessageBox.Show("Please fill in all fields correctly.");
                }
            }
            catch
            {
                MessageBox.Show("Error. Please Try Again!");
            }

            txtID.Clear();
            txtName.Clear();
            txtDescription.Clear();
            txtPrice.Clear();
            this.DataContext = this;
        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            shoppingSystem selected = myDataGrid.SelectedItem as shoppingSystem;
            shoppingSystem selected2 = myDataGrid2.SelectedItem as shoppingSystem;

            if (selected != null)
            {
                shopping.Remove(selected);
                myDataGrid.Items.Refresh();
                MessageBox.Show("Successfully removed!");
            }
            else if (selected2 != null)
            {
                shopping2.Remove(selected2);
                myDataGrid2.Items.Refresh();
                MessageBox.Show("Successfully removed!");
            }
            else
            {
                MessageBox.Show("Please select an employee to remove.");
            }
            this.DataContext = this;

        }


        private void AddToCartButton_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                //selecting an item to be added to cart
                shoppingSystem selected2 = myDataGrid.SelectedItem as shoppingSystem;

                if (selected2 != null)
                {
                    shopping2.Add(selected2);
                    myDataGrid2.Items.Refresh();
                    myDataGrid.Items.Refresh();
                    MessageBox.Show("Added to cart successfully!");
                }
                else 
                {
                    MessageBox.Show("Please select an item to add on your cart.");
                }
                this.DataContext = this;



                txtID.Clear();
                txtName.Clear();
                txtDescription.Clear();
                txtPrice.Clear();
                this.DataContext = this;

            }
            catch
            {
                MessageBox.Show("Error. Please Try Again!");
            }

            this.DataContext = this;
        }

        private void RemoveFromCartButton_Click(object sender, RoutedEventArgs e)
        {
            shoppingSystem selected2 = myDataGrid2.SelectedItem as shoppingSystem;

            if (selected2 != null)
            {
                shopping2.Remove(selected2);
                myDataGrid2.Items.Refresh();
                MessageBox.Show("Successfully removed!");
            }
            else
            {
                MessageBox.Show("Please select an item to remove from your cart.");
            }
            this.DataContext = this;
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            txtID.Clear();
            txtName.Clear();
            txtDescription.Clear();
            txtPrice.Clear();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string keyword = txtSearch.Text.ToLower();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                myDataGrid.ItemsSource = shopping;
                return;
            }

            List<shoppingSystem> searchResult = new List<shoppingSystem>();
            //Linear Search
           
            foreach (shoppingSystem search in shopping)
            {
                if (search.Name.ToLower().Contains(keyword) ||
                    search.Id.ToString().Contains(keyword) ||
                    search.Description.ToLower().Contains(keyword) ||
                    search.Price.ToString().Contains(keyword))

                {
                searchResult.Add(search); 
                }
                
            }
            myDataGrid.ItemsSource = searchResult;
       
        }


        private void SortBy_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SortBy.SelectedItem == null)
                return;

            string selectedSort = (SortBy.SelectedItem as ComboBoxItem).Content.ToString();

            List<shoppingSystem> sortedList;

            switch(selectedSort) 
            {
                case "Name: A-Z":
                    sortedList = shopping
                        .OrderBy(x => x.Name)
                        .ToList();
                    break;

                case "Name: Z-A":
                    sortedList = shopping
                        .OrderByDescending(x => x.Name)
                        .ToList();
                    break;

                case "Price: Low - High":
                    sortedList = shopping
                        .OrderBy(x => x.Price)
                        .ToList();
                    break;

                case "Price: High - Low":
                    sortedList = shopping
                        .OrderByDescending(x => x.Price)
                        .ToList();
                    break;

                case "ID Ascending":
                    sortedList = shopping
                        .OrderBy(x => x.Id)
                        .ToList();
                    break;

                case "ID Descending":
                    sortedList = shopping
                        .OrderByDescending(x => x.Id)
                        .ToList();
                    break;

                default:
                    sortedList = shopping;
                    break;
            }

                myDataGrid.ItemsSource = sortedList;
                myDataGrid.Items.Refresh();


        }
    }
}



