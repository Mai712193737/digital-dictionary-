module UI

open System
open System.Drawing
open System.Windows.Forms

type UiControls =
    { Form: Form
      SearchBox: TextBox
      WordBox: TextBox
      MeaningBox: TextBox
      AddButton: Button
      UpdateButton: Button
      DeleteButton: Button
      SaveButton: Button
      WordList: ListView
      CountLabel: Label }

let private bg = Color.FromArgb(245, 247, 250)
let private accent = Color.FromArgb(37, 99, 235)
let private danger = Color.FromArgb(220, 38, 38)
let private font = new Font("Segoe UI", 10.0f)

let private makeLabel (text: string) (x: int) (y: int) =
    new Label(Text = text, Left = x, Top = y, AutoSize = true, Font = font)

let private makeButton (text: string) (x: int) (y: int) (color: Color) =
    let b =
        new Button(
            Text = text, Left = x, Top = y, Width = 125, Height = 38,
            BackColor = color, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Font = font, Cursor = Cursors.Hand)
    b.FlatAppearance.BorderSize <- 0
    b

let createUi () : UiControls =
    let form =
        new Form(
            Text = "Digital Dictionary", Width = 950, Height = 620,
            MinimumSize = Size(800, 500), StartPosition = FormStartPosition.CenterScreen,
            BackColor = bg, Font = font)

    let list =
        new ListView(
            Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true,
            GridLines = true, MultiSelect = false, HideSelection = false, Font = font)
    list.Columns.Add("Word", 180) |> ignore
    list.Columns.Add("Meaning", 400) |> ignore

    let topPanel = new Panel(Dock = DockStyle.Top, Height = 55, Padding = Padding(10))
    let searchLabel = makeLabel "Search:" 12 17
    let searchBox = new TextBox(Left = 80, Top = 14, Width = 400, Font = font)
    topPanel.Controls.AddRange([| searchLabel :> Control; searchBox :> Control |])

    let bottomPanel = new Panel(Dock = DockStyle.Bottom, Height = 30)
    let countLabel = new Label(Text = "Total words: 0", Left = 12, Top = 6, AutoSize = true, Font = font)
    bottomPanel.Controls.Add countLabel

    let rightPanel = new Panel(Dock = DockStyle.Right, Width = 300, Padding = Padding(10))
    let wordLabel = makeLabel "Word:" 12 15
    let wordBox = new TextBox(Left = 12, Top = 40, Width = 270, Font = font)
    let meaningLabel = makeLabel "Meaning:" 12 80
    let meaningBox =
        new TextBox(Left = 12, Top = 105, Width = 270, Height = 140,
                    Multiline = true, ScrollBars = ScrollBars.Vertical, Font = font)
    let addBtn = makeButton "Add" 12 270 accent
    let updateBtn = makeButton "Update" 157 270 accent
    let deleteBtn = makeButton "Delete" 12 320 danger
    let saveBtn = makeButton "Save" 157 320 (Color.FromArgb(22, 163, 74))
    rightPanel.Controls.AddRange(
        [| wordLabel :> Control; wordBox :> Control; meaningLabel :> Control; meaningBox :> Control
           addBtn :> Control; updateBtn :> Control; deleteBtn :> Control; saveBtn :> Control |])

    form.Controls.AddRange(
        [| list :> Control; rightPanel :> Control; topPanel :> Control; bottomPanel :> Control |])

    { Form = form; SearchBox = searchBox; WordBox = wordBox; MeaningBox = meaningBox
      AddButton = addBtn; UpdateButton = updateBtn; DeleteButton = deleteBtn; SaveButton = saveBtn
      WordList = list; CountLabel = countLabel }

let showWords (ui: UiControls) (words: (string * string) seq) =
    ui.WordList.BeginUpdate()
    ui.WordList.Items.Clear()
    for (w, m) in words do
        ui.WordList.Items.Add(ListViewItem([| w; m |])) |> ignore
    ui.WordList.EndUpdate()
    ui.CountLabel.Text <- sprintf "Total words: %d" ui.WordList.Items.Count