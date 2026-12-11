namespace DictionaryApp

open System

module Search =

    let searchExact  (dict: Dictionary) (word: string) : WordEntry option =
        let key = Domain.normalizeKey word
        Map.tryFind key dict


    let searchPartial (dict: Dictionary) (keyword: string) : WordEntry list =
        let key = Domain.normalizeKey keyword

        if String.IsNullOrWhiteSpace(key) then
            []
        else
            dict
            |> Map.toList
            |> List.map snd
            |> List.filter (fun entry ->
                entry.Word.Contains(key, StringComparison.OrdinalIgnoreCase))
            |> List.sortBy (fun entry ->
                let startsWith = entry.Word.StartsWith(key, StringComparison.OrdinalIgnoreCase)
                (if startsWith then 0 else 1), entry.Word.ToLowerInvariant())


    let filterBy (dict: Dictionary) (predicate: WordEntry -> bool) : WordEntry list =
        dict
        |> Map.toList
        |> List.map snd
        |> List.filter predicate

