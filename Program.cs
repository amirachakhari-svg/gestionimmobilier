using Microsoft.EntityFrameworkCore;
using System.Windows.Forms;

Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
Application.ThreadException += (s, e) =>
    MessageBox.Show("Une erreur est survenue : " + e.Exception.Message,
        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);

try
{
    using var db = new AppDbContext();
    db.Database.Migrate(); // crée ou met à jour la base si besoin
}
catch (Exception ex)
{
    MessageBox.Show("Impossible d'ouvrir la base de données : " + ex.Message,
        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
    return;
}

ApplicationConfiguration.Initialize();
Application.Run(new MainForm());