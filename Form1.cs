using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ConsoleApp1
{
    public partial class Econtact : Form
    {
        private static readonly string ConnectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

        public Econtact()
        {
            InitializeComponent();
        }

        private void Econtact_Load(object sender, EventArgs e)
        {
            EnsureDatabaseExists();
            EnsureContactsTable();
            LoadContacts();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (!TryReadContactId(out int contactId) || !ValidateContactFields())
            {
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand(
                    "INSERT INTO Contacts (ContactId, ContactName, ContactNumber, Gender, Address) VALUES (@ContactId, @ContactName, @ContactNumber, @Gender, @Address)",
                    connection))
                {
                    command.Parameters.AddWithValue("@ContactId", contactId);
                    AddContactParameters(command);

                    connection.Open();
                    command.ExecuteNonQuery();
                }

                MessageBox.Show("Contact added successfully.");
                ClearFields();
                LoadContacts();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("This Contact Id already exists. Please use a different Contact Id.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding contact: " + ex.Message);
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (!TryReadContactId(out int contactId) || !ValidateContactFields())
            {
                return;
            }

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand(
                "UPDATE Contacts SET ContactName = @ContactName, ContactNumber = @ContactNumber, Gender = @Gender, Address = @Address WHERE ContactId = @ContactId",
                connection))
            {
                command.Parameters.AddWithValue("@ContactId", contactId);
                AddContactParameters(command);

                connection.Open();
                int rowsUpdated = command.ExecuteNonQuery();
                MessageBox.Show(rowsUpdated > 0 ? "Contact updated successfully." : "Contact Id was not found.");
            }

            ClearFields();
            LoadContacts();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (!TryReadContactId(out int contactId))
            {
                return;
            }

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("DELETE FROM Contacts WHERE ContactId = @ContactId", connection))
            {
                command.Parameters.AddWithValue("@ContactId", contactId);

                connection.Open();
                int rowsDeleted = command.ExecuteNonQuery();
                MessageBox.Show(rowsDeleted > 0 ? "Contact deleted successfully." : "Contact Id was not found.");
            }

            ClearFields();
            LoadContacts();
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dataGridContacts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dataGridContacts.Rows[e.RowIndex];
            textContactId.Text = row.Cells["ContactId"].Value?.ToString();
            textContactName.Text = row.Cells["ContactName"].Value?.ToString();
            textContactNumber.Text = row.Cells["ContactNumber"].Value?.ToString();
            comboBoxGender.Text = row.Cells["Gender"].Value?.ToString();
            textAddress.Text = row.Cells["Address"].Value?.ToString();
        }

        private static void EnsureDatabaseExists()
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(ConnectionString);
            string databaseName = builder.InitialCatalog;
            builder.InitialCatalog = "master";

            using (SqlConnection connection = new SqlConnection(builder.ConnectionString))
            using (SqlCommand command = new SqlCommand(
                @"IF DB_ID(@DatabaseName) IS NULL
                BEGIN
                    DECLARE @Sql NVARCHAR(MAX) = N'CREATE DATABASE ' + QUOTENAME(@DatabaseName);
                    EXEC(@Sql);
                END",
                connection))
            {
                command.Parameters.AddWithValue("@DatabaseName", databaseName);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private static void EnsureContactsTable()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand(
                @"IF OBJECT_ID(N'dbo.Contacts', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Contacts (
                        ContactId INT NOT NULL PRIMARY KEY,
                        ContactName NVARCHAR(100) NOT NULL,
                        ContactNumber NVARCHAR(20) NOT NULL,
                        Gender NVARCHAR(20) NOT NULL,
                        Address NVARCHAR(250) NOT NULL
                    )
                END",
                connection))
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private void LoadContacts()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlDataAdapter adapter = new SqlDataAdapter(
                "SELECT ContactId, ContactName, ContactNumber, Gender, Address FROM dbo.Contacts ORDER BY ContactId",
                connection))
            {
                DataTable contacts = new DataTable();
                adapter.Fill(contacts);
                dataGridContacts.DataSource = contacts;
            }
        }

        private bool TryReadContactId(out int contactId)
        {
            if (!int.TryParse(textContactId.Text.Trim(), out contactId))
            {
                MessageBox.Show("Please enter a valid numeric Contact Id.");
                textContactId.Focus();
                return false;
            }

            return true;
        }

        private bool ValidateContactFields()
        {
            string contactNumber = textContactNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(textContactName.Text))
            {
                MessageBox.Show("Please enter Contact Name.");
                textContactName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(contactNumber))
            {
                MessageBox.Show("Please enter Contact Number.");
                textContactNumber.Focus();
                return false;
            }

            if (!long.TryParse(contactNumber, out _))
            {
                MessageBox.Show("Please enter a valid numeric Contact Number.");
                textContactNumber.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(comboBoxGender.Text))
            {
                MessageBox.Show("Please select Gender.");
                comboBoxGender.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textAddress.Text))
            {
                MessageBox.Show("Please enter Address.");
                textAddress.Focus();
                return false;
            }

            return true;
        }

        private void AddContactParameters(SqlCommand command)
        {
            command.Parameters.AddWithValue("@ContactName", textContactName.Text.Trim());
            command.Parameters.AddWithValue("@ContactNumber", textContactNumber.Text.Trim());
            command.Parameters.AddWithValue("@Gender", comboBoxGender.Text.Trim());
            command.Parameters.AddWithValue("@Address", textAddress.Text.Trim());
        }

        private void ClearFields()
        {
            textContactId.Clear();
            textContactName.Clear();
            textContactNumber.Clear();
            comboBoxGender.SelectedIndex = -1;
            textAddress.Clear();
            textContactId.Focus();
        }
    }
}
