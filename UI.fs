module UI

open System
open System.Drawing
open System.Windows.Forms

type UiControls =
    { Form: Form
      SearchBox: TextBox
      WordBox: TextBox
      PartOfSpeechBox: ComboBox
      MeaningBox: TextBox
      AddButton: Button
      UpdateButton: Button
      DeleteButton: Button
      ClearButton: Button
      SaveButton: Button
      WordList: ListView
      CountLabel: Label
      StatsLabel: Label
      StatusLabel: Label }

let private bg = Color.FromArgb(245, 247, 250)
let private accent = Color.FromArgb(37, 99, 235)
let private danger = Color.FromArgb(220, 38, 38)
let private success = Color.FromArgb(22, 163, 74)
let private neutral = Color.FromArgb(100, 116, 139)
let private muted = Color.FromArgb(71, 85, 105)
let private font = new Font("Segoe UI", 10.0f)
let private smallFont = new Font("Segoe UI", 9.0f)
let private titleFont = new Font("Segoe UI", 18.0f, FontStyle.Bold)

let private partsOfSpeech =
    [| ""; "Noun"; "Verb"; "Adjective"; "Adverb"; "Pronoun"; "Preposition"; "Conjunction" |]

let private makeLabel (text: string) (x: int) (y: int) =
    new Label(Text = text, Left = x, Top = y, AutoSize = true, Font = font, ForeColor = muted)

let private makeButton (text: string) (x: int) (y: int) (width: int) (color: Color) =
    let b =
        new Button(
            Text = text, Left = x, Top = y, Width = width, Height = 38,
            BackColor = color, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Font = font, Cursor = Cursors.Hand)
    b.FlatAppearance.BorderSize <- 0
    b

let createUi () : UiControls =
    let form =
        new Form(
            Text = "Digital Dictionary", Width = 1050, Height = 700,
            MinimumSize = Size(920, 660), StartPosition = FormStartPosition.CenterScreen,
            BackColor = bg, Font = font)

    // Header
    let header = new Panel(Dock = DockStyle.Top, Height = 68, BackColor = accent)
    let title =
        new Label(Text = "Digital Dictionary", Left = 20, Top = 8, AutoSize = true,
                  Font = titleFont, ForeColor = Color.White)
    let subtitle =
        new Label(Text = "Add, search, update and manage your words", Left = 22, Top = 42,
                  AutoSize = true, Font = smallFont, ForeColor = Color.FromArgb(219, 234, 254))
    header.Controls.AddRange([| title :> Control; subtitle :> Control |])

    // Center: search bar + word list
    let list =
        new ListView(
            Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true,
            GridLines = true, MultiSelect = false, HideSelection = false,
            BorderStyle = BorderStyle.FixedSingle, Font = font)
    list.Columns.Add("Word", 170) |> ignore
    list.Columns.Add("Part of speech", 120) |> ignore
    list.Columns.Add("Meaning", 400) |> ignore
    list.Resize.Add(fun _ ->
        let remaining = list.ClientSize.Width - list.Columns.[0].Width - list.Columns.[1].Width
        list.Columns.[2].Width <- max 150 remaining)

    let searchPanel = new Panel(Dock = DockStyle.Top, Height = 56)
    let searchLabel = makeLabel "Search:" 0 18
    let searchBox = new TextBox(Left = 70, Top = 14, Width = 400, Font = font, PlaceholderText = "Type a word or part of it...")
    searchPanel.Controls.AddRange([| searchLabel :> Control; searchBox :> Control |])

    let centerPanel = new Panel(Dock = DockStyle.Fill, Padding = Padding(12, 0, 12, 12))
    centerPanel.Controls.AddRange([| list :> Control; searchPanel :> Control |])

    // Right: input form
    let rightPanel =
        new Panel(Dock = DockStyle.Right, Width = 332, BackColor = Color.White, AutoScroll = true)
    let wordLabel = makeLabel "Word" 16 16
    let wordBox = new TextBox(Left = 16, Top = 40, Width = 296, Font = font)
    let posLabel = makeLabel "Part of speech" 16 80
    let posBox =
        new ComboBox(Left = 16, Top = 104, Width = 296, Font = font,
                     DropDownStyle = ComboBoxStyle.DropDownList)
    posBox.Items.AddRange(Array.map box partsOfSpeech)
    posBox.SelectedIndex <- 0
    let meaningLabel = makeLabel "Meaning" 16 144
    let meaningBox =
        new TextBox(Left = 16, Top = 168, Width = 296, Height = 100,
                    Multiline = true, ScrollBars = ScrollBars.Vertical, Font = font)
    let addBtn = makeButton "Add" 16 284 142 accent
    let updateBtn = makeButton "Update" 170 284 142 accent
    let deleteBtn = makeButton "Delete" 16 330 142 danger
    let clearBtn = makeButton "Clear" 170 330 142 neutral
    let saveBtn = makeButton "Save" 16 376 296 success
    let statusLabel =
        new Label(Left = 16, Top = 428, Width = 296, Height = 80, AutoSize = false,
                  Font = smallFont, RightToLeft = RightToLeft.Yes)
    rightPanel.Controls.AddRange(
        [| wordLabel :> Control; wordBox :> Control
           posLabel :> Control; posBox :> Control
           meaningLabel :> Control; meaningBox :> Control
           addBtn :> Control; updateBtn :> Control; deleteBtn :> Control
           clearBtn :> Control; saveBtn :> Control; statusLabel :> Control |])

    // Footer
    let footer = new Panel(Dock = DockStyle.Bottom, Height = 34, BackColor = Color.White)
    let countLabel =
        new Label(Text = "Total words: 0", Left = 16, Top = 8, AutoSize = true,
                  Font = smallFont, ForeColor = muted)
    let statsLabel =
        new Label(Left = 160, Top = 8, AutoSize = true, Font = smallFont, ForeColor = neutral)
    footer.Controls.AddRange([| countLabel :> Control; statsLabel :> Control |])

    // The Fill control must be added first, and the outer Top/Bottom panels last
    form.Controls.AddRange(
        [| centerPanel :> Control; rightPanel :> Control; footer :> Control; header :> Control |])

    { Form = form; SearchBox = searchBox; WordBox = wordBox; PartOfSpeechBox = posBox
      MeaningBox = meaningBox; AddButton = addBtn; UpdateButton = updateBtn
      DeleteButton = deleteBtn; ClearButton = clearBtn; SaveButton = saveBtn
      WordList = list; CountLabel = countLabel; StatsLabel = statsLabel
      StatusLabel = statusLabel }

