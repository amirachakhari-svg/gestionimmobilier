using Microsoft.EntityFrameworkCore;
using System.Windows.Forms;

public class LocalisationsControl : UserControl
{
    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    private readonly TextBox txtAdresse = new(), txtVille = new(), txtCP = new(), txtRecherche = new();
    private int? selectedId = null;

    public LocalisationsControl()
    {
        var pnlRecherche = new Panel { Dock = DockStyle.Top, Height = 40 };
        pnlRecherche.Controls.Add(new Label { Text = "Rechercher (adresse ou ville) :", Left = 10, Top = 12, AutoSize = true });
        txtRecherche.Left = 230; txtRecherche.Top = 8; txtRecherche.Width = 250;
        txtRecherche.TextChanged += (s, e) => Charger();
        pnlRecherche.Controls.Add(txtRecherche);

        var pnlForm = new Panel { Dock = DockStyle.Top, Height = 130 };
        Champ(pnlForm, "Adresse", txtAdresse, 10, 10, 300);
        Champ(pnlForm, "Ville", txtVille, 330, 10, 160);
        Champ(pnlForm, "Code postal", txtCP, 510, 10, 100);

        Bouton(pnlForm, "Ajouter", 10, 80, (s, e) => Ajouter());
        Bouton(pnlForm, "Modifier", 120, 80, (s, e) => Modifier());
        Bouton(pnlForm, "Supprimer", 230, 80, (s, e) => Supprimer());
        Bouton(pnlForm, "Vider", 340, 80, (s, e) => Vider());

        grid.CellClick += (s, e) =>
        {
            if (e.RowIndex >= 0)
                Selectionner(Convert.ToInt32(grid.Rows[e.RowIndex].Cells["Id"].Value));
        };

        // Ordre important : le tableau d'abord, puis la recherche, puis le formulaire
        Controls.Add(grid);
        Controls.Add(pnlRecherche);
        Controls.Add(pnlForm);

        VisibleChanged += (s, e) => { if (Visible) Charger(); };
        Charger();
    }

    // ---------- Outils d'affichage ----------
    private static void Champ(Panel p, string titre, Control c, int x, int y, int largeur)
    {
        p.Controls.Add(new Label { Text = titre, Left = x, Top = y, AutoSize = true });
        c.Left = x; c.Top = y + 20; c.Width = largeur;
        p.Controls.Add(c);
    }

    private static void Bouton(Panel p, string texte, int x, int y, EventHandler action)
    {
        var b = new Button { Text = texte, Left = x, Top = y, Width = 100, Height = 30 };
        b.Click += action;
        p.Controls.Add(b);
    }

    private static void Erreur(string message)
        => MessageBox.Show(message, "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    // ---------- Accès à la base (Entity Framework) ----------
    private void Charger()
    {
        using var db = new AppDbContext();
        var q = db.Localisations.AsQueryable();

        var t = txtRecherche.Text.Trim();
        if (t != "")
            q = q.Where(l => l.Adresse.Contains(t) || l.Ville.Contains(t));

        grid.DataSource = q.OrderBy(l => l.Ville).ThenBy(l => l.Adresse)
            .Select(l => new { l.Id, l.Adresse, l.Ville, l.CodePostal, NbBiens = l.Biens.Count() })
            .ToList();

        if (grid.Columns["Id"] != null) grid.Columns["Id"]!.Visible = false;
    }

    private void Selectionner(int id)
    {
        using var db = new AppDbContext();
        var l = db.Localisations.Find(id);
        if (l == null) return;

        selectedId = l.Id;
        txtAdresse.Text = l.Adresse;
        txtVille.Text = l.Ville;
        txtCP.Text = l.CodePostal;
    }

    private bool Valider()
    {
        if (txtAdresse.Text.Trim() == "" || txtVille.Text.Trim() == "")
        {
            Erreur("L'adresse et la ville sont obligatoires.");
            return false;
        }
        return true;
    }

    // ---------- Boutons ----------
    private void Ajouter()
    {
        if (!Valider()) return;
        using var db = new AppDbContext();

        string a = txtAdresse.Text.Trim(), v = txtVille.Text.Trim();
        if (db.Localisations.Any(x => x.Adresse == a && x.Ville == v))
        {
            Erreur("Cette localisation existe déjà.");
            return;
        }

        db.Localisations.Add(new Localisation { Adresse = a, Ville = v, CodePostal = txtCP.Text.Trim() });
        db.SaveChanges();
        Vider();
        Charger();
    }

    private void Modifier()
    {
        if (selectedId == null) { Erreur("Clique d'abord sur une localisation dans le tableau."); return; }
        if (!Valider()) return;

        using var db = new AppDbContext();
        var l = db.Localisations.Find(selectedId.Value);
        if (l == null) return;

        string a = txtAdresse.Text.Trim(), v = txtVille.Text.Trim();
        if (db.Localisations.Any(x => x.Id != l.Id && x.Adresse == a && x.Ville == v))
        {
            Erreur("Une autre localisation a déjà cette adresse et cette ville.");
            return;
        }

        l.Adresse = a;
        l.Ville = v;
        l.CodePostal = txtCP.Text.Trim();
        db.SaveChanges();
        Charger();
    }

    private void Supprimer()
    {
        if (selectedId == null) { Erreur("Clique d'abord sur une localisation dans le tableau."); return; }

        using var db = new AppDbContext();

        // Sécurité : supprimer une localisation supprimerait ses biens en cascade
        if (db.Biens.Any(b => b.LocalisationId == selectedId.Value))
        {
            Erreur("Cette localisation contient des biens : supprime ou déplace d'abord ces biens.");
            return;
        }

        var r = MessageBox.Show("Supprimer cette localisation ?", "Confirmation",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (r != DialogResult.Yes) return;

        var l = db.Localisations.Find(selectedId.Value);
        if (l != null)
        {
            db.Localisations.Remove(l);
            db.SaveChanges();
        }
        Vider();
        Charger();
    }

    private void Vider()
    {
        selectedId = null;
        txtAdresse.Clear(); txtVille.Clear(); txtCP.Clear();
    }
}