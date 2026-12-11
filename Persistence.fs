namespace DictionaryApp

open System
open System.IO
open System.Text
open System.Text.Json

type LoadResult =
    | Loaded of Dictionary
    | FileNotFound
    | LoadError of string

module Persistence =

    let private jsonOptions =
        JsonSerializerOptions(
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        )

    let defaultFilePath : string =
        Path.Combine(AppContext.BaseDirectory, "dictionary.json")

    let saveToFile (path : string) (dict : Dictionary) : Result<unit, string> =
        try
            match Path.GetDirectoryName path with
            | null
            | "" -> ()
            | dir -> Directory.CreateDirectory dir |> ignore

            let entries = Domain.allWords dict |> List.toArray
            let json = JsonSerializer.Serialize(entries, jsonOptions)
            File.WriteAllText(path, json, UTF8Encoding(false))
            Ok ()
        with
        | :? UnauthorizedAccessException as ex -> Error (sprintf "Access denied: %s" ex.Message)
        | :? IOException as ex -> Error (sprintf "Could not write file: %s" ex.Message)
        | ex -> Error (sprintf "Unexpected error while saving: %s" ex.Message)


    
    let private toDictionary (entries : WordEntry[]) : Dictionary =
      entries
        |> Array.fold
          (fun (acc : Dictionary) entry ->
            if isNull (box entry) then
                acc
            else
                match
                    Validation.validateWord entry.Word,
                    Validation.validateMeaning entry.Meaning
                with
                | Ok validWord, Ok validMeaning ->
                    let key = Domain.normalizeKey validWord

                    if Map.containsKey key acc then
                        acc
                    else
                        let validEntry =
                            { entry with
                                Word = validWord
                                Meaning = validMeaning }

                        Map.add key validEntry acc

                | _ -> acc)
        Domain.empty



    let loadFromFile (path : string) : LoadResult =
        match File.Exists path with
        | false -> FileNotFound 
        | true ->
            try
                let json = File.ReadAllText(path, Encoding.UTF8)

                match JsonSerializer.Deserialize<WordEntry[]>(json) with
                | null -> LoadError "File is empty or invalid."
                | entries -> Loaded (toDictionary entries)
            with
            | :? JsonException as ex -> LoadError (sprintf "Invalid JSON format: %s" ex.Message)
            | :? IOException as ex -> LoadError (sprintf "Could not read file: %s" ex.Message)
            | ex -> LoadError (sprintf "Unexpected error while loading: %s" ex.Message)

    let loadOrEmpty (path : string) : Dictionary * string =
        match loadFromFile path with
        | Loaded dict -> dict, sprintf "Loaded %d words." (Domain.count dict)
        | FileNotFound -> Domain.empty, "No saved dictionary found. Starting empty."
        | LoadError msg -> Domain.empty, sprintf "Load failed: %s" msg