namespace DictionaryApp

open System



type WordEntry =
    { Word : string          
      Meaning : string      
      PartOfSpeech : string  
      AddedAt : DateTime }   


type Dictionary = Map<string, WordEntry>

module Domain =

   
    let normalizeKey (word : string) : string =
        if isNull word then "" else word.Trim().ToLowerInvariant()

    let empty : Dictionary = Map.empty

    let createEntry (word : string) (meaning : string) (partOfSpeech : string) : WordEntry =
        { Word = word.Trim()
          Meaning = meaning.Trim()
          PartOfSpeech = (if isNull partOfSpeech then "" else partOfSpeech.Trim())
          AddedAt = DateTime.Now }

    let count (dict : Dictionary) : int =
        Map.count dict

    let contains (word : string) (dict : Dictionary) : bool =
        Map.containsKey (normalizeKey word) dict

    let tryFind (word : string) (dict : Dictionary) : WordEntry option =
        Map.tryFind (normalizeKey word) dict

    let allWords (dict : Dictionary) : WordEntry list =
        dict
        |> Map.toList
        |> List.map snd
        |> List.sortBy (fun entry -> entry.Word.ToLowerInvariant())
