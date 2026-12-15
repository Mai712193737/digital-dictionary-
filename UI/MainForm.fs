module UI.MainForm

open System
open System.Drawing
open System.Windows.Forms
open DictionaryApp

type UiControls =
    { Form: Form
      SearchBox: TextBox
      WordBox: TextBox
      MeaningBox: TextBox
      PartOfSpeechBox: ComboBox
      AddButton: Button
      UpdateButton: Button
      DeleteButton: Button
      SaveButton: Button
      WordList: ListView
      CountLabel: Label }

let private bg = Color.FromArgb(245, 247, 250)
let private accent = Color.FromArgb(37, 99, 235)
let private danger = Color.FromArgb(220, 38, 38)
let private appFont = new Font("Segoe UI", 10.0f)

let private makeLabel (text: string) (x: int) (y: int) =
    new Label(Text = text, Left = x, Top = y, AutoSize = true, Font = appFont)

let private makeButton (text: string) (x: int) (y: int) (color: Color) =
    let button =
        new Button(Text = text, Left = x, Top = y, Width = 125, Height = 38,
                   BackColor = color, ForeColor = Color.White,
                   FlatStyle = FlatStyle.Flat, Font = appFont, Cursor = Cursors.Hand)
    button.FlatAppearance.BorderSize <- 0
    button

let createUi () : UiControls =
    let form =
        new Form(Text = "Digital Dictionary", Width = 1000, Height = 680,
                 MinimumSize = Size(850, 560), StartPosition = FormStartPosition.CenterScreen,
                 BackColor = bg, Font = appFont)

    let list =
        new ListView(Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true,
                     GridLines = true, MultiSelect = false, HideSelection = false, Font = appFont)
    list.Columns.Add("Word", 180) |> ignore
    list.Columns.Add("Meaning", 390) |> ignore
    list.Columns.Add("Part of speech", 130) |> ignore

    let topPanel = new Panel(Dock = DockStyle.Top, Height = 58, Padding = Padding(10))
    let searchLabel = makeLabel "Search:" 12 18
    let searchBox = new TextBox(Left = 80, Top = 14, Width = 450, Font = appFont)
    topPanel.Controls.AddRange([| searchLabel :> Control; searchBox :> Control |])

    let bottomPanel = new Panel(Dock = DockStyle.Bottom, Height = 34)
    let countLabel = new Label(Text = "Total words: 0", Left = 12, Top = 8, AutoSize = true, Font = appFont)
    bottomPanel.Controls.Add countLabel

    let rightPanel = new Panel(Dock = DockStyle.Right, Width = 310, Padding = Padding(10))
    let wordLabel = makeLabel "Word:" 12 15
    let wordBox = new TextBox(Left = 12, Top = 40, Width = 275, Font = appFont)
    let meaningLabel = makeLabel "Meaning:" 12 82
    let meaningBox = new TextBox(Left = 12, Top = 107, Width = 275, Height = 125,
                                 Multiline = true, ScrollBars = ScrollBars.Vertical, Font = appFont)
    let partLabel = makeLabel "Part of speech:" 12 245
    let partBox = new ComboBox(Left = 12, Top = 270, Width = 275, DropDownStyle = ComboBoxStyle.DropDown, Font = appFont)
    partBox.Items.AddRange([| "Noun"; "Verb"; "Adjective"; "Adverb"; "Pronoun"; "Preposition"; "Conjunction"; "Interjection" |])
    let addBtn = makeButton "Add" 12 320 accent
    let updateBtn = makeButton "Update" 162 320 accent
    let deleteBtn = makeButton "Delete" 12 370 danger
    let saveBtn = makeButton "Save" 162 370 (Color.FromArgb(22, 163, 74))
    rightPanel.Controls.AddRange(
        [| wordLabel :> Control; wordBox :> Control; meaningLabel :> Control; meaningBox :> Control
           partLabel :> Control; partBox :> Control; addBtn :> Control; updateBtn :> Control
           deleteBtn :> Control; saveBtn :> Control |])

    form.Controls.AddRange([| list :> Control; rightPanel :> Control; topPanel :> Control; bottomPanel :> Control |])

    { Form = form; SearchBox = searchBox; WordBox = wordBox; MeaningBox = meaningBox
      PartOfSpeechBox = partBox; AddButton = addBtn; UpdateButton = updateBtn
      DeleteButton = deleteBtn; SaveButton = saveBtn; WordList = list; CountLabel = countLabel }

let showWords (ui: UiControls) (words: WordEntry seq) =
    ui.WordList.BeginUpdate()
    ui.WordList.Items.Clear()
    for entry in words do
        let item = ListViewItem(entry.Word)
        item.SubItems.Add(entry.Meaning) |> ignore
        item.SubItems.Add(entry.PartOfSpeech) |> ignore
        ui.WordList.Items.Add(item) |> ignore
    ui.WordList.EndUpdate()
    ui.CountLabel.Text <- sprintf "Showing %d words" ui.WordList.Items.Count
