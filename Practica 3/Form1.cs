using System.Windows.Forms;
using System.Xml;

namespace Practica_3
{
    public partial class Form1 : Form
    {
        bool save = false;
        string path = "";
        int Contador_palabras = 0;
        string texto = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                if (File.Exists(openFileDialog1.FileName))
                {
                    rtb_texto.Text = File.ReadAllText(openFileDialog1.FileName);
                }
            }
        }

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtb_texto.Clear();
            path = "";
            save = false;
        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (save == false)
            {
                Guardar();
                save = true;
            }
            else
            {
                using (StreamWriter archivo = new StreamWriter(path))
                {
                    archivo.Write(rtb_texto.Text);
                }
            }
        }

        private void Guardar()
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                path = saveFileDialog1.FileName;
                using (StreamWriter archivo = new StreamWriter(path))
                {
                    archivo.Write(rtb_texto.Text);

                }

            }
        }

        private void guardarCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Archivos de texto|*.txt";
            saveFileDialog.Title = "Guardar archivo de texto";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            { // Guardar el texto en la ruta seleccionada
                File.WriteAllText(saveFileDialog.FileName, rtb_texto.Text);
                // Crear archivo XML en la misma carpeta
                guardarConfiguracionToolStripMenuItem_Click(saveFileDialog.FileName);

            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                rtb_texto.ForeColor = colorDialog1.Color;
            }
        }

        private void fuenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                rtb_texto.Font = fontDialog1.Font;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void cargarConfiguracionToolStripMenuItem_Click(String rutaTexto)
        {
            string rutaXML = Path.ChangeExtension(rutaTexto, ".xml"); 
            
            if (File.Exists(rutaXML)) { 
                XmlDocument doc = new XmlDocument(); 
                doc.Load(rutaXML); 
                string fuente = doc.SelectSingleNode("//Fuente").InnerText; 
                float tamaño = float.Parse(doc.SelectSingleNode("//Tamaño").InnerText); 
                FontStyle estilo = (FontStyle)Enum.Parse(typeof(FontStyle), doc.SelectSingleNode("//Estilo").InnerText); 
                int colorArgb = int.Parse(doc.SelectSingleNode("//Color").InnerText); 
                rtb_texto.Font = new Font(fuente, tamaño, estilo); 
                rtb_texto.ForeColor = Color.FromArgb(colorArgb); }
        }

        private void guardarConfiguracionToolStripMenuItem_Click(String rutaTexto)
        {
            string rutaXML = Path.ChangeExtension(rutaTexto, ".xml"); 
            using (XmlWriter writer = XmlWriter.Create(rutaXML)) { writer.WriteStartDocument(); 
                
                writer.WriteStartElement("ConfiguracionTexto"); 
                writer.WriteElementString("Fuente", rtb_texto.Font.FontFamily.Name); 
                writer.WriteElementString("Tamaño", rtb_texto.Font.Size.ToString()); 
                writer.WriteElementString("Color", rtb_texto.ForeColor.ToArgb().ToString()); 

                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
        }
    }
}
