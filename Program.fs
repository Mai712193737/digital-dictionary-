module DictionaryApp.Program

open System.Windows.Forms
open DictionaryApp
open UI.MainForm
open UI.MainFormLogic

[<EntryPoint>]
let main _ =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)

    let ui = createUi ()
    let dataPath = Persistence.defaultFilePath
    let dictionary, loadMessage = Persistence.loadOrEmpty dataPath

    MessageBox.Show(loadMessage, "Digital Dictionary", MessageBoxButtons.OK, MessageBoxIcon.Information)
    |> ignore

    run ui dictionary dataPath
    Application.Run ui.Form
    0
