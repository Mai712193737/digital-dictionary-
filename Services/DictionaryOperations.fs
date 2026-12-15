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


    

    // Updates both the meaning and part of speech without changing the original entry date.
    let updateWordDetails
        (dict : Dictionary)
        (word : string)
        (newMeaning : string)
        (newPartOfSpeech : string)
        : Result<Dictionary, ValidationError list> =

        match Validation.validateWord word, Validation.validateMeaning newMeaning with
        | Ok cleanedWord, Ok cleanedMeaning ->
            match Domain.tryFind cleanedWord dict with
            | Some entry ->
                let key = Domain.normalizeKey entry.Word
                let updatedEntry =
                    { entry with
                        Meaning = cleanedMeaning
                        PartOfSpeech = if isNull newPartOfSpeech then "" else newPartOfSpeech.Trim() }
                Ok (Map.add key updatedEntry dict)
            | None -> Error [ WordNotFound cleanedWord ]
        | wordResult, meaningResult ->
            let wordErrors = match wordResult with Error errors -> errors | Ok _ -> []
            let meaningErrors = match meaningResult with Error errors -> errors | Ok _ -> []
            Error (wordErrors @ meaningErrors)


    let deleteWord (dict : Dictionary) (word : string) : Result<Dictionary, ValidationError list> =

        match Validation.validateWord word with
        | Ok w ->
            match Domain.tryFind w dict with
            | Some entry ->
                let key = Domain.normalizeKey entry.Word
                Ok (Map.remove key dict)

            | None ->
                Error [ WordNotFound w ]

        | Error errs ->
            Error errs


    let getWordCount (dict : Dictionary) : int =
        Domain.count dict



    let getPartOfSpeechStats (dict : Dictionary) : Map<string, int> =
      dict
    |> Map.toSeq
    |> Seq.map (fun (_, entry : WordEntry) ->
        let partOfSpeech =
            if isNull entry.PartOfSpeech then
                ""
            else
                entry.PartOfSpeech.Trim().ToLowerInvariant()

        if partOfSpeech = "" then
            ""
        else
            partOfSpeech.Substring(0, 1).ToUpperInvariant()
            + partOfSpeech.Substring(1))
    |> Seq.countBy id
    |> Map.ofSeq