module DictionaryApp.Program

open System
open System.IO
open System.Windows.Forms

let private toRows (entries : WordEntry list) =
    entries |> List.map (fun e -> e.Word, e.PartOfSpeech, e.Meaning)

// Redraws the list (respecting the search box) and the footer summary
let private refresh (ui : UI.UiControls) (dict : Dictionary) =
    let keyword = ui.SearchBox.Text
    let entries =
        if Validation.isBlank keyword then Domain.allWords dict
        else Search.searchPartial dict keyword
    UI.showWords ui (toRows entries)
    UI.showSummary
        ui
        (Operations.getWordCount dict)
        (Operations.getPartOfSpeechStats dict |> Map.toList)

let private confirmDelete (word : string) : bool =
    let answer =
        MessageBox.Show(
            sprintf "متأكد إنك عايز تمسح كلمة \"%s\"؟" word,
            "Confirm delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2,
            MessageBoxOptions.RightAlign ||| MessageBoxOptions.RtlReading)
    answer = DialogResult.Yes

// Returns: dictionary, message for the user, and whether the message is an error
let private loadDictionary (path : string) : Dictionary * string * bool =
    match Persistence.loadFromFile path with
    | Loaded dict ->
        dict, sprintf "تم تحميل %d كلمة من الملف." (Domain.count dict), false
    | FileNotFound ->
        let seeded = SeedData.create ()
        match Persistence.saveToFile path seeded with
        | Ok () -> seeded, "أول تشغيل: اتضافت كلمات ابتدائية واتحفظت.", false
        | Error err -> seeded, sprintf "اتضافت كلمات ابتدائية لكن الحفظ فشل: %s" err, true
    | LoadError msg ->
        // Keep a copy so the Auto-save does not overwrite the damaged file
        let backupNote =
            try
                File.Copy(path, path + ".bak", true)
                "اتعمل نسخة احتياطية: dictionary.json.bak"
            with _ ->
                "مقدرتش أعمل نسخة احتياطية من الملف."
        Domain.empty, sprintf "فشل تحميل الملف (%s). %s" msg backupNote, true

let private wireEvents (ui : UI.UiControls) (state : Dictionary ref) (path : string) =

    // Common ending of every successful operation: update state, refresh UI, Auto-save
    let commit (newDict : Dictionary) (successMessage : string) =
        state.Value <- newDict
        refresh ui newDict
        UI.clearInputs ui
        match Persistence.saveToFile path newDict with
        | Ok () -> UI.showMessage ui successMessage false
        | Error err ->
            UI.showMessage ui (sprintf "%s لكن الحفظ في الملف فشل: %s" successMessage err) true

    let showErrors (errors : ValidationError list) =
        UI.showMessage ui (Validation.describeErrors errors) true

    ui.AddButton.Click.Add(fun _ ->
        let word = ui.WordBox.Text.Trim()
        match Operations.addWord state.Value ui.WordBox.Text ui.MeaningBox.Text ui.PartOfSpeechBox.Text with
        | Ok updated -> commit updated (sprintf "تمت إضافة \"%s\"." word)
        | Error errors -> showErrors errors)

    ui.UpdateButton.Click.Add(fun _ ->
        let word = ui.WordBox.Text.Trim()
        match Operations.updateWord state.Value ui.WordBox.Text ui.MeaningBox.Text with
        | Ok updated -> commit updated (sprintf "تم تعديل معنى \"%s\"." word)
        | Error errors -> showErrors errors)

    ui.DeleteButton.Click.Add(fun _ ->
        let word = ui.WordBox.Text.Trim()
        match Operations.deleteWord state.Value ui.WordBox.Text with
        | Ok updated ->
            if confirmDelete word then
                commit updated (sprintf "تم مسح \"%s\"." word)
        | Error errors -> showErrors errors)

    ui.SaveButton.Click.Add(fun _ ->
        match Persistence.saveToFile path state.Value with
        | Ok () -> UI.showMessage ui "تم حفظ القاموس." false
        | Error err -> UI.showMessage ui (sprintf "فشل الحفظ: %s" err) true)

    ui.ClearButton.Click.Add(fun _ ->
        UI.clearInputs ui
        UI.showMessage ui "" false)

    ui.SearchBox.TextChanged.Add(fun _ -> refresh ui state.Value)

    ui.WordList.SelectedIndexChanged.Add(fun _ ->
        if ui.WordList.SelectedItems.Count > 0 then
            let word = ui.WordList.SelectedItems.[0].Text
            match Domain.tryFind word state.Value with
            | Some entry -> UI.fillInputs ui entry.Word entry.PartOfSpeech entry.Meaning
            | None -> ()
        else
            ui.PartOfSpeechBox.Enabled <- true)

[<STAThread; EntryPoint>]
let main _ =
    Application.SetHighDpiMode(HighDpiMode.SystemAware) |> ignore
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)

    let path = Persistence.defaultFilePath
    let dict, startMessage, startIsError = loadDictionary path
    let state = ref dict

    let ui = UI.createUi ()
    wireEvents ui state path
    refresh ui dict
    UI.showMessage ui startMessage startIsError

    Application.Run ui.Form
    0