using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace PharmacySystem
{
    public partial class Form1 : Form
    {
        // Connection String - Update Data Source if needed
        string connectionString = "Data Source=.;Initial Catalog=PharmacyDB;Integrated Security=True";
        string selectedImagePath = "";
        int selectedMedicineId = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // READ: Load Data into DataGridView
        private void LoadData()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Medicines", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvMedicines.DataSource = dt;
            }
        }

        // CREATE: Add Button Logic
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            string name = txtMedicineName.Text;
            string category = txtCategory.Text;
            decimal price = decimal.Parse(txtPrice.Text);
            int quantity = int.Parse(txtQuantity.Text);

            // Duplicate Check
            if (IsDuplicate(name, 0))
            {
                MessageBox.Show("Medicine already exists!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Save Image
            string savePath = SaveImage();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Medicines (MedicineName, Category, Price, Quantity, ImagePath) VALUES (@Name, @Category, @Price, @Quantity, @Image)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Category", category);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                if (string.IsNullOrEmpty(savePath))
                     cmd.Parameters.AddWithValue("@Image", DBNull.Value);
                else
                     cmd.Parameters.AddWithValue("@Image", savePath);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            MessageBox.Show("Medicine Added Successfully!");
            LoadData();
            ResetFields();
        }

        // UPDATE: Update Button Logic
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedMedicineId == 0)
            {
                MessageBox.Show("Please select a medicine to update.");
                return;
            }

            if (!ValidateInputs()) return;

            // Duplicate Check (exclude current ID)
            if (IsDuplicate(txtMedicineName.Text, selectedMedicineId))
            {
                 MessageBox.Show("Medicine name already exists!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                 return;
            }

            string savePath = SaveImage(); 

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE Medicines SET MedicineName=@Name, Category=@Category, Price=@Price, Quantity=@Quantity, ImagePath=@Image WHERE ID=@ID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", txtMedicineName.Text);
                cmd.Parameters.AddWithValue("@Category", txtCategory.Text);
                cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@Quantity", int.Parse(txtQuantity.Text));
                 if (string.IsNullOrEmpty(savePath))
                     cmd.Parameters.AddWithValue("@Image", DBNull.Value);
                else
                     cmd.Parameters.AddWithValue("@Image", savePath);
                cmd.Parameters.AddWithValue("@ID", selectedMedicineId);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            MessageBox.Show("Medicine Updated Successfully!");
            LoadData();
            ResetFields();
        }

        // DELETE: Delete Button Logic
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedMedicineId == 0)
            {
                MessageBox.Show("Please select a medicine to delete.");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this medicine?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Medicines WHERE ID=@ID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ID", selectedMedicineId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                MessageBox.Show("Medicine Deleted Successfully!");
                LoadData();
                ResetFields();
            }
        }

        // RESET: Clear Fields
        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetFields();
        }

        private void ResetFields()
        {
            txtMedicineName.Clear();
            txtCategory.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            picMedicine.Image = null;
            selectedMedicineId = 0;
            selectedImagePath = "";
        }

        // SEARCH: Filter logic
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            (dgvMedicines.DataSource as DataTable).DefaultView.RowFilter = string.Format("MedicineName LIKE '%{0}%' OR Category LIKE '%{0}%'", txtSearch.Text);
        }

        // UPLOAD IMAGE
        private void btnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = ofd.FileName;
                picMedicine.Image = Image.FromFile(selectedImagePath);
            }
        }

        // DataGridView Selection
        private void dgvMedicines_CellClick(object sender, DataGridViewCellEventArgs e)
        {
             if (e.RowIndex >= 0 && e.RowIndex < dgvMedicines.Rows.Count - 1) // Check for valid row
            {
                DataGridViewRow row = dgvMedicines.Rows[e.RowIndex];
                
                // Ensure the cell value is not null before converting
                if(row.Cells["ID"].Value != DBNull.Value)
                {
                    selectedMedicineId = Convert.ToInt32(row.Cells["ID"].Value);
                    txtMedicineName.Text = row.Cells["MedicineName"].Value.ToString();
                    txtCategory.Text = row.Cells["Category"].Value.ToString();
                    txtPrice.Text = row.Cells["Price"].Value.ToString();
                    txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
                    
                    if (row.Cells["ImagePath"].Value != DBNull.Value)
                    {
                         string imagePath = row.Cells["ImagePath"].Value.ToString();
                        if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                        {
                            picMedicine.Image = Image.FromFile(imagePath);
                            selectedImagePath = imagePath;
                        }
                        else
                        {
                            picMedicine.Image = null;
                            selectedImagePath = "";
                        }
                    }
                     else
                    {
                        picMedicine.Image = null;
                        selectedImagePath = "";
                    }
                }
            }
        }

        // VALIDATION
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtMedicineName.Text) ||
                string.IsNullOrWhiteSpace(txtCategory.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Please fill all fields.");
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out _))
            {
                MessageBox.Show("Invalid Price.");
                return false;
            }

            if (!int.TryParse(txtQuantity.Text, out _))
            {
                MessageBox.Show("Invalid Quantity.");
                return false;
            }

            return true;
        }

        // DUPLICATE CHECK
        private bool IsDuplicate(string name, int excludeId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Medicines WHERE MedicineName = @Name AND ID != @ID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@ID", excludeId);
                con.Open();
                int count = (int)cmd.ExecuteScalar();
                con.Close();
                return count > 0;
            }
        }

        // SAVE IMAGE HELPER
        private string SaveImage()
        {
            if (string.IsNullOrEmpty(selectedImagePath)) return "";

            // If the image is already in the app folder, just return it
            if (selectedImagePath.Contains(Application.StartupPath)) return selectedImagePath;
            
            try 
            {
                string folderPath = Path.Combine(Application.StartupPath, "Images");
                if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(selectedImagePath);
                string destPath = Path.Combine(folderPath, fileName);
                
                File.Copy(selectedImagePath, destPath, true);
                return destPath;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving image: " + ex.Message);
                return "";
            }
        }
    }
}
