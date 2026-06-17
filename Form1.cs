using AnimalsDb.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AnimalsDb
{
    public partial class Form1 : Form
    {
        private int selectedAnimalId = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadTypes();
            LoadAnimals();
            LoadAnimalTypes();
        }
        private void LoadTypes()
        {
            using (var db = new MyDbContext())
            {
                cmbType.DataSource = db.AnimalTypes.ToList();
                cmbType.DisplayMember = "Name";
                cmbType.ValueMember = "Id";
            }
        }
        private void LoadAnimals()
        {
            using (var db = new MyDbContext())
            {
                dataGridView1.DataSource = db.Animals.Select(a => new {a.Id, a.Name,a.Description,a.Price, a.Age, Type = a.AnimalType.Name}).ToList();
            }
        }
        private void LoadAnimalTypes()
        {
            using (var db = new MyDbContext())
            {
                dataGridView2.DataSource = db.AnimalTypes.Select(t => new { t.Id, t.Name}) .ToList();
            }
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtname.Text))
                {
                    MessageBox.Show("Enter animal name!");
                    return;
                }
                using (var db = new MyDbContext())
                {
                    Animals animal = new Animals();
                    animal.Name = txtname.Text;
                    animal.Description = txtDescription.Text;
                    animal.Price = nudprice.Value;
                    animal.Age = (int)nudage.Value;
                    animal.AnimalTypeId = (int)cmbType.SelectedValue;
                    db.Animals.Add(animal);
                    db.SaveChanges();
                }
                LoadAnimals();
                MessageBox.Show("Animal added successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                selectedAnimalId = Convert.ToInt32(row.Cells["Id"].Value);
                txtname.Text =row.Cells["Name"].Value.ToString();
                txtDescription.Text = row.Cells["Description"].Value.ToString();
                nudprice.Value =Convert.ToDecimal(row.Cells["Price"].Value);
                nudage.Value = Convert.ToInt32(row.Cells["Age"].Value);
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedAnimalId == 0)
                {
                    MessageBox.Show("Select animal first!");
                    return;
                }
                using (var db = new MyDbContext())
                {
                    Animals animal = db.Animals.Find(selectedAnimalId);
                    if (animal != null)
                    {
                        animal.Name = txtname.Text;
                        animal.Description = txtDescription.Text;
                        animal.Price = nudprice.Value;
                        animal.Age = (int)nudage.Value;
                        animal.AnimalTypeId = (int)cmbType.SelectedValue;
                        db.SaveChanges();
                    }
                }
                LoadAnimals();
                MessageBox.Show("Animal updated!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedAnimalId == 0)
                {
                    MessageBox.Show("Select animal first!");
                    return;
                }
                using (var db = new MyDbContext())
                {
                    Animals animal = db.Animals.Find(selectedAnimalId);
                    if (animal != null)
                    {
                        db.Animals.Remove(animal);

                        db.SaveChanges();
                    }
                }
                LoadAnimals();
                MessageBox.Show("Animal deleted!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
    
    
}
