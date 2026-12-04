namespace DictionaryApp

module Operations =

    let addWord (dict : Dictionary) (word : string) (meaning : string) (partOfSpeech : string) : Result<Dictionary, ValidationError list> =
        match Validation.validateNewEntry dict word meaning partOfSpeech with
        | Ok entry ->
            let key = Domain.normalizeKey entry.Word
            Ok (Map.add key entry dict)
        | Error errs ->
            Error errs

    let updateWord (dict : Dictionary) (word : string) (newMeaning : string) : Result<Dictionary, ValidationError list> =
        match Validation.validateWord word, Validation.validateMeaning newMeaning with
        | Ok w, Ok m ->
            match Domain.tryFind w dict with
            | Some entry ->
                let key = Domain.normalizeKey entry.Word
                Ok (Map.add key { entry with Meaning = m } dict)
            | None ->
                Error [ WordNotFound w ]
        | wRes, mRes ->
            let e1 = match wRes with Error e -> e | Ok _ -> []
            let e2 = match mRes with Error e -> e | Ok _ -> []
            Error (e1 @ e2)