using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Throwing_Custome_Exception
{
    public partial class frmAddProduct : Form
    {
        private string _ProductName, _Category, _MfgDate, _ExpDate, _Description;
        private int _Quantity;
        private double _SellPrice;

        private BindingList<ProductClass> showProductList;
        public frmAddProduct()
        {
            InitializeComponent();
            showProductList = new BindingList<ProductClass>();
        }
        public class NumberFormatException : Exception
        {
            public NumberFormatException(string message) : base(message) { }
        }

        public class StringFormatException : Exception
        {
            public StringFormatException(string message) : base(message) { }
        }
        public class CurrencyFormatException : Exception
        {
            public CurrencyFormatException(string message) : base(message) { }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            try
            {
                _ProductName = Product_Name(txtProductName.Text);
                _Category = Category(cbCategory.Text);
                _MfgDate = dtPickerMfgDate.Value.ToString("yyyy-MM-dd");
                _ExpDate = dtPickerExpDate.Value.ToString("yyyy-MM-dd");
                _Description = richTxtDescription.Text;
                _Quantity = Quantity(txtQuantity.Text);
                _SellPrice = SellingPrice(txtSellPrice.Text);

                showProductList.Add(new ProductClass(_ProductName, _Category, _MfgDate,_ExpDate, _SellPrice, _Quantity, _Description));

                gridViewProductList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                gridViewProductList.DataSource = showProductList;
            }
            catch (StringFormatException ex)
            {
                MessageBox.Show(ex.Message, "String Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (NumberFormatException ex)
            {
                MessageBox.Show(ex.Message, "Number Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (CurrencyFormatException ex)
            {
                MessageBox.Show(ex.Message, "Currency Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Console.WriteLine("Add Product process executed.");
            }
        }
       

        private void frmAddProduct_Load_1(object sender, EventArgs e)
        {
            {
                string[] ListOfProductCategory =
            {
                "Beverages", "Bread/Bakery", "Canned/Jarred Goods",
                "Dairy", "Frozen Goods", "Meat",
                "Personal Care", "Other"
            };

                foreach (string category in ListOfProductCategory)
                {
                    cbCategory.Items.Add(category);
                }
            }
        }
         private string Category(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new StringFormatException("Category Name cannot be blank.");
            return input;
        }
      
        private string Product_Name(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new StringFormatException("Product Name field cannot be blank.");
            return input;
        }
        private int Quantity(string input)
        {
            if (!int.TryParse(input, out int result))
                throw new NumberFormatException("Quantity must be a number.");
            return result;
        }

        private double SellingPrice(string input)
        {
            if (!double.TryParse(input, out double result))
                throw new CurrencyFormatException("Please enter a valid currency amount for Selling Price.");
            return result;
        }
      }
   }

