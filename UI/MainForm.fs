module ContactManager.UI.MainForm

open System
open System.Drawing
open System.Windows.Forms
open ContactManager.Domain
open ContactManager.Infrastructure
open ContactManager.Services.AddDeleteService
open ContactManager.Services.UpdateService
open ContactManager.Services.SearchService
open ContactManager.UI.ContactDialog

let createMainForm () : Form =
    let mutable contacts: ContactStore = Map.empty
    let dataFile = "contacts.json"
    let navy = Color.FromArgb(23, 43, 66)
    let bg = Color.FromArgb(241, 245, 249)
    let ink = Color.FromArgb(30, 41, 59)
    let muted = Color.FromArgb(100, 116, 139)
    let blue = Color.FromArgb(37, 99, 235)
    let paleBlue = Color.FromArgb(219, 234, 254)
    let red = Color.FromArgb(220, 38, 38)
    let paleRed = Color.FromArgb(254, 226, 226)
    let white = Color.White

    let label (text: string) (size: float32) (color: Color) (style: FontStyle) =
        new Label(Text = text, Dock = DockStyle.Fill, ForeColor = color,
                  Font = new Font("Segoe UI", size, style),
                  TextAlign = ContentAlignment.MiddleLeft, Margin = Padding(0))

    let button (text: string) (back: Color) (fore: Color) =
        let b = new Button(Text = text, Dock = DockStyle.Fill, BackColor = back,
                           ForeColor = fore, FlatStyle = FlatStyle.Flat,
                           Font = new Font("Segoe UI", 10.0f, FontStyle.Bold),
                           Cursor = Cursors.Hand, Margin = Padding(4),
                           UseVisualStyleBackColor = false)
        b.FlatAppearance.BorderSize <- 0
        b

    let table cols rows =
        new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = cols,
                             RowCount = rows, Margin = Padding(0))
    let col (t: TableLayoutPanel) kind size =
        t.ColumnStyles.Add(new ColumnStyle(kind, size)) |> ignore
    let row (t: TableLayoutPanel) kind size =
        t.RowStyles.Add(new RowStyle(kind, size)) |> ignore
    let abs = SizeType.Absolute
    let pct = SizeType.Percent

    let form = new Form(Text = "Contact Management System (PL3 - F#)",
                        ClientSize = Size(1120, 700), MinimumSize = Size(900, 580),
                        StartPosition = FormStartPosition.CenterScreen,
                        BackColor = bg, Font = new Font("Segoe UI", 10.0f))
    let root = table 2 1
    col root abs 210.0f
    col root pct 100.0f
    row root pct 100.0f

    // Sidebar
    let sidebar = table 1 7
    sidebar.BackColor <- navy
    sidebar.Padding <- Padding(14)
    col sidebar pct 100.0f
    for h in [70.0f; 30.0f; 48.0f; 48.0f; 48.0f] do row sidebar abs h
    row sidebar pct 100.0f
    row sidebar abs 60.0f
    let logo = label "Contacts" 23.0f white FontStyle.Bold
    let workspace = label "WORKSPACE" 9.0f Color.LightSlateGray FontStyle.Bold
    let allButton = button "All Contacts" (Color.FromArgb(41, 71, 98)) white
    let sideAdd = button "+ Add Contact" navy white
    let sideSearch = button "Search" navy white
    for b in [allButton; sideAdd; sideSearch] do
        b.TextAlign <- ContentAlignment.MiddleLeft
        b.Padding <- Padding(10, 0, 0, 0)
    let version = label "PL3 | F# Project\nVersion 1.0" 10.0f Color.LightGray FontStyle.Regular
    sidebar.Controls.Add(logo, 0, 0)
    sidebar.Controls.Add(workspace, 0, 1)
    sidebar.Controls.Add(allButton, 0, 2)
    sidebar.Controls.Add(sideAdd, 0, 3)
    sidebar.Controls.Add(sideSearch, 0, 4)
    sidebar.Controls.Add(version, 0, 6)

    // Main content
    let content = table 1 4
    content.Padding <- Padding(26)
    content.BackColor <- bg
    col content pct 100.0f
    row content abs 82.0f
    row content abs 58.0f
    row content pct 100.0f
    row content abs 56.0f

    let heading = table 1 2
    col heading pct 100.0f
    row heading abs 48.0f
    row heading abs 30.0f
    let title = label "All Contacts" 25.0f ink FontStyle.Bold
    let subtitle = label "Manage and organize your contacts." 11.0f muted FontStyle.Regular
    heading.Controls.Add(title, 0, 0)
    heading.Controls.Add(subtitle, 0, 1)

    // Search toolbar
    let searchBar = table 3 1
    col searchBar pct 100.0f
    col searchBar abs 140.0f
    col searchBar abs 150.0f
    row searchBar pct 100.0f
    let searchInput = new TextBox(Dock = DockStyle.Fill, PlaceholderText = "Search contacts...",
                                  BorderStyle = BorderStyle.FixedSingle,
                                  Font = new Font("Segoe UI", 12.0f), Margin = Padding(4, 12, 4, 4))
    let searchType = new ComboBox(Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList,
                                  FlatStyle = FlatStyle.Flat, Margin = Padding(4, 12, 4, 4))
    searchType.Items.AddRange([| box "By Name"; box "By Phone" |])
    searchType.SelectedIndex <- 0
    let addButton = button "+ Add Contact" blue white
    searchBar.Controls.Add(searchInput, 0, 0)
    searchBar.Controls.Add(searchType, 1, 0)
    searchBar.Controls.Add(addButton, 2, 0)

    // Styled DataGridView
    let grid = new DataGridView(Dock = DockStyle.Fill, ReadOnly = true,
                                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                                AllowUserToResizeRows = false, MultiSelect = false,
                                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                                BackgroundColor = white, BorderStyle = BorderStyle.None,
                                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                                EnableHeadersVisualStyles = false,
                                ColumnHeadersHeight = 42,
                                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                                GridColor = Color.FromArgb(226, 232, 240))
    grid.Columns.Add("Id", "ID") |> ignore
    grid.Columns.Add("Name", "Name") |> ignore
    grid.Columns.Add("Phone", "Phone") |> ignore
    grid.Columns.Add("Email", "Email") |> ignore
    grid.Columns.["Id"].Visible <- false
    grid.Columns.["Name"].FillWeight <- 32.0f
    grid.Columns.["Phone"].FillWeight <- 28.0f
    grid.Columns.["Email"].FillWeight <- 40.0f
    grid.ColumnHeadersDefaultCellStyle.BackColor <- Color.FromArgb(226, 232, 240)
    grid.ColumnHeadersDefaultCellStyle.ForeColor <- ink
    // Keep column headers unchanged when selecting a contact.
    grid.ColumnHeadersDefaultCellStyle.SelectionBackColor <- grid.ColumnHeadersDefaultCellStyle.BackColor
    grid.ColumnHeadersDefaultCellStyle.SelectionForeColor <- ink
    grid.ColumnHeadersDefaultCellStyle.Font <- new Font("Segoe UI", 10.0f, FontStyle.Bold)
    grid.ColumnHeadersDefaultCellStyle.Padding <- Padding(10, 0, 0, 0)
    grid.DefaultCellStyle.BackColor <- white
    grid.DefaultCellStyle.ForeColor <- ink
    grid.DefaultCellStyle.SelectionBackColor <- Color.FromArgb(232, 240, 250)
    grid.DefaultCellStyle.SelectionForeColor <- ink
    grid.DefaultCellStyle.Padding <- Padding(10, 0, 0, 0)
    grid.AlternatingRowsDefaultCellStyle.BackColor <- Color.FromArgb(248, 250, 252)
    grid.RowTemplate.Height <- 44

    // Bottom actions
    let actions = table 3 1
    col actions pct 100.0f
    col actions abs 100.0f
    col actions abs 100.0f
    row actions pct 100.0f
    let status = label "Select a contact to edit or delete." 10.0f muted FontStyle.Regular
    let editButton = button "Edit" paleBlue blue
    let deleteButton = button "Delete" paleRed red
    actions.Controls.Add(status, 0, 0)
    actions.Controls.Add(editButton, 1, 0)
    actions.Controls.Add(deleteButton, 2, 0)

    let showError (message: string) =
        MessageBox.Show(form, message, "Contact Management", MessageBoxButtons.OK, MessageBoxIcon.Warning) |> ignore

    let loadInitialContacts () =
        match JsonStorage.loadContacts dataFile with
        | Ok loadedStore ->
            contacts <- loadedStore
            true
        | Error message ->
            showError message
            false

    let refreshContacts () =
        let mode = if searchType.SelectedIndex = 1 then ByPhone else ByName
        let results = search mode searchInput.Text contacts
        grid.Rows.Clear()
        for contact in results do
            grid.Rows.Add([| box contact.Id; box contact.Name; box contact.Phone; box contact.Email |]) |> ignore
        grid.ClearSelection()
        status.Text <- "Select a contact to edit or delete."

    let selectedId () =
        if grid.SelectedRows.Count = 0 then None
        else Some (Convert.ToInt32(grid.SelectedRows.[0].Cells.["Id"].Value))

    let applyResult (result: Result<ContactStore, string>) =
        match result with
        | Ok updatedStore ->
            match JsonStorage.saveContacts dataFile updatedStore with
            | Ok () ->
                contacts <- updatedStore
                refreshContacts ()
            | Error message -> showError message
        | Error message -> showError message

    let add () =
        match showDialog None with
        | Some input -> applyResult (addContact input contacts)
        | None -> ()

    let edit () =
        match selectedId () with
        | None -> showError "Select a contact first."
        | Some id ->
            match Map.tryFind id contacts with
            | None -> showError "Contact not found."
            | Some contact ->
                match showDialog (Some contact) with
                | Some input -> applyResult (updateContact id input contacts)
                | None -> ()

    let delete () =
        match selectedId () with
        | None -> showError "Select a contact first."
        | Some id ->
            if MessageBox.Show(form, "Delete selected contact?", "Confirm Delete",
                               MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes then
                applyResult (deleteContact id contacts)

    let updateSelection () =
        let hasSelection = grid.SelectedRows.Count > 0
        editButton.Enabled <- hasSelection
        deleteButton.Enabled <- hasSelection
        status.Text <-
            if hasSelection then "Contact selected"
            else "Select a contact to edit or delete."

    grid.SelectionChanged.Add(fun _ -> updateSelection ())
    searchInput.TextChanged.Add(fun _ -> refreshContacts ())
    searchType.SelectedIndexChanged.Add(fun _ -> refreshContacts ())
    addButton.Click.Add(fun _ -> add ())
    sideAdd.Click.Add(fun _ -> add ())
    sideSearch.Click.Add(fun _ -> searchInput.Focus() |> ignore)
    allButton.Click.Add(fun _ -> searchInput.Clear())
    editButton.Click.Add(fun _ -> edit ())
    deleteButton.Click.Add(fun _ -> delete ())
    grid.CellDoubleClick.Add(fun e ->
        if e.RowIndex >= 0 then
            grid.ClearSelection()
            grid.Rows.[e.RowIndex].Selected <- true
            edit ())

    content.Controls.Add(heading, 0, 0)
    content.Controls.Add(searchBar, 0, 1)
    content.Controls.Add(grid, 0, 2)
    content.Controls.Add(actions, 0, 3)
    root.Controls.Add(sidebar, 0, 0)
    root.Controls.Add(content, 1, 0)
    form.Controls.Add(root)

    if loadInitialContacts () then
        refreshContacts ()
        updateSelection ()
        form.Shown.Add(fun _ ->
            grid.CurrentCell <- null
            grid.ClearSelection()
            updateSelection ())
    else
        root.Enabled <- false
        form.Shown.Add(fun _ -> form.Close())

    form
