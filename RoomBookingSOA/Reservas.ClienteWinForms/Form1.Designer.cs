namespace Reservas.ClienteWinForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1120, 760);
            MinimumSize = new Size(980, 680);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reservas de Salas";
            Load += Form1_Load;
            ConstruirInterfaz();
            ResumeLayout(false);
        }
    }
}
