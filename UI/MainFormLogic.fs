module UI.MainFormLogic

open System
open System.Windows.Forms
open DictionaryApp
open UI.MainForm

let run (ui: UiControls) (initialDictionary: Dictionary) (dataPath: string) =
    let mutable dictionary = initialDictionary

    let refresh () =
        let keyword = ui.SearchBox.Text
        let visibleWords =
            if String.IsNullOrWhiteSpace keyword then Domain.allWords dictionary
            else Search.searchPartial dictionary keyword
        showWords ui visibleWords
        ui.CountLabel.Text <- sprintf "Total words: %d" (Domain.count dictionary)

    let showErrors errors =
        MessageBox.Show(Validation.describeErrors errors, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        |> ignore

    let saveDictionary showConfirmation =
        match Persistence.saveToFile dataPath dictionary with
        | Ok () ->
            if showConfirmation then
                MessageBox.Show("تم حفظ القاموس بنجاح.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information)
                |> ignore
        | Error message ->
            MessageBox.Show(message, "Save error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            |> ignore

    ui.AddButton.Click.Add(fun _ ->
        match Operations.addWord dictionary ui.WordBox.Text ui.MeaningBox.Text ui.PartOfSpeechBox.Text with
        | Ok updated ->
            dictionary <- updated
            refresh ()
            ui.WordBox.Clear()
            ui.MeaningBox.Clear()
            ui.PartOfSpeechBox.Text <- ""
            MessageBox.Show("تمت إضافة الكلمة بنجاح.", "Digital Dictionary", MessageBoxButtons.OK, MessageBoxIcon.Information)
            |> ignore
        | Error errors -> showErrors errors)

    ui.UpdateButton.Click.Add(fun _ ->
        match Operations.updateWordDetails dictionary ui.WordBox.Text ui.MeaningBox.Text ui.PartOfSpeechBox.Text with
        | Ok updated ->
            dictionary <- updated
            refresh ()
            MessageBox.Show("تم تعديل الكلمة ومعناها ونوعها بنجاح.", "Digital Dictionary", MessageBoxButtons.OK, MessageBoxIcon.Information)
            |> ignore
        | Error errors -> showErrors errors)

    ui.DeleteButton.Click.Add(fun _ ->
        match Operations.deleteWord dictionary ui.WordBox.Text with
        | Ok updated ->
            dictionary <- updated
            refresh ()
            ui.WordBox.Clear()
            ui.MeaningBox.Clear()
            ui.PartOfSpeechBox.Text <- ""
            MessageBox.Show("تم حذف الكلمة بنجاح.", "Digital Dictionary", MessageBoxButtons.OK, MessageBoxIcon.Information)
            |> ignore
        | Error errors -> showErrors errors)

    ui.SaveButton.Click.Add(fun _ -> saveDictionary true)
    ui.SearchBox.TextChanged.Add(fun _ -> refresh ())

    ui.WordList.SelectedIndexChanged.Add(fun _ ->
        if ui.WordList.SelectedItems.Count > 0 then
            let selected = ui.WordList.SelectedItems.[0]
            ui.WordBox.Text <- selected.Text
            ui.MeaningBox.Text <- selected.SubItems.[1].Text
            ui.PartOfSpeechBox.Text <- selected.SubItems.[2].Text)

    ui.Form.FormClosing.Add(fun _ -> saveDictionary false)
    refresh ()
