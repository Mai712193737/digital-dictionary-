namespace DictionaryApp

open System

type ValidationError =
    | WordRequired
    | WordTooShort of int
    | WordTooLong of int
    | WordHasInvalidChars of string
    | MeaningRequired
    | MeaningTooShort of int
    | MeaningTooLong of int
    | WordAlreadyExists of string
    | WordNotFound of string

module Validation =

    [<Literal>]
    let MinWordLength = 2

    [<Literal>]
    let MaxWordLength = 50

    [<Literal>]
    let MinMeaningLength = 3

    [<Literal>]
    let MaxMeaningLength = 500

    let isBlank (value : string) : bool =
        String.IsNullOrWhiteSpace value

    let private isAllowedChar (c : char) : bool =
        Char.IsLetter c || Char.IsDigit c ||
        c = ' ' || c = '-' || c = '\'' || c = '’'

    let private invalidCharsIn (value : string) : string =
        value
        |> Seq.filter (fun c -> not (isAllowedChar c))
        |> Seq.distinct
        |> String.Concat

    let private errorsOf (result : Result<'a, ValidationError list>) : ValidationError list =
        match result with
        | Ok _ -> []
        | Error errors -> errors

    let validateWord (word : string) : Result<string, ValidationError list> =
        let cleaned = if isNull word then "" else word.Trim()
        if isBlank cleaned then
            Error [ WordRequired ]
        elif cleaned.Length < MinWordLength then
            Error [ WordTooShort MinWordLength ]
        elif cleaned.Length > MaxWordLength then
            Error [ WordTooLong MaxWordLength ]
        else
            let bad = invalidCharsIn cleaned
            if String.IsNullOrEmpty bad then Ok cleaned
            else Error [ WordHasInvalidChars bad ]

    let validateMeaning (meaning : string) : Result<string, ValidationError list> =
        let cleaned = if isNull meaning then "" else meaning.Trim()
        if isBlank cleaned then
            Error [ MeaningRequired ]
        elif cleaned.Length < MinMeaningLength then
            Error [ MeaningTooShort MinMeaningLength ]
        elif cleaned.Length > MaxMeaningLength then
            Error [ MeaningTooLong MaxMeaningLength ]
        else
            Ok cleaned

    let validateNewEntry
        (dict : Dictionary)
        (word : string)
        (meaning : string)
        (partOfSpeech : string)
        : Result<WordEntry, ValidationError list> =

        match validateWord word, validateMeaning meaning with
        | Ok cleanedWord, Ok cleanedMeaning ->
            if Domain.contains cleanedWord dict then
                Error [ WordAlreadyExists cleanedWord ]
            else
                Ok (Domain.createEntry cleanedWord cleanedMeaning partOfSpeech)
        | wordCheck, meaningCheck ->
            Error (errorsOf wordCheck @ errorsOf meaningCheck)

    let validateUpdateMeaning
        (dict : Dictionary)
        (word : string)
        (newMeaning : string)
        : Result<WordEntry, ValidationError list> =

        match validateWord word, validateMeaning newMeaning with
        | Ok cleanedWord, Ok cleanedMeaning ->
            match Domain.tryFind cleanedWord dict with
            | Some entry -> Ok { entry with Meaning = cleanedMeaning }
            | None -> Error [ WordNotFound cleanedWord ]
        | wordCheck, meaningCheck ->
            Error (errorsOf wordCheck @ errorsOf meaningCheck)

    let describeError (err : ValidationError) : string =
        match err with
        | WordRequired -> "اكتب الكلمة الأول."
        | WordTooShort minLength -> sprintf "الكلمة قصيرة جداً، لازم %d حروف على الأقل." minLength
        | WordTooLong maxLength -> sprintf "الكلمة طويلة جداً، أقصى حد %d حرف." maxLength
        | WordHasInvalidChars chars -> sprintf "الكلمة فيها رموز غير مسموحة: %s" chars
        | MeaningRequired -> "اكتب معنى الكلمة."
        | MeaningTooShort minLength -> sprintf "المعنى قصير جداً، لازم %d حروف على الأقل." minLength
        | MeaningTooLong maxLength -> sprintf "المعنى طويل جداً، أقصى حد %d حرف." maxLength
        | WordAlreadyExists word -> sprintf "الكلمة \"%s\" موجودة بالفعل، استخدم التعديل بدل الإضافة." word
        | WordNotFound word -> sprintf "مفيش كلمة اسمها \"%s\" في القاموس." word

    let describeErrors (errors : ValidationError list) : string =
        errors
        |> List.map describeError
        |> String.concat Environment.NewLine