module ContactManager.UI.ContactDialog

open System
open System.Drawing
open System.Windows.Forms
open ContactManager.Domain


let showDialog (existingContact: Contact option) : ContactInput option =

    // Colors
    let navy = Color.FromArgb(23, 43, 66)
    let bg = Color.FromArgb(241, 245, 249)
    let ink = Color.FromArgb(30, 41, 59)
    let muted = Color.FromArgb(100, 116, 139)
    let blue = Color.FromArgb(37, 99, 235)

    // Dialog mode
    let dialogTitle, description, buttonText =
        match existingContact with
        | Some _ ->
            "Edit Contact",
            "Update contact information.",
            "Save Changes"
        | None ->
            "Add Contact",
            "Create a new contact.",
            "Add Contact"

    // Window
    use dialog = new Form(
        Text = dialogTitle,
        ClientSize = Size(460, 420),
        StartPosition = FormStartPosition.CenterScreen,
        FormBorderStyle = FormBorderStyle.FixedDialog,
        MaximizeBox = false,
        MinimizeBox = false,
        ShowInTaskbar = false,
        BackColor = bg,
        Font = new Font("Segoe UI", 11.0f)
    )

    // Main layout
    let layout = new TableLayoutPanel(
        Dock = DockStyle.Fill,
        ColumnCount = 2,
        RowCount = 9,
        Padding = Padding(25)
    )

    for _ in 1 .. 2 do
        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 50.0f)
        ) |> ignore

    for height in [
        45.0f
        35.0f
        30.0f
        40.0f
        30.0f
        40.0f
        30.0f
        40.0f
    ] do
        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, height)
        ) |> ignore

    layout.RowStyles.Add(
        new RowStyle(SizeType.Percent, 100.0f)
    ) |> ignore

    // Header
    let title = new Label(
        Text = dialogTitle,
        Dock = DockStyle.Fill,
        Font = new Font("Segoe UI", 23.0f, FontStyle.Bold),
        ForeColor = navy
    )

    let subtitle = new Label(
        Text = description,
        Dock = DockStyle.Fill,
        ForeColor = muted
    )

    // Helper functions
    let createLabel (text: string) =
        new Label(
            Text = text,
            Dock = DockStyle.Fill,
            ForeColor = ink,
            Font = new Font("Segoe UI", 10.0f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        )

    let createInput (placeholder: string) =
        new TextBox(
            Dock = DockStyle.Fill,
            PlaceholderText = placeholder,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 12.0f),
            BackColor = Color.White,
            ForeColor = ink
        )

    let createButton (text: string) (back: Color) (fore: Color) =
        let button = new Button(
            Text = text,
            Dock = DockStyle.Fill,
            BackColor = back,
            ForeColor = fore,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Margin = Padding(4, 10, 4, 4),
            Font = new Font("Segoe UI", 11.0f, FontStyle.Bold),
            UseVisualStyleBackColor = false
        )

        button.FlatAppearance.BorderSize <- 0
        button

    // Labels
    let nameLabel = createLabel "Full Name"
    let phoneLabel = createLabel "Phone Number"
    let emailLabel = createLabel "Email Address"

    // Inputs
    let nameInput = createInput "Enter full name"
    let phoneInput = createInput "Enter phone number"
    let emailInput = createInput "Enter email address"

    // Load existing data in Edit mode
    match existingContact with
    | Some contact ->
        nameInput.Text <- contact.Name
        phoneInput.Text <- contact.Phone
        emailInput.Text <- contact.Email
    | None -> ()

    // Buttons
    let saveButton =
        createButton buttonText blue Color.White

    let cancelButton =
        createButton
            "Cancel"
            (Color.FromArgb(226, 232, 240))
            ink

    // Dialog result
    let mutable result: ContactInput option = None

    // Save event
    saveButton.Click.Add(fun _ ->

        let input: ContactInput = {
            Name = nameInput.Text.Trim()
            Phone = phoneInput.Text.Trim()
            Email = emailInput.Text.Trim()
        }

        match Validation.validateContactInput input with
        | Error message ->

            MessageBox.Show(
                dialog,
                message,
                "Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            ) |> ignore

        | Ok validInput ->
            result <- Some validInput
            dialog.DialogResult <- DialogResult.OK
    )

    // Cancel event
    cancelButton.DialogResult <- DialogResult.Cancel

    dialog.AcceptButton <- saveButton
    dialog.CancelButton <- cancelButton

    // Add controls to layout
    let addFullWidth (control: Control) row =
        layout.Controls.Add(control, 0, row)
        layout.SetColumnSpan(control, 2)

    addFullWidth title 0
    addFullWidth subtitle 1

    addFullWidth nameLabel 2
    addFullWidth nameInput 3

    addFullWidth phoneLabel 4
    addFullWidth phoneInput 5

    addFullWidth emailLabel 6
    addFullWidth emailInput 7

    layout.Controls.Add(cancelButton, 0, 8)
    layout.Controls.Add(saveButton, 1, 8)

    dialog.Controls.Add(layout)

    dialog.Shown.Add(fun _ ->
        nameInput.Focus() |> ignore
    )

    // Show dialog and return result
    if dialog.ShowDialog() = DialogResult.OK then
        result
    else
        None