namespace DictionaryApp

open System.Windows.Forms



    [<EntryPoint>]
    let main _ =
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(false)

        use window = new Form(Text = "Digital Dictionary - PL-3", Width = 900, Height = 600)
        use label =
            new Label(
                Text = "قاموس رقمي - F# / Windows Forms",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            )
        window.Controls.Add label
        Application.Run window
        0
