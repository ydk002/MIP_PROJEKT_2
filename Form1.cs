using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;

namespace MIP_Labor_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            // Call the refresh method to load data asynchronously
            await LoadDataAsync();
        }

        // Async method to load/refresh the grid with error handling
        private async Task LoadDataAsync()
        {
            try
            {
                // Disable controls during loading to prevent multiple clicks
                productsDataGridView.Enabled = false;
                refreshButton.Enabled = false;
                this.Cursor = Cursors.WaitCursor;

                // 'using' ensures the database connection is closed properly
                using (var context = new StoreContext())
                {
                    // Load all products from the database asynchronously
                    var productList = await context.Products.ToListAsync();

                    // Set the DataGridView's data source to the list (this runs on UI thread)
                    productsDataGridView.DataSource = productList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading data: {ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Re-enable controls
                productsDataGridView.Enabled = true;
                refreshButton.Enabled = true;
                this.Cursor = Cursors.Default;
            }
        }

        private async void refreshButton_Click(object sender, EventArgs e)
        {
            // Call the async method to refresh data
            await LoadDataAsync();
        }

        private async void addProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // Create a new product with default values
                var newProduct = new Product
                {
                    Name = "",
                    Description = "",
                    EntryDate = DateTime.Now,
                    ExpirationDate = DateTime.Now.AddMonths(1),
                    Quantity = 0
                };

                // Create a simple input form
                using (var addForm = new Form())
                {
                    addForm.Text = "Add Product";
                    addForm.Width = 400;
                    addForm.Height = 350;
                    addForm.StartPosition = FormStartPosition.CenterParent;
                    addForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                    addForm.MaximizeBox = false;
                    addForm.MinimizeBox = false;

                    // Create controls
                    var lblName = new Label { Text = "Name:", Left = 20, Top = 20, Width = 100 };
                    var txtName = new TextBox { Left = 130, Top = 20, Width = 200, MaxLength = 30 };

                    var lblDescription = new Label { Text = "Description:", Left = 20, Top = 60, Width = 100 };
                    var txtDescription = new TextBox { Left = 130, Top = 60, Width = 200, Height = 60, Multiline = true, MaxLength = 500 };

                    var lblEntryDate = new Label { Text = "Entry Date:", Left = 20, Top = 130, Width = 100 };
                    var dtpEntryDate = new DateTimePicker { Left = 130, Top = 130, Width = 200, Value = DateTime.Now };

                    var lblExpirationDate = new Label { Text = "Expiration Date:", Left = 20, Top = 170, Width = 100 };
                    var dtpExpirationDate = new DateTimePicker { Left = 130, Top = 170, Width = 200, Value = DateTime.Now.AddMonths(1) };

                    var lblQuantity = new Label { Text = "Quantity:", Left = 20, Top = 210, Width = 100 };
                    var numQuantity = new NumericUpDown { Left = 130, Top = 210, Width = 200, Maximum = 10000 };

                    var btnOk = new Button { Text = "Add", Left = 130, Top = 250, Width = 90, DialogResult = DialogResult.OK };
                    var btnCancel = new Button { Text = "Cancel", Left = 240, Top = 250, Width = 90, DialogResult = DialogResult.Cancel };

                    // Add controls to form
                    addForm.Controls.AddRange(new Control[] { 
                        lblName, txtName, lblDescription, txtDescription, 
                        lblEntryDate, dtpEntryDate, lblExpirationDate, dtpExpirationDate,
                        lblQuantity, numQuantity, btnOk, btnCancel 
                    });

                    addForm.AcceptButton = btnOk;
                    addForm.CancelButton = btnCancel;

                    // Show the dialog
                    if (addForm.ShowDialog() == DialogResult.OK)
                    {
                        // Validate input
                        if (string.IsNullOrWhiteSpace(txtName.Text))
                        {
                            MessageBox.Show("Product name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        if (dtpExpirationDate.Value <= dtpEntryDate.Value)
                        {
                            MessageBox.Show("Expiration date must be after entry date.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Prepare product data
                        newProduct.Name = txtName.Text;
                        newProduct.Description = txtDescription.Text;
                        newProduct.EntryDate = dtpEntryDate.Value;
                        newProduct.ExpirationDate = dtpExpirationDate.Value;
                        newProduct.Quantity = (int)numQuantity.Value;

                        // Show progress cursor
                        this.Cursor = Cursors.WaitCursor;

                        // Save to database asynchronously
                        using (var context = new StoreContext())
                        {
                            context.Products.Add(newProduct);
                            await context.SaveChangesAsync();
                        }

                        this.Cursor = Cursors.Default;

                        MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        // Refresh the grid asynchronously
                        await LoadDataAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(
                    $"Error adding product: {ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void sellProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if a product is selected
                if (productsDataGridView.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a product to sell.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Get the selected product
                var selectedProduct = productsDataGridView.SelectedRows[0].DataBoundItem as Product;
                if (selectedProduct == null) return;

                // Check if product has quantity available
                if (selectedProduct.Quantity <= 0)
                {
                    MessageBox.Show("This product is out of stock.", "No Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Ask for quantity to sell
                using (var sellForm = new Form())
                {
                    sellForm.Text = "Sell Product";
                    sellForm.Width = 350;
                    sellForm.Height = 180;
                    sellForm.StartPosition = FormStartPosition.CenterParent;
                    sellForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                    sellForm.MaximizeBox = false;
                    sellForm.MinimizeBox = false;

                    var lblInfo = new Label { 
                        Text = $"Product: {selectedProduct.Name}\nAvailable: {selectedProduct.Quantity}", 
                        Left = 20, 
                        Top = 20, 
                        Width = 300,
                        Height = 40
                    };

                    var lblQuantity = new Label { Text = "Quantity to sell:", Left = 20, Top = 70, Width = 100 };
                    var numQuantity = new NumericUpDown { 
                        Left = 130, 
                        Top = 70, 
                        Width = 150, 
                        Minimum = 1,
                        Maximum = selectedProduct.Quantity,
                        Value = 1
                    };

                    var btnOk = new Button { Text = "Sell", Left = 90, Top = 110, Width = 80, DialogResult = DialogResult.OK };
                    var btnCancel = new Button { Text = "Cancel", Left = 180, Top = 110, Width = 80, DialogResult = DialogResult.Cancel };

                    sellForm.Controls.AddRange(new Control[] { lblInfo, lblQuantity, numQuantity, btnOk, btnCancel });
                    sellForm.AcceptButton = btnOk;
                    sellForm.CancelButton = btnCancel;

                    if (sellForm.ShowDialog() == DialogResult.OK)
                    {
                        int quantityToSell = (int)numQuantity.Value;

                        // Confirm if selling all remaining stock
                        if (quantityToSell == selectedProduct.Quantity)
                        {
                            var confirmResult = MessageBox.Show(
                                $"This will sell all remaining stock of '{selectedProduct.Name}'.\n" +
                                "The product will be removed from the database.\n\n" +
                                "Do you want to continue?",
                                "Confirm Complete Sale",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question);

                            if (confirmResult != DialogResult.Yes)
                            {
                                return; // User cancelled the operation
                            }
                        }

                        // Show progress cursor
                        this.Cursor = Cursors.WaitCursor;

                        using (var context = new StoreContext())
                        {
                            // Find the product in the database asynchronously
                            var product = await context.Products.FindAsync(selectedProduct.Id);
                            if (product == null)
                            {
                                this.Cursor = Cursors.Default;
                                MessageBox.Show("Product not found in database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            // Update quantity
                            product.Quantity -= quantityToSell;

                            string message;
                            // Remove product if quantity is 0
                            if (product.Quantity == 0)
                            {
                                context.Products.Remove(product);
                                message = $"Successfully sold {quantityToSell} unit(s)!\n\n" +
                                         $"'{product.Name}' has been removed from inventory (stock depleted).";
                            }
                            else
                            {
                                message = $"Successfully sold {quantityToSell} unit(s)!\n\n" +
                                         $"Remaining stock: {product.Quantity}";
                            }

                            await context.SaveChangesAsync();

                            this.Cursor = Cursors.Default;

                            MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            
                            // Refresh the grid asynchronously
                            await LoadDataAsync();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(
                    $"Error selling product: {ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void searchProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // Create a search dialog
                using (var searchForm = new Form())
                {
                    searchForm.Text = "Search Product";
                    searchForm.Width = 400;
                    searchForm.Height = 180;
                    searchForm.StartPosition = FormStartPosition.CenterParent;
                    searchForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                    searchForm.MaximizeBox = false;
                    searchForm.MinimizeBox = false;

                    var lblSearch = new Label { Text = "Search by name:", Left = 20, Top = 20, Width = 100 };
                    var txtSearch = new TextBox { Left = 130, Top = 20, Width = 200 };

                    var lblOption = new Label { Text = "Search type:", Left = 20, Top = 60, Width = 100 };
                    var cmbSearchType = new ComboBox { 
                        Left = 130, 
                        Top = 60, 
                        Width = 200,
                        DropDownStyle = ComboBoxStyle.DropDownList
                    };
                    cmbSearchType.Items.AddRange(new object[] { "Contains", "Starts with", "Exact match" });
                    cmbSearchType.SelectedIndex = 0;

                    var btnSearch = new Button { Text = "Search", Left = 130, Top = 100, Width = 90, DialogResult = DialogResult.OK };
                    var btnShowAll = new Button { Text = "Show All", Left = 240, Top = 100, Width = 90, DialogResult = DialogResult.Retry };

                    searchForm.Controls.AddRange(new Control[] { lblSearch, txtSearch, lblOption, cmbSearchType, btnSearch, btnShowAll });
                    searchForm.AcceptButton = btnSearch;

                    var result = searchForm.ShowDialog();

                    if (result == DialogResult.OK || result == DialogResult.Retry)
                    {
                        // Show progress cursor
                        this.Cursor = Cursors.WaitCursor;

                        using (var context = new StoreContext())
                        {
                            IQueryable<Product> query = context.Products;

                            // Apply search filter only if searching (not showing all)
                            if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(txtSearch.Text))
                            {
                                string searchTerm = txtSearch.Text.Trim();

                                switch (cmbSearchType.SelectedIndex)
                                {
                                    case 0: // Contains
                                        query = query.Where(p => p.Name.Contains(searchTerm));
                                        break;
                                    case 1: // Starts with
                                        query = query.Where(p => p.Name.StartsWith(searchTerm));
                                        break;
                                    case 2: // Exact match
                                        query = query.Where(p => p.Name == searchTerm);
                                        break;
                                }
                            }

                            // Execute query asynchronously
                            var results = await query.ToListAsync();
                            productsDataGridView.DataSource = results;

                            this.Cursor = Cursors.Default;

                            if (results.Count == 0 && result == DialogResult.OK)
                            {
                                MessageBox.Show("No products found matching your search.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(
                    $"Error searching products: {ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