/// rows are (word, partOfSpeech, meaning)
let showWords (ui: UiControls) (rows: (string * string * string) seq) =
    ui.WordList.BeginUpdate()
    ui.WordList.Items.Clear()
    for (word, partOfSpeech, meaning) in rows do
        let singleLine = meaning.Replace("\r\n", " ").Replace("\n", " ")
        ui.WordList.Items.Add(ListViewItem([| word; partOfSpeech; singleLine |])) |> ignore
    ui.WordList.EndUpdate()

let showSummary (ui: UiControls) (total: int) (stats: (string * int) list) =
    ui.CountLabel.Text <- sprintf "Total words: %d" total
    ui.StatsLabel.Text <-
        stats
        |> List.map (fun (name, count) ->
            let label = if name = "" then "Unspecified" else name
            sprintf "%s: %d" label count)
        |> String.concat "   |   "

let showMessage (ui: UiControls) (text: string) (isError: bool) =
    ui.StatusLabel.ForeColor <- (if isError then danger else success)
    ui.StatusLabel.Text <- text

let fillInputs (ui: UiControls) (word: string) (partOfSpeech: string) (meaning: string) =
    ui.WordBox.Text <- word
    ui.MeaningBox.Text <- meaning
    let index = ui.PartOfSpeechBox.FindStringExact partOfSpeech
    ui.PartOfSpeechBox.SelectedIndex <- (if index < 0 then 0 else index)
    ui.PartOfSpeechBox.Enabled <- false

let clearInputs (ui: UiControls) =
    ui.WordList.SelectedItems.Clear()
    ui.WordBox.Clear()
    ui.MeaningBox.Clear()
    ui.PartOfSpeechBox.SelectedIndex <- 0
    ui.PartOfSpeechBox.Enabled <- true
    ui.WordBox.Focus() |> ignore