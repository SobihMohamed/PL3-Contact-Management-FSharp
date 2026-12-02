module ContactManager.UI.MainForm

open System.Drawing
open System.Windows.Forms

let createMainForm () : Form =
    // TODO (Task 7 - feature/ui-main-form):
    // Build DataGridView, Search bar, Add/Edit/Delete buttons, and wire all Services + JsonStorage
    let form =
        new Form(
            Text = "Contact Management System (PL3 - F#)",
            Width = 800,
            Height = 500,
            StartPosition = FormStartPosition.CenterScreen
        )

    let label =
        new Label(
            Text = "Starter Repo Ready! Pick your task branch and start coding.",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 13.0f, FontStyle.Bold)
        )

    form.Controls.Add(label)
    form