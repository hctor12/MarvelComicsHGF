using MarvelComicsHGF.Models;
using MarvelComicsHGF.Services;

namespace TestingNugetComics
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            this.lstComics.Items.Clear();
            string query = this.txtBuscar.Text;
            ServiceComics service = new ServiceComics();
            ComicsList data = await service.GetComicsAsync(query);
            foreach (Comic c in data.Comics)
            {
                this.lstComics.Items.Add(c.Titulo);
            }
        }
    }
}
